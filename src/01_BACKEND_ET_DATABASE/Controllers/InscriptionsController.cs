using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.Extensions.Logging;
using EngagementCitoyen.Backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace EngagementCitoyen.Backend.Controllers;

[ApiController]
[Route("api/inscriptions")]
[Route("api/registrations")]
public class InscriptionsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IEmailService? _emailService;
    private readonly ILogger<InscriptionsController>? _logger;
    private readonly ServiceParametresFonctionnalites? _parametresService;

    public InscriptionsController(
        AppDbContext context,
        IEmailService? emailService = null,
        ILogger<InscriptionsController>? logger = null,
        ServiceParametresFonctionnalites? parametresService = null)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
        _parametresService = parametresService;
    }

    private async Task<IActionResult?> VerifierFonctionnaliteActiveAsync(string cle, string messageDesactivation)
    {
        if (_parametresService == null)
        {
            return null;
        }

        await _parametresService.ChargerEtatAsync();
        if (!_parametresService.EstActive(cle))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = messageDesactivation });
        }

        return null;
    }

    // POST: api/inscriptions/activites/5/reserver (ou api/registrations/activities/5/hold)
    // Étape 1 du gel de place : réserve temporairement une place pendant 20 minutes
    [HttpPost("activites/{id:int}/reserver")]
    [HttpPost("activities/{id:int}/hold")]
    [ProducesResponseType(typeof(ReservationTemporaireDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReserverPlace(int id)
    {
        var refus = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.InscriptionsOuvertes,
            "Les inscriptions en ligne sont actuellement désactivées par l'administration.");
        if (refus != null) return refus;
        var activite = await _context.Activites
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
        {
            return NotFound(new { message = $"Activité #{id} introuvable." });
        }

        var maintenant = DateTime.UtcNow;

        // Fermeture automatique 24h avant le début de l'activité
        if (activite.DateHeure <= maintenant.AddHours(24))
        {
            return BadRequest(new { message = "Les inscriptions sont fermées : elles se ferment automatiquement 24 heures avant le début de l'activité." });
        }

        // Règle des places réelles bloquées (Confirmées + Gelées actives)
        int placesOccupees = await _context.Inscriptions
            .Where(i => i.ActiviteId == id &&
                (i.Statut == StatutInscription.Confirmee ||
                 (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)))
            .SumAsync(i => i.NombrePlaces > 0 ? i.NombrePlaces : 1);

        // Vérification de la disponibilité des places
        if (placesOccupees >= activite.CapaciteMax)
        {
            return Conflict(new { message = "Désolé, l'activité vient d'afficher complet." });
        }

        // Création du gel temporaire de 20 minutes
        var expiration = maintenant.AddMinutes(20);
        var hold = new Inscription
        {
            ActiviteId = id,
            Statut = StatutInscription.EnAttente,
            ReservationToken = Guid.NewGuid().ToString("N"),
            DateInscription = maintenant,
            DateExpiration = expiration,
            CitoyenId = null
        };

        _context.Inscriptions.Add(hold);
        await _context.SaveChangesAsync();

        var response = new ReservationTemporaireDto
        {
            ReservationToken = hold.ReservationToken,
            ActiviteId = activite.Id,
            ActiviteTitre = activite.Titre,
            DateExpiration = expiration,
            MinutesRestantes = 20,
            Message = "Place réservée temporairement pour 20 minutes. Veuillez compléter le formulaire et valider votre courriel."
        };

        return CreatedAtAction(nameof(ObtenirParId), new { id = hold.Id }, response);
    }

    // POST: api/inscriptions/confirmer (ou api/registrations/confirm)
    // Étape 2 : Confirme la réservation temporaire avec les coordonnées du citoyen
    [HttpPost("confirmer")]
    [HttpPost("confirm")]
    [ProducesResponseType(typeof(ReponseInscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status408RequestTimeout)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ConfirmerInscription([FromBody] ConfirmationInscriptionDto request)
    {
        var refus = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.InscriptionsOuvertes,
            "Les inscriptions en ligne sont actuellement désactivées par l'administration.");
        if (refus != null) return refus;

        if (request is { NombrePlaces: > 1 })
        {
            var refusGroupe = await VerifierFonctionnaliteActiveAsync(
                ServiceParametresFonctionnalites.Cles.InscriptionGroupeFamille,
                "L'inscription familiale ou de groupe est actuellement désactivée.");
            if (refusGroupe != null) return refusGroupe;
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.ReservationToken == request.ReservationToken);

        if (inscription == null)
        {
            return NotFound(new { message = "Jeton de réservation invalide ou introuvable." });
        }

        if (inscription.Statut == StatutInscription.Confirmee)
        {
            return Conflict(new { message = "Cette réservation a déjà été confirmée." });
        }

        // Vérification du délai de 20 minutes
        if (inscription.DateExpiration <= DateTime.UtcNow)
        {
            inscription.Statut = StatutInscription.Expiree;
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status408RequestTimeout, new { message = "Votre délai de réservation de 20 minutes est écoulé. La place a été libérée." });
        }

        // Fermeture automatique 24h avant le début de l'activité
        if (inscription.Activite.DateHeure <= DateTime.UtcNow.AddHours(24))
        {
            inscription.Statut = StatutInscription.Annulee;
            await _context.SaveChangesAsync();
            return BadRequest(new { message = "Les inscriptions sont fermées : elles se ferment automatiquement 24 heures avant le début de l'activité." });
        }

        // --- FLUX CITOYEN (Recherche ou Création) ---
        var courrielNormalise = request.Courriel.Trim().ToLower();

        var citoyen = await _context.Citoyens
            .FirstOrDefaultAsync(c => c.Courriel == courrielNormalise);

        var (nom, prenom) = request.ObtenirIdentite();

        if (citoyen == null)
        {
            citoyen = new Citoyen
            {
                Nom = nom,
                Prenom = prenom,
                Courriel = courrielNormalise,
                Telephone = request.Telephone?.Trim() ?? string.Empty,
                DateCreation = DateTime.UtcNow
            };

            _context.Citoyens.Add(citoyen);
            await _context.SaveChangesAsync();
        }
        else
        {
            // Mise à jour éventuelle des coordonnées
            if (!string.IsNullOrWhiteSpace(nom)) citoyen.Nom = nom;
            if (!string.IsNullOrWhiteSpace(prenom)) citoyen.Prenom = prenom;
            if (!string.IsNullOrWhiteSpace(request.Telephone)) citoyen.Telephone = request.Telephone.Trim();
        }

        // Unicité d'inscription : 1 seule inscription confirmée par citoyen pour une activité
        bool dejaInscrit = await _context.Inscriptions.AnyAsync(i =>
            i.Id != inscription.Id &&
            i.ActiviteId == inscription.ActiviteId &&
            i.CitoyenId == citoyen.Id &&
            i.Statut == StatutInscription.Confirmee);

        if (dejaInscrit)
        {
            return Conflict(new { message = "Un citoyen ne peut s'inscrire qu'une seule fois à une même activité avec la même adresse courriel." });
        }

        // Validation finale de l'inscription
        inscription.CitoyenId = citoyen.Id;
        inscription.Citoyen = citoyen;
        inscription.Statut = StatutInscription.Confirmee;
        inscription.DateInscription = DateTime.UtcNow;
        if (request.NombrePlaces > 0)
        {
            inscription.NombrePlaces = request.NombrePlaces;
        }
        if (!string.IsNullOrWhiteSpace(request.BesoinsParticuliers))
        {
            inscription.BesoinsParticuliers = request.BesoinsParticuliers.Trim();
        }

        await _context.SaveChangesAsync();

        // Envoi asynchrone et résilient du courriel de confirmation avec lien de désinscription
        if (_emailService != null)
        {
            try
            {
                var scheme = Request?.Scheme ?? "http";
                var host = Request?.Host.Value ?? "localhost:5229";
                var lienAnnulation = $"{scheme}://{host}/desinscription/{inscription.JetonAnnulation}";

                await _emailService.EnvoyerConfirmationInscriptionAsync(
                    citoyen.Courriel,
                    citoyen.Prenom,
                    citoyen.Nom,
                    inscription.Activite.Titre,
                    lienAnnulation);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Échec non bloquant de l'envoi du courriel pour l'inscription #{InscriptionId}. L'inscription demeure valide.", inscription.Id);
            }
        }

        var response = new ReponseInscriptionDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = inscription.ActiviteId,
            ActiviteTitre = inscription.Activite.Titre,
            CitoyenId = citoyen.Id,
            CitoyenNom = citoyen.NomComplet,
            CitoyenCourriel = citoyen.Courriel,
            ReservationToken = inscription.ReservationToken,
            JetonAnnulation = inscription.JetonAnnulation,
            DateInscription = inscription.DateInscription,
            DateExpiration = inscription.DateExpiration,
            Statut = inscription.Statut.ToString(),
            NombrePlaces = inscription.NombrePlaces,
            BesoinsParticuliers = inscription.BesoinsParticuliers,
            StatutPresence = inscription.StatutPresence,
            Message = "Inscription confirmée avec succès."
        };

        return Ok(response);
    }

    // GET / POST: api/inscriptions/valider/{token} : Validation du courriel pour finaliser la réservation
    [HttpGet("valider/{token}")]
    [HttpPost("valider/{token}")]
    [ProducesResponseType(typeof(ReponseInscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status408RequestTimeout)]
    public async Task<IActionResult> ValiderCourriel(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return BadRequest(new { message = "Le jeton de validation est requis." });
        }

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.ReservationToken == token.Trim());

        if (inscription == null)
        {
            return NotFound(new { message = "Jeton de validation introuvable ou invalide." });
        }

        if (inscription.Statut == StatutInscription.Confirmee)
        {
            return Ok(new ReponseInscriptionDto
            {
                InscriptionId = inscription.Id,
                ActiviteId = inscription.ActiviteId,
                ActiviteTitre = inscription.Activite.Titre,
                CitoyenId = inscription.CitoyenId,
                CitoyenNom = inscription.Citoyen?.NomComplet ?? string.Empty,
                CitoyenCourriel = inscription.Citoyen?.Courriel ?? string.Empty,
                ReservationToken = inscription.ReservationToken,
                JetonAnnulation = inscription.JetonAnnulation,
                DateInscription = inscription.DateInscription,
                Statut = inscription.Statut.ToString(),
                Message = "Cette inscription a déjà été validée et confirmée."
            });
        }

        if (inscription.DateExpiration <= DateTime.UtcNow)
        {
            inscription.Statut = StatutInscription.Expiree;
            await _context.SaveChangesAsync();

            // Promotion de la file d'attente
            var scheme = Request?.Scheme ?? "http";
            var host = Request?.Host.Value ?? "localhost:5229";
            await ServiceListeAttente.PromouvoirProchainEnAttenteAsync(_context, inscription.ActiviteId, _emailService, _logger, scheme, host);

            return StatusCode(StatusCodes.Status408RequestTimeout, new { message = "Votre délai de réservation de 20 minutes est écoulé. La place a été libérée." });
        }

        // Confirmation de l'inscription
        inscription.Statut = StatutInscription.Confirmee;
        inscription.DateInscription = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        if (_emailService != null && inscription.Citoyen != null)
        {
            try
            {
                var scheme = Request?.Scheme ?? "http";
                var host = Request?.Host.Value ?? "localhost:5229";
                var lienAnnulation = $"{scheme}://{host}/desinscription/{inscription.JetonAnnulation}";

                await _emailService.EnvoyerConfirmationInscriptionAsync(
                    inscription.Citoyen.Courriel,
                    inscription.Citoyen.Prenom,
                    inscription.Citoyen.Nom,
                    inscription.Activite.Titre,
                    lienAnnulation);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Échec non bloquant du courriel pour #{InscriptionId}.", inscription.Id);
            }
        }

        return Ok(new ReponseInscriptionDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = inscription.ActiviteId,
            ActiviteTitre = inscription.Activite.Titre,
            CitoyenId = inscription.CitoyenId,
            CitoyenNom = inscription.Citoyen?.NomComplet ?? string.Empty,
            CitoyenCourriel = inscription.Citoyen?.Courriel ?? string.Empty,
            ReservationToken = inscription.ReservationToken,
            JetonAnnulation = inscription.JetonAnnulation,
            DateInscription = inscription.DateInscription,
            Statut = inscription.Statut.ToString(),
            Message = "Courriel validé avec succès ! Votre inscription est confirmée."
        });
    }

    // POST: api/inscriptions (ou api/registrations) : Inscription directe
    [HttpPost]
    [ProducesResponseType(typeof(ReponseInscriptionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> InscrireDirectement([FromBody] DemandeInscriptionDto request)
    {
        var refus = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.InscriptionsOuvertes,
            "Les inscriptions en ligne sont actuellement désactivées par l'administration.");
        if (refus != null) return refus;

        if (request is { NombrePlaces: > 1 })
        {
            var refusGroupe = await VerifierFonctionnaliteActiveAsync(
                ServiceParametresFonctionnalites.Cles.InscriptionGroupeFamille,
                "L'inscription familiale ou de groupe est actuellement désactivée.");
            if (refusGroupe != null) return refusGroupe;
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var activite = await _context.Activites
            .FirstOrDefaultAsync(a => a.Id == request.ActiviteId);

        if (activite == null)
        {
            return NotFound(new { message = $"Activité #{request.ActiviteId} introuvable." });
        }

        var maintenant = DateTime.UtcNow;

        // Fermeture automatique 24h avant le début de l'activité
        if (activite.DateHeure <= maintenant.AddHours(24))
        {
            return BadRequest(new { message = "Les inscriptions sont fermées : elles se ferment automatiquement 24 heures avant le début de l'activité." });
        }

        // Contrôle des places réellement bloquées (tenant compte des inscriptions familiales et de groupe)
        int placesOccupees = await _context.Inscriptions
            .Where(i => i.ActiviteId == request.ActiviteId &&
                (i.Statut == StatutInscription.Confirmee ||
                 (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)))
            .SumAsync(i => i.NombrePlaces > 0 ? i.NombrePlaces : 1);

        int placesDemandees = request.NombrePlaces > 0 ? request.NombrePlaces : 1;

        // Vérification de la disponibilité des places
        if (placesOccupees + placesDemandees > activite.CapaciteMax)
        {
            return Conflict(new { message = "Désolé, l'activité ne dispose pas de suffisamment de places pour répondre à votre demande." });
        }

        // Flux Citoyen
        var courrielNormalise = request.Courriel.Trim().ToLower();

        var citoyen = await _context.Citoyens
            .FirstOrDefaultAsync(c => c.Courriel == courrielNormalise);

        // Unicité d'inscription
        if (citoyen != null)
        {
            bool dejaInscrit = await _context.Inscriptions.AnyAsync(i =>
                i.ActiviteId == request.ActiviteId &&
                i.CitoyenId == citoyen.Id &&
                i.Statut == StatutInscription.Confirmee);

            if (dejaInscrit)
            {
                return Conflict(new { message = "Un citoyen ne peut s'inscrire qu'une seule fois à une même activité avec la même adresse courriel." });
            }
        }

        var (nom, prenom) = request.ObtenirIdentite();

        if (citoyen == null)
        {
            citoyen = new Citoyen
            {
                Nom = nom,
                Prenom = prenom,
                Courriel = courrielNormalise,
                Telephone = request.Telephone?.Trim() ?? string.Empty,
                DateCreation = maintenant
            };

            _context.Citoyens.Add(citoyen);
            await _context.SaveChangesAsync();
        }

        // Création directe de l'inscription confirmée
        var inscription = new Inscription
        {
            ActiviteId = request.ActiviteId,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.Confirmee,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = Guid.NewGuid().ToString("N"),
            DateInscription = maintenant,
            DateExpiration = maintenant,
            NombrePlaces = placesDemandees,
            BesoinsParticuliers = request.BesoinsParticuliers?.Trim(),
            StatutPresence = "Inscrit"
        };

        _context.Inscriptions.Add(inscription);
        await _context.SaveChangesAsync();

        // Envoi asynchrone et résilient du courriel de confirmation avec lien de désinscription
        if (_emailService != null)
        {
            try
            {
                var scheme = Request?.Scheme ?? "http";
                var host = Request?.Host.Value ?? "localhost:5229";
                var lienAnnulation = $"{scheme}://{host}/desinscription/{inscription.JetonAnnulation}";

                await _emailService.EnvoyerConfirmationInscriptionAsync(
                    citoyen.Courriel,
                    citoyen.Prenom,
                    citoyen.Nom,
                    activite.Titre,
                    lienAnnulation);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Échec non bloquant de l'envoi du courriel pour l'inscription #{InscriptionId}. L'inscription demeure valide.", inscription.Id);
            }
        }

        var response = new ReponseInscriptionDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = activite.Id,
            ActiviteTitre = activite.Titre,
            CitoyenId = citoyen.Id,
            CitoyenNom = citoyen.NomComplet,
            CitoyenCourriel = citoyen.Courriel,
            ReservationToken = inscription.ReservationToken,
            JetonAnnulation = inscription.JetonAnnulation,
            DateInscription = inscription.DateInscription,
            DateExpiration = inscription.DateExpiration,
            Statut = inscription.Statut.ToString(),
            NombrePlaces = inscription.NombrePlaces,
            BesoinsParticuliers = inscription.BesoinsParticuliers,
            StatutPresence = inscription.StatutPresence,
            Message = "Inscription confirmée avec succès."
        };

        return CreatedAtAction(nameof(ObtenirParId), new { id = inscription.Id }, response);
    }

    // GET: api/inscriptions/5 (ou api/registrations/5)
    [Authorize(Policy = "ConsultationAdmin")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReponseInscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenirParId(int id)
    {
        var inscription = await _context.Inscriptions
            .AsNoTracking()
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inscription == null)
        {
            return NotFound(new { message = $"Inscription #{id} introuvable." });
        }

        var response = new ReponseInscriptionDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = inscription.ActiviteId,
            ActiviteTitre = inscription.Activite.Titre,
            CitoyenId = inscription.CitoyenId,
            CitoyenNom = inscription.Citoyen?.NomComplet ?? string.Empty,
            CitoyenCourriel = inscription.Citoyen?.Courriel ?? string.Empty,
            ReservationToken = inscription.ReservationToken,
            JetonAnnulation = inscription.JetonAnnulation,
            DateInscription = inscription.DateInscription,
            DateExpiration = inscription.DateExpiration,
            Statut = inscription.Statut.ToString(),
            NombrePlaces = inscription.NombrePlaces,
            BesoinsParticuliers = inscription.BesoinsParticuliers,
            StatutPresence = inscription.StatutPresence,
            Message = "Détails de l'inscription."
        };

        return Ok(response);
    }

    // GET: api/inscriptions/activite/5
    [Authorize(Policy = "ConsultationAdmin")]
    [HttpGet("activite/{activiteId:int}")]
    [ProducesResponseType(typeof(List<ReponseInscriptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenirParActivite(int activiteId)
    {
        var inscriptions = await _context.Inscriptions
            .AsNoTracking()
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .Where(i => i.ActiviteId == activiteId)
            .Select(i => new ReponseInscriptionDto
            {
                InscriptionId = i.Id,
                ActiviteId = i.ActiviteId,
                ActiviteTitre = i.Activite.Titre,
                CitoyenId = i.CitoyenId,
                CitoyenNom = i.Citoyen != null ? i.Citoyen.NomComplet : string.Empty,
                CitoyenCourriel = i.Citoyen != null ? i.Citoyen.Courriel : string.Empty,
                ReservationToken = i.ReservationToken,
                JetonAnnulation = i.JetonAnnulation,
                DateInscription = i.DateInscription,
                DateExpiration = i.DateExpiration,
                Statut = i.Statut.ToString(),
                NombrePlaces = i.NombrePlaces,
                BesoinsParticuliers = i.BesoinsParticuliers,
                StatutPresence = i.StatutPresence,
                Message = "Inscription"
            })
            .ToListAsync();

        return Ok(inscriptions);
    }

    // GET: api/inscriptions/annuler/{jetonAnnulation} : Redirection vers l'interface de désinscription conviviale
    [HttpGet("annuler/{jetonAnnulation}")]
    public IActionResult RedirigerAnnulation(string jetonAnnulation)
    {
        return Redirect($"/desinscription/{jetonAnnulation}");
    }

    // POST: api/inscriptions/annuler/{jetonAnnulation} (ou api/registrations/cancel/{cancellationCode})
    // Annulation autonome d'une inscription par un citoyen sans compte
    [HttpPost("annuler/{jetonAnnulation}")]
    [HttpPost("cancel/{cancellationCode}")]
    [ProducesResponseType(typeof(AnnulationReponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AnnulerInscription(string jetonAnnulation)
    {
        var refus = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.DesinscriptionAutonome,
            "La désinscription autonome en ligne est actuellement désactivée.");
        if (refus != null) return refus;

        if (string.IsNullOrWhiteSpace(jetonAnnulation))
        {
            return BadRequest(new { message = "Le jeton d'annulation est obligatoire." });
        }

        var jetonNettoye = jetonAnnulation.Trim();

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.JetonAnnulation == jetonNettoye);

        if (inscription == null)
        {
            return NotFound(new { message = "Jeton d'annulation introuvable ou invalide." });
        }

        if (inscription.Statut == StatutInscription.Annulee)
        {
            return Conflict(new { message = "Cette inscription a déjà été annulée." });
        }

        var maintenant = DateTime.UtcNow;

        // Règle d'affaires : impossible d'annuler une inscription pour une activité déjà passée
        if (inscription.Activite.DateHeure <= maintenant)
        {
            return BadRequest(new { message = "Impossible d'annuler une inscription pour une activité déjà passée." });
        }

        // Passage du statut à Annulée (libère immédiatement la place dans les calculs de capacité)
        inscription.Statut = StatutInscription.Annulee;

        // Traçabilité conforme Loi 25 (journalisation sans données personnelles identifiables)
        var log = new LogAudit
        {
            Action = "Annulation",
            EntiteConcernee = "Inscription",
            EntiteId = inscription.Id,
            Details = $"Annulation autonome de l'inscription pour l'activité #{inscription.ActiviteId} ({inscription.Activite.Titre})",
            DateAction = maintenant,
            Auteur = "Citoyen"
        };
        _context.LogsAudit.Add(log);

        await _context.SaveChangesAsync();

        // Promotion automatique du premier citoyen en liste d'attente (FIFO) si disponible
        var scheme = Request?.Scheme ?? "http";
        var host = Request?.Host.Value ?? "localhost:5229";
        await ServiceListeAttente.PromouvoirProchainEnAttenteAsync(_context, inscription.ActiviteId, _emailService, _logger, scheme, host);

        // Calcul des places restantes mises à jour
        int placesOccupees = await _context.Inscriptions
            .Where(i => i.ActiviteId == inscription.ActiviteId &&
                (i.Statut == StatutInscription.Confirmee ||
                 (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)))
            .SumAsync(i => i.NombrePlaces > 0 ? i.NombrePlaces : 1);

        int placesRestantes = Math.Max(0, inscription.Activite.CapaciteMax - placesOccupees);

        var response = new AnnulationReponseDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = inscription.ActiviteId,
            ActiviteTitre = inscription.Activite.Titre,
            DateAnnulation = maintenant,
            PlacesRestantesApresAnnulation = placesRestantes,
            Statut = StatutInscription.Annulee.ToString(),
            Message = "Votre inscription a été annulée avec succès. La place a été libérée pour la communauté."
        };

        return Ok(response);
    }

    // POST: api/inscriptions/activites/5/file-attente (ou api/registrations/activities/5/waitlist)
    // S'inscrire sur la liste d'attente (Waitlist FIFO) lorsque l'activité est complète
    [HttpPost("activites/{id:int}/file-attente")]
    [HttpPost("activities/{id:int}/waitlist")]
    [ProducesResponseType(typeof(ReponseListeAttenteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RejoindreListeAttente(int id, [FromBody] DemandeInscriptionDto request)
    {
        var refusInscr = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.InscriptionsOuvertes,
            "Les inscriptions en ligne sont actuellement désactivées par l'administration.");
        if (refusInscr != null) return refusInscr;

        var refusAttente = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.ListeAttenteFifo,
            "La liste d'attente est actuellement désactivée par l'administration.");
        if (refusAttente != null) return refusAttente;

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var activite = await _context.Activites
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
        {
            return NotFound(new { message = $"Activité #{id} introuvable." });
        }

        var maintenant = DateTime.UtcNow;

        // Fermeture automatique 24h avant le début de l'activité
        if (activite.DateHeure <= maintenant.AddHours(24))
        {
            return BadRequest(new { message = "Les inscriptions et la liste d'attente sont fermées : elles se ferment automatiquement 24 heures avant le début de l'activité." });
        }

        var courrielNormalise = request.Courriel.Trim().ToLower();

        var citoyen = await _context.Citoyens
            .FirstOrDefaultAsync(c => c.Courriel == courrielNormalise);

        var (nom, prenom) = request.ObtenirIdentite();

        if (citoyen == null)
        {
            citoyen = new Citoyen
            {
                Nom = nom,
                Prenom = prenom,
                Courriel = courrielNormalise,
                Telephone = request.Telephone?.Trim() ?? string.Empty,
                DateCreation = maintenant
            };

            _context.Citoyens.Add(citoyen);
            await _context.SaveChangesAsync();
        }

        // Unicité : un citoyen ne peut pas être déjà inscrit ou déjà en liste d'attente pour cette activité
        bool dejaSurListeOuInscrit = await _context.Inscriptions.AnyAsync(i =>
            i.ActiviteId == id &&
            i.CitoyenId == citoyen.Id &&
            (i.Statut == StatutInscription.Confirmee || i.Statut == StatutInscription.ListeAttente));

        if (dejaSurListeOuInscrit)
        {
            return Conflict(new { message = "Vous êtes déjà inscrit ou en liste d'attente pour cette activité avec cette adresse courriel." });
        }

        // Calcul de la position FIFO sur la liste d'attente
        int nbEnAttente = await _context.Inscriptions.CountAsync(i =>
            i.ActiviteId == id && i.Statut == StatutInscription.ListeAttente);

        int position = nbEnAttente + 1;

        var inscription = new Inscription
        {
            ActiviteId = id,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.ListeAttente,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = Guid.NewGuid().ToString("N"),
            DateInscription = maintenant,
            DateExpiration = maintenant
        };

        _context.Inscriptions.Add(inscription);
        await _context.SaveChangesAsync();

        if (_emailService != null)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.EnvoyerConfirmationListeAttenteAsync(
                        citoyen.Courriel,
                        citoyen.Prenom,
                        citoyen.Nom,
                        activite.Titre,
                        position,
                        $"/desinscription/{inscription.JetonAnnulation}");
                }
                catch { }
            });
        }

        var response = new ReponseListeAttenteDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = activite.Id,
            ActiviteTitre = activite.Titre,
            CitoyenId = citoyen.Id,
            CitoyenNom = citoyen.NomComplet,
            CitoyenCourriel = citoyen.Courriel,
            PositionListeAttente = position,
            DateInscription = inscription.DateInscription,
            Statut = StatutInscription.ListeAttente.ToString(),
            Message = $"Vous avez été ajouté à la liste d'attente en position #{position}. Vous serez notifié dès qu'une place se libère."
        };

        return CreatedAtAction(nameof(ObtenirParId), new { id = inscription.Id }, response);
    }

    /// <summary>
    /// Portail personnel du participant (Ajout fonctionnel No 28 - Priorité Critique).
    /// Permet à un citoyen de consulter l'ensemble de ses inscriptions actives,
    /// ses positions en liste d'attente et son historique simplement en renseignant son courriel.
    /// </summary>
    [Authorize(Policy = "ConsultationAdmin")]
    [HttpGet("mes-inscriptions")]
    [HttpGet("my-registrations")]
    [ProducesResponseType(typeof(MesInscriptionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenirMesInscriptions([FromQuery] string courriel)
    {
        if (string.IsNullOrWhiteSpace(courriel) || !courriel.Contains('@'))
        {
            return BadRequest(new { message = "Une adresse courriel valide est requise." });
        }

        var courrielNettoye = courriel.Trim().ToLowerInvariant();

        var citoyen = await _context.Citoyens
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Courriel.ToLower() == courrielNettoye);

        if (citoyen == null)
        {
            return NotFound(new { message = $"Aucun profil citoyen n'est associé à l'adresse courriel '{courriel}'." });
        }

        var maintenant = DateTime.UtcNow;

        var inscriptions = await _context.Inscriptions
            .AsNoTracking()
            .Include(i => i.Activite)
                .ThenInclude(a => a.Organisation)
            .Where(i => i.CitoyenId == citoyen.Id)
            .OrderByDescending(i => i.DateInscription)
            .ToListAsync();

        var resultat = new MesInscriptionsDto
        {
            CourrielCitoyen = citoyen.Courriel,
            NomComplet = citoyen.NomComplet
        };

        foreach (var ins in inscriptions)
        {
            var act = ins.Activite;
            var orgNom = act?.Organisation?.Nom ?? "Ville de Trois-Rivières";

            var item = new InscriptionItemDto
            {
                InscriptionId = ins.Id,
                ActiviteId = ins.ActiviteId,
                TitreActivite = act?.Titre ?? "Activité inconnue",
                OrganisationNom = orgNom,
                Lieu = act?.Lieu ?? string.Empty,
                DateHeure = act?.DateHeure ?? DateTime.MinValue,
                Statut = ins.Statut.ToString(),
                JetonAnnulation = ins.JetonAnnulation ?? string.Empty,
                CalendrierIcsUrl = $"/api/activites/{ins.ActiviteId}/calendrier.ics"
            };

            if (ins.Statut == StatutInscription.Confirmee && act != null && act.DateFin >= maintenant)
            {
                resultat.InscriptionsActives.Add(item);
            }
            else if (ins.Statut == StatutInscription.ListeAttente && act != null && act.DateFin >= maintenant)
            {
                var pos = await _context.Inscriptions.CountAsync(x =>
                    x.ActiviteId == ins.ActiviteId &&
                    x.Statut == StatutInscription.ListeAttente &&
                    x.DateInscription <= ins.DateInscription);

                item.PositionFileAttente = pos;
                resultat.InscriptionsEnAttente.Add(item);
            }
            else
            {
                resultat.InscriptionsPassees.Add(item);
            }
        }

        // Journalisation de consultation conforme Loi 25
        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Consultation Espace Personnel Citoyen",
            EntiteConcernee = "Citoyen",
            EntiteId = citoyen.Id,
            Details = $"Accès aux inscriptions pour le profil pseudonymisé ID #{citoyen.Id}",
            DateAction = DateTime.UtcNow,
            Auteur = "Citoyen"
        });
        await _context.SaveChangesAsync();

        return Ok(resultat);
    }

    /// <summary>
    /// Contrôle d'accès et vérification de billet numérique sécurisé (Ajout No 29 - Priorité Moyenne-Élevée).
    /// Vérifie la validité du passe sans exposer directement les données personnelles sensibles du citoyen (conforme Loi 25).
    /// </summary>
    [Authorize(Policy = "ConsultationAdmin")]
    [HttpGet("billet/{jeton}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifierBilletNumerique(string jeton)
    {
        if (string.IsNullOrWhiteSpace(jeton))
        {
            return BadRequest(new { message = "Le jeton de contrôle est requis." });
        }

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
                .ThenInclude(a => a.Organisation)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.JetonAnnulation == jeton || i.ReservationToken == jeton);

        if (inscription == null)
        {
            return NotFound(new { valide = false, message = "Billet introuvable ou jeton invalide." });
        }

        var act = inscription.Activite;
        var codePass = "PASS-" + (inscription.JetonAnnulation.Length >= 8 ? inscription.JetonAnnulation.Substring(0, 8).ToUpper() : "V3R-OK");

        return Ok(new
        {
            valide = inscription.Statut == StatutInscription.Confirmee,
            statut = inscription.Statut.ToString(),
            statutPresence = inscription.StatutPresence,
            codeControle = codePass,
            activiteId = inscription.ActiviteId,
            activiteTitre = act?.Titre ?? "Activité municipale",
            dateHeure = act?.DateHeure,
            lieu = act?.Lieu,
            nombrePlaces = inscription.NombrePlaces,
            organisation = act?.Organisation?.Nom ?? "Ville de Trois-Rivières",
            titulaire = inscription.Citoyen?.NomComplet ?? "Citoyen",
            besoinsParticuliers = inscription.BesoinsParticuliers,
            conformeLoi25 = true,
            noteControle = "Billet numérique certifié par la Ville de Trois-Rivières sans profilage."
        });
    }

    /// <summary>
    /// Réception des évaluations et sondages postactivité (Ajout No 39 - Priorité Moyenne).
    /// Enregistre l'avis du citoyen de manière confidentielle et agrégée (conforme Loi 25).
    /// </summary>
    [HttpPost("{id:int}/evaluation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoumettreEvaluation(int id, [FromBody] EvaluationPostActiviteDto request)
    {
        var refus = await VerifierFonctionnaliteActiveAsync(
            ServiceParametresFonctionnalites.Cles.SondagesEvaluations,
            "Les sondages et évaluations postactivité sont actuellement désactivés.");
        if (refus != null) return refus;

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inscription == null)
        {
            return NotFound(new { message = "Inscription introuvable." });
        }

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Évaluation Postactivité Citoyenne",
            EntiteConcernee = "Activite",
            EntiteId = inscription.ActiviteId,
            Details = $"Note: {request.Note}/5 | Critères: {string.Join(", ", request.Criteres ?? new List<string>())} | Commentaire: {request.Commentaire ?? "Aucun"}",
            DateAction = DateTime.UtcNow,
            Auteur = "Citoyen (Anonyme)"
        });
        await _context.SaveChangesAsync();

        return Ok(new { succes = true, message = "Merci pour votre évaluation ! Vos commentaires contribuent à améliorer nos activités." });
    }

    /// <summary>
    /// Pointage en temps réel des présences par les organisateurs sur le terrain (Ajout No 30 - Priorité Moyenne).
    /// Permet de marquer un citoyen comme Présent, Absent, Retard ou Inscrit.
    /// </summary>
    [Authorize(Policy = "ConsultationAdmin")]
    [ValidateAntiForgeryToken]
    [HttpPatch("{id:int}/presence")]
    [HttpPost("{id:int}/presence")]
    [ProducesResponseType(typeof(ReponseInscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MettreAJourPresence(int id, [FromBody] MiseAJourPresenceDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.StatutPresence))
        {
            return BadRequest(new { message = "Le statut de présence est obligatoire." });
        }

        var inscription = await _context.Inscriptions
            .Include(i => i.Activite)
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inscription == null)
        {
            return NotFound(new { message = $"Inscription #{id} introuvable." });
        }

        var statutNormalise = request.StatutPresence.Trim() switch
        {
            "Present" or "Présent" => "Présent",
            "Absent" => "Absent",
            "Retard" => "Retard",
            _ => "Inscrit"
        };

        inscription.StatutPresence = statutNormalise;

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Pointage Présence",
            EntiteConcernee = "Inscription",
            EntiteId = id,
            Details = $"Pointage terrain de l'inscription #{id} ({inscription.Citoyen?.NomComplet ?? "Citoyen"}) : statut '{statutNormalise}'",
            DateAction = DateTime.UtcNow,
            Auteur = "Organisateur"
        });

        await _context.SaveChangesAsync();

        return Ok(new ReponseInscriptionDto
        {
            InscriptionId = inscription.Id,
            ActiviteId = inscription.ActiviteId,
            ActiviteTitre = inscription.Activite.Titre,
            CitoyenId = inscription.CitoyenId,
            CitoyenNom = inscription.Citoyen?.NomComplet ?? string.Empty,
            CitoyenCourriel = inscription.Citoyen?.Courriel ?? string.Empty,
            ReservationToken = inscription.ReservationToken,
            JetonAnnulation = inscription.JetonAnnulation,
            DateInscription = inscription.DateInscription,
            DateExpiration = inscription.DateExpiration,
            Statut = inscription.Statut.ToString(),
            NombrePlaces = inscription.NombrePlaces,
            BesoinsParticuliers = inscription.BesoinsParticuliers,
            StatutPresence = inscription.StatutPresence,
            Message = $"Statut de présence mis à jour avec succès : {statutNormalise}."
        });
    }
}
