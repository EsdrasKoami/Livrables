using EngagementCitoyen.Backend.Data;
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
        return await _context.Activites
            .AsNoTracking()
            .OrderBy(a => a.DateHeure)
            .Select(a => new ActiviteAffichage
            {
                Id = a.Id,
                Titre = a.Titre,
                Date = a.DateHeure,
                DateFin = a.DateFin,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee)
            })
            .ToListAsync();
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
                Prenom = i.Citoyen!.Prenom,
                Nom = i.Citoyen!.Nom,
                Courriel = i.Citoyen!.Courriel,
                DateInscription = i.DateInscription
            })
            .ToListAsync();
    }
}