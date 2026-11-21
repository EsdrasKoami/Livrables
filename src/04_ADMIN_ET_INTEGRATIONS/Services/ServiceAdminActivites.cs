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
                a.MaterielRequis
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
}
