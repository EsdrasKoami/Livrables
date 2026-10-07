using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.Services;

/// <summary>
/// Service de gestion de la liste d'attente (Waitlist FIFO).
/// Effectue la promotion automatique du premier citoyen en attente lors d'une annulation de place.
/// </summary>
public static class ServiceListeAttente
{
    /// <summary>
    /// Promut automatiquement le premier citoyen en liste d'attente (FIFO) pour une activité si une place se libère.
    /// </summary>
    public static async Task<Inscription?> PromouvoirProchainEnAttenteAsync(
        AppDbContext context,
        int activiteId,
        IEmailService? emailService = null,
        ILogger? logger = null,
        string scheme = "http",
        string host = "localhost:5229")
    {
        var maintenant = DateTime.UtcNow;

        var activite = await context.Activites
            .FirstOrDefaultAsync(a => a.Id == activiteId);

        if (activite == null || activite.Statut == StatutActivite.Annulee || activite.DateHeure <= maintenant)
        {
            return null;
        }

        int placesOccupees = await context.Inscriptions.CountAsync(i =>
            i.ActiviteId == activiteId &&
            (i.Statut == StatutInscription.Confirmee ||
             (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)));

        if (placesOccupees >= activite.CapaciteMax)
        {
            return null;
        }

        var candidat = await context.Inscriptions
            .Include(i => i.Citoyen)
            .Include(i => i.Activite)
            .Where(i => i.ActiviteId == activiteId && i.Statut == StatutInscription.ListeAttente)
            .OrderBy(i => i.DateInscription)
            .FirstOrDefaultAsync();

        if (candidat == null)
        {
            return null;
        }

        candidat.Statut = StatutInscription.Confirmee;
        candidat.DateInscription = maintenant;

        context.LogsAudit.Add(new LogAudit
        {
            Action = "Promotion Liste d'Attente",
            EntiteConcernee = "Inscription",
            EntiteId = candidat.Id,
            Details = $"Promotion automatique depuis la liste d'attente pour l'activité #{activiteId} ({activite.Titre})",
            DateAction = maintenant,
            Auteur = "Système (Automatique)"
        });

        await context.SaveChangesAsync();

        if (emailService != null && candidat.Citoyen != null)
        {
            try
            {
                var lienAnnulation = $"{scheme}://{host}/api/inscriptions/annuler/{candidat.JetonAnnulation}";
                await emailService.EnvoyerNotificationPromotionListeAttenteAsync(
                    candidat.Citoyen.Courriel,
                    candidat.Citoyen.Prenom,
                    candidat.Citoyen.Nom,
                    activite.Titre,
                    lienAnnulation);
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Échec non bloquant de l'envoi du courriel de promotion pour l'inscription #{InscriptionId}.", candidat.Id);
            }
        }

        return candidat;
    }
}
