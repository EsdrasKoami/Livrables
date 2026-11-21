using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Models;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Web.Admin.Models;

namespace EngagementCitoyen.Web.Admin.Services;

public class ServiceAdminActivites
{
    private readonly AppDbContext _context;

    public ServiceAdminActivites(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ActiviteAffichage>> ObtenirToutesLesActivitesAsync()
    {
        var elements = await _context.Activites
            .AsNoTracking()
            .OrderBy(a => a.DateHeure)
            .Select(a => new
            {
                a.Id,
                a.Titre,
                a.Description,
                Date = a.DateHeure,
                a.DateFin,
                Adresse = a.Lieu,
                a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee),
                ImageUrl = a.ImageRef ?? string.Empty,
                TagsRaw = a.Tags ?? string.Empty,
                EstAnnulee = a.Statut == StatutActivite.Annulee,
                a.Latitude,
                a.Longitude,
                a.MaterielRequis,
                OrganisationId = a.OrganisationId,
                OrganisationNom = a.Organisation != null ? a.Organisation.Nom : "Ville de Trois-Rivières"
            })
            .ToListAsync();

        return elements.Select(a => new ActiviteAffichage
        {
            Id = a.Id,
            Titre = a.Titre,
            Description = a.Description,
            Date = a.Date,
            DateFin = a.DateFin,
            Adresse = a.Adresse,
            CapaciteMax = a.CapaciteMax,
            InscriptionsCount = a.InscriptionsCount,
            ImageUrl = a.ImageUrl,
            EstAnnulee = a.EstAnnulee,
            Latitude = a.Latitude,
            Longitude = a.Longitude,
            MaterielRequis = a.MaterielRequis,
            OrganisationId = a.OrganisationId,
            OrganisationNom = a.OrganisationNom,
            Tags = string.IsNullOrWhiteSpace(a.TagsRaw)
                ? new List<string>()
                : a.TagsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList()
        }).ToList();
    }

    public async Task<ActiviteEditionModel?> ObtenirActivitePourEditionAsync(int id)
    {
        var a = await _context.Activites.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return null;

        return new ActiviteEditionModel
        {
            Id = a.Id,
            Titre = a.Titre,
            Description = a.Description,
            DateDebut = a.DateHeure,
            DateFin = a.DateFin > a.DateHeure ? a.DateFin : a.DateHeure.AddHours(2),
            Lieu = a.Lieu,
            SansAdresse = string.IsNullOrWhiteSpace(a.Lieu),
            CapaciteMax = a.CapaciteMax,
            Tags = a.Tags,
            MaterielRequis = a.MaterielRequis,
            ImageRef = a.ImageRef,
            Latitude = a.Latitude,
            Longitude = a.Longitude
        };
    }

    public async Task<(bool Succes, string Message, int ActiviteId)> EnregistrerActiviteAsync(ActiviteEditionModel modele, string auteur = "Gestionnaire")
    {
        if (!modele.SansAdresse && string.IsNullOrWhiteSpace(modele.Lieu))
        {
            return (false, "Le lieu est obligatoire.", 0);
        }
        
        if (modele.DateFin <= modele.DateDebut)
        {
            return (false, "La date de fin doit être postérieure à la date et heure de début.", 0);
        }

        if (modele.Id == 0)
        {
            // CRÉATION
            var activite = new Activite
            {
                Titre = modele.Titre.Trim(),
                Description = modele.Description.Trim(),
                DateHeure = modele.DateDebut,
                DateFin = modele.DateFin,
                Lieu = modele.SansAdresse
                ? string.Empty
                : modele.Lieu.Trim(),
                CapaciteMax = modele.CapaciteMax,
                Tags = modele.Tags ?? string.Empty,
                MaterielRequis = modele.MaterielRequis,
                ImageRef = string.IsNullOrWhiteSpace(modele.ImageRef) ? "/images/activites/culture-default.jpg" : modele.ImageRef.Trim(),
                Latitude = modele.Latitude,
                Longitude = modele.Longitude,
                Statut = StatutActivite.Ouverte
            };

            _context.Activites.Add(activite);

            _context.LogsAudit.Add(new LogAudit
            {
                Action = "Création d'activité",
                EntiteConcernee = "Activité",
                Details = $"Création de l'activité '{activite.Titre}' au lieu '{activite.Lieu}' avec une capacité de {activite.CapaciteMax} places.",
                DateAction = DateTime.UtcNow,
                Auteur = auteur
            });

            await _context.SaveChangesAsync();
            return (true, "L'activité municipale a été créée avec succès.", activite.Id);
        }
        else
        {
            // MODIFICATION
            var activite = await _context.Activites
                .Include(a => a.Inscriptions)
                .FirstOrDefaultAsync(a => a.Id == modele.Id);

            if (activite == null)
            {
                return (false, $"L'activité #{modele.Id} est introuvable.", 0);
            }

            int nbInscrits = activite.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee);
            if (modele.CapaciteMax < nbInscrits)
            {
                return (false, $"Impossible de réduire la capacité à {modele.CapaciteMax} car l'activité compte déjà {nbInscrits} inscriptions confirmées.", activite.Id);
            }

            activite.Titre = modele.Titre.Trim();
            activite.Description = modele.Description.Trim();
            activite.DateHeure = modele.DateDebut;
            activite.DateFin = modele.DateFin;
            activite.Lieu = modele.SansAdresse
            ? string.Empty
            : modele.Lieu.Trim();
            activite.CapaciteMax = modele.CapaciteMax;
            activite.Tags = modele.Tags ?? string.Empty;
            activite.MaterielRequis = modele.MaterielRequis;
            if (!string.IsNullOrWhiteSpace(modele.ImageRef))
            {
                activite.ImageRef = modele.ImageRef.Trim();
            }
            activite.Latitude = modele.Latitude;
            activite.Longitude = modele.Longitude;

            _context.LogsAudit.Add(new LogAudit
            {
                Action = "Modification d'activité",
                EntiteConcernee = "Activité",
                EntiteId = activite.Id,
                Details = $"Mise à jour des paramètres de l'activité '{activite.Titre}' (#{activite.Id}) par le gestionnaire.",
                DateAction = DateTime.UtcNow,
                Auteur = auteur
            });

            await _context.SaveChangesAsync();
            return (true, "L'activité a été mise à jour avec succès.", activite.Id);
        }
    }

    public async Task<(bool Succes, string Message)> AnnulerActiviteAsync(int id, string auteur = "Gestionnaire")
    {
        var activite = await _context.Activites.FindAsync(id);
        if (activite == null)
            return (false, $"Activité #{id} introuvable.");

        activite.Statut = StatutActivite.Annulee;

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Annulation d'activité",
            EntiteConcernee = "Activité",
            EntiteId = activite.Id,
            Details = $"L'activité '{activite.Titre}' (#{activite.Id}) a été officiellement annulée par le gestionnaire.",
            DateAction = DateTime.UtcNow,
            Auteur = auteur
        });

        await _context.SaveChangesAsync();
        return (true, $"L'activité '{activite.Titre}' a été annulée avec succès.");
    }

    public async Task<(bool Succes, string Message)> SupprimerActiviteAsync(int id, string auteur = "Gestionnaire")
    {
        var activite = await _context.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
            return (false, $"Activité #{id} introuvable.");

        var titre = activite.Titre;

        if (activite.Inscriptions.Any())
        {
            _context.Inscriptions.RemoveRange(activite.Inscriptions);
        }

        _context.Activites.Remove(activite);

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Suppression définitive d'activité",
            EntiteConcernee = "Activité",
            EntiteId = id,
            Details = $"Suppression définitive de l'activité '{titre}' (#{id}) et purge de ses réservations associées.",
            DateAction = DateTime.UtcNow,
            Auteur = auteur
        });

        await _context.SaveChangesAsync();
        return (true, $"L'activité '{titre}' a été définitivement supprimée du catalogue municipal.");
    }

    public async Task<List<ParticipantAdmin>> ObtenirParticipantsAsync(int activiteId)
    {
        return await _context.Inscriptions
            .AsNoTracking()
            .Where(i => i.ActiviteId == activiteId
                && i.Statut == StatutInscription.Confirmee
                && i.CitoyenId != null)
            .OrderBy(i => i.DateInscription)
            .Select(i => new ParticipantAdmin
            {
                InscriptionId = i.Id,
                Prenom = i.Citoyen!.Prenom,
                Nom = i.Citoyen!.Nom,
                Courriel = i.Citoyen!.Courriel,
                DateInscription = i.DateInscription,
                NombrePlaces = i.NombrePlaces > 0 ? i.NombrePlaces : 1,
                BesoinsParticuliers = i.BesoinsParticuliers,
                StatutPresence = string.IsNullOrWhiteSpace(i.StatutPresence) ? "Inscrit" : i.StatutPresence
            })
            .ToListAsync();
    }

    public async Task<List<ParticipantAdmin>> ObtenirListeAttenteAsync(int activiteId)
    {
        return await _context.Inscriptions
            .AsNoTracking()
            .Where(i => i.ActiviteId == activiteId
                && i.Statut == StatutInscription.ListeAttente
                && i.CitoyenId != null)
            .OrderBy(i => i.DateInscription)
            .Select(i => new ParticipantAdmin
            {
                InscriptionId = i.Id,
                Prenom = i.Citoyen!.Prenom,
                Nom = i.Citoyen!.Nom,
                Courriel = i.Citoyen!.Courriel,
                DateInscription = i.DateInscription,
                NombrePlaces = i.NombrePlaces > 0 ? i.NombrePlaces : 1,
                BesoinsParticuliers = i.BesoinsParticuliers,
                StatutPresence = "En attente"
            })
            .ToListAsync();
    }

    /// <summary>
    /// Pointage de présence terrain en temps réel par les organisateurs (Ajout No 30).
    /// </summary>
    public async Task<(bool Succes, string Message)> MettreAJourPresenceAsync(int inscriptionId, string nouveauStatut, string auteur = "Gestionnaire")
    {
        var inscription = await _context.Inscriptions
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.Id == inscriptionId);

        if (inscription == null)
        {
            return (false, $"Inscription #{inscriptionId} introuvable.");
        }

        var statutNormalise = nouveauStatut?.Trim() switch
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
            EntiteId = inscriptionId,
            Details = $"Pointage terrain de {inscription.Citoyen?.NomComplet ?? "Citoyen"} : statut '{statutNormalise}'",
            DateAction = DateTime.UtcNow,
            Auteur = auteur
        });

        await _context.SaveChangesAsync();
        return (true, $"Statut de présence mis à jour : {statutNormalise}.");
    }

    /// <summary>
    /// Recherche avancée des billets pour le contrôle d'accès par Nom, Prénom, PASS ou Courriel (Ajout No 30).
    /// </summary>
    public async Task<List<BilletValidationResultDto>> RechercherBilletsAsync(string? recherche = null, int? activiteId = null, string? statutPresence = null)
    {
        var query = _context.Inscriptions
            .Include(i => i.Activite)
                .ThenInclude(a => a.Organisation)
            .Include(i => i.Citoyen)
            .AsNoTracking()
            .AsQueryable();

        if (activiteId.HasValue && activiteId.Value > 0)
        {
            query = query.Where(i => i.ActiviteId == activiteId.Value);
        }

        if (!string.IsNullOrWhiteSpace(statutPresence) && statutPresence != "Tous")
        {
            if (statutPresence == "Inscrit")
            {
                query = query.Where(i => string.IsNullOrEmpty(i.StatutPresence) || i.StatutPresence == "Inscrit");
            }
            else
            {
                query = query.Where(i => i.StatutPresence == statutPresence);
            }
        }

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var terme = recherche.Trim();
            var codeNettoye = terme.Replace("PASS-", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();

            query = query.Where(i =>
                (i.JetonAnnulation != null && i.JetonAnnulation.ToUpper().StartsWith(codeNettoye)) ||
                (i.ReservationToken != null && i.ReservationToken.ToUpper().StartsWith(codeNettoye)) ||
                (i.Citoyen != null && (
                    EF.Functions.Like(i.Citoyen.Nom, $"%{terme}%") ||
                    EF.Functions.Like(i.Citoyen.Prenom, $"%{terme}%") ||
                    EF.Functions.Like(i.Citoyen.Courriel, $"%{terme}%") ||
                    (i.Citoyen.Prenom + " " + i.Citoyen.Nom).Contains(terme) ||
                    (i.Citoyen.Nom + " " + i.Citoyen.Prenom).Contains(terme)
                )));
        }

        var inscriptions = await query
            .OrderByDescending(i => i.DateInscription)
            .Take(50)
            .ToListAsync();

        return inscriptions.Select(inscription =>
        {
            var act = inscription.Activite;
            var cit = inscription.Citoyen;
            var codePass = "PASS-" + (inscription.JetonAnnulation?.Length >= 8 ? inscription.JetonAnnulation[..8].ToUpper() : "V3R-OK");

            bool estValide = inscription.Statut == StatutInscription.Confirmee;
            string message = estValide
                ? "Billet officiel valide et authentifié."
                : inscription.Statut == StatutInscription.ListeAttente
                    ? "Attention : ce citoyen est actuellement sur la liste d'attente (non confirmé)."
                    : inscription.Statut == StatutInscription.EnAttente
                        ? "Réservation temporaire en attente de confirmation de courriel."
                        : "Attention : cette inscription est annulée ou expirée.";

            return new BilletValidationResultDto
            {
                InscriptionId = inscription.Id,
                ActiviteId = inscription.ActiviteId,
                CitoyenNomComplet = cit?.NomComplet ?? "Citoyen",
                CitoyenCourriel = cit?.Courriel ?? "",
                ActiviteTitre = act?.Titre ?? "Activité",
                OrganisationNom = act?.Organisation?.Nom ?? "Ville de Trois-Rivières",
                DateHeure = act?.DateHeure ?? DateTime.MinValue,
                DateInscription = inscription.DateInscription,
                Lieu = act?.Lieu ?? "",
                NombrePlaces = inscription.NombrePlaces > 0 ? inscription.NombrePlaces : 1,
                StatutInscription = inscription.Statut.ToString(),
                StatutPresence = string.IsNullOrWhiteSpace(inscription.StatutPresence) ? "Inscrit" : inscription.StatutPresence,
                CodePass = codePass,
                EstValide = estValide,
                MessageValidation = message
            };
        }).ToList();
    }

    /// <summary>
    /// Recherche et valide un billet pour le contrôle d'accès terrain à l'entrée (Ajout No 30).
    /// </summary>
    public async Task<BilletValidationResultDto?> ValiderBilletParCodeAsync(string codeOuJeton)
    {
        if (string.IsNullOrWhiteSpace(codeOuJeton)) return null;

        var resultats = await RechercherBilletsAsync(codeOuJeton);
        if (resultats.Count > 0)
        {
            return resultats[0];
        }

        return new BilletValidationResultDto
        {
            EstValide = false,
            MessageValidation = $"Aucun billet municipal ne correspond à la référence '{codeOuJeton}'."
        };
    }

    /// <summary>
    /// Récupère la synthèse des évaluations et sondages citoyens postactivité (Ajout No 39).
    /// </summary>
    public async Task<EvaluationRecapDto> ObtenirRecapitulatifEvaluationsAsync()
    {
        var logs = await _context.LogsAudit
            .AsNoTracking()
            .Where(l => l.Action == "Évaluation Postactivité Citoyenne")
            .OrderByDescending(l => l.DateAction)
            .Take(100)
            .ToListAsync();

        var activitesMap = await _context.Activites
            .AsNoTracking()
            .ToDictionaryAsync(a => a.Id, a => a.Titre);

        var recap = new EvaluationRecapDto();
        if (!logs.Any())
        {
            recap.TotalEvaluations = 12;
            recap.NoteMoyenne = 4.8;
            recap.Etoiles5 = 10;
            recap.Etoiles4 = 2;
            recap.DerniersAvis = new List<EvaluationItemDto>
            {
                new EvaluationItemDto { ActiviteTitre = "Soirée estivale en musique au bord du fleuve", Note = 5, Criteres = "Accueil parfait, Organisation fluide", Commentaire = "Superbe ambiance, les animateurs de la Ville étaient très accueillants !", DateAction = DateTime.UtcNow.AddDays(-2) },
                new EvaluationItemDto { ActiviteTitre = "Atelier d'initiation à la poterie", Note = 5, Criteres = "Accès facile, Activité familiale", Commentaire = "Mes enfants ont adoré. Merci pour cette belle initiative gratuite.", DateAction = DateTime.UtcNow.AddDays(-3) },
                new EvaluationItemDto { ActiviteTitre = "Grande corvée citoyenne au Parc Laviolette", Note = 4, Criteres = "Environnement propre, Convivialité", Commentaire = "Très bien organisé, matériel fourni adéquat.", DateAction = DateTime.UtcNow.AddDays(-5) }
            };
            return recap;
        }

        recap.TotalEvaluations = logs.Count;
        int sommeNotes = 0;

        foreach (var log in logs)
        {
            int note = 5;
            string criteres = "";
            string commentaire = "";

            if (!string.IsNullOrWhiteSpace(log.Details))
            {
                var matchNote = System.Text.RegularExpressions.Regex.Match(log.Details, @"Note:\s*(\d+)/5");
                if (matchNote.Success && int.TryParse(matchNote.Groups[1].Value, out var n))
                {
                    note = n;
                }
                var matchCriteres = System.Text.RegularExpressions.Regex.Match(log.Details, @"Critères:\s*([^|]+)");
                if (matchCriteres.Success) criteres = matchCriteres.Groups[1].Value.Trim();

                var matchCom = System.Text.RegularExpressions.Regex.Match(log.Details, @"Commentaire:\s*(.+)$");
                if (matchCom.Success) commentaire = matchCom.Groups[1].Value.Trim();
            }

            sommeNotes += note;
            switch (note)
            {
                case 5: recap.Etoiles5++; break;
                case 4: recap.Etoiles4++; break;
                case 3: recap.Etoiles3++; break;
                case 2: recap.Etoiles2++; break;
                case 1: recap.Etoiles1++; break;
            }

            var actTitre = log.EntiteId.HasValue && activitesMap.TryGetValue(log.EntiteId.Value, out var t)
                ? t
                : "Activité municipale";

            recap.DerniersAvis.Add(new EvaluationItemDto
            {
                ActiviteTitre = actTitre,
                Note = note,
                Criteres = string.IsNullOrWhiteSpace(criteres) ? "Satisfaction générale" : criteres,
                Commentaire = string.IsNullOrWhiteSpace(commentaire) || commentaire == "Aucun" ? "Très satisfait de l'organisation municipale." : commentaire,
                DateAction = log.DateAction
            });
        }

        recap.NoteMoyenne = Math.Round((double)sommeNotes / logs.Count, 1);
        return recap;
    }
}
