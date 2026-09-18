using EngagementCitoyen.Web.Models;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Service d'accès aux activités municipales branché sur SQLite et l'API
/// </summary>
public class ActiviteService
{
    private readonly AppDbContext _context;

    public ActiviteService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Récupère la liste réelle des activités depuis la base de données
    /// </summary>
    public List<Activity> ObtenirTout()
    {
        var maintenant = DateTime.UtcNow;

        var entites = _context.Activites
            .AsNoTracking()
            .Include(a => a.Inscriptions)
            .OrderBy(a => a.DateHeure)
            .ToList();

        return entites.Select(a =>
        {
            int count = a.Inscriptions.Count(i =>
                i.Statut == StatutInscription.Confirmee ||
                (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant));

            return new Activity
            {
                Id = a.Id,
                Titre = a.Titre,
                Description = a.Description,
                Date = a.DateHeure,
                DateFin = a.DateFin,
                Adresse = a.Lieu,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = count,
                ImageUrl = a.ImageRef ?? string.Empty,
                Tags = a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList()
            };
        }).ToList();
    }

    /// <summary>
    /// Sélectionne une activité aléatoire pour l'affiche promotionnelle
    /// </summary>
    public Activity ObtenirAfficheAlea()
    {
        var liste = ObtenirTout();
        if (!liste.Any()) return new Activity();
        return liste[Random.Shared.Next(liste.Count)];
    }

    /// <summary>
    /// Enregistre une inscription citoyenne réelle dans la base de données SQLite
    /// </summary>
    public void Inscrire(int activiteId, string? nomComplet = null, string? courriel = null, string? telephone = null)
    {
        var maintenant = DateTime.UtcNow;
        var activite = _context.Activites.Find(activiteId);
        if (activite == null)
            throw new InvalidOperationException($"Activité #{activiteId} introuvable.");

        // Fermeture automatique 24h avant le début
        if (activite.DateHeure <= maintenant.AddHours(24))
            throw new InvalidOperationException("Les inscriptions sont fermées : elles se ferment automatiquement 24 heures avant le début de l'activité.");

        // Vérification de la disponibilité en temps réel
        int placesOccupees = _context.Inscriptions.Count(i =>
            i.ActiviteId == activiteId &&
            (i.Statut == StatutInscription.Confirmee ||
             (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)));

        if (placesOccupees >= activite.CapaciteMax)
            throw new InvalidOperationException("Désolé, l'activité vient d'afficher complet.");

        // Recherche ou création du citoyen
        var courrielNorm = (courriel ?? "citoyen@v3r.local").Trim().ToLower();
        var citoyen = _context.Citoyens.FirstOrDefault(c => c.Courriel == courrielNorm);

        // Unicité de l'inscription
        if (citoyen != null && _context.Inscriptions.Any(i => i.ActiviteId == activiteId && i.CitoyenId == citoyen.Id && i.Statut == StatutInscription.Confirmee))
        {
            throw new InvalidOperationException("Un citoyen ne peut s'inscrire qu'une seule fois à une même activité avec la même adresse courriel.");
        }

        if (citoyen == null)
        {
            var source = !string.IsNullOrWhiteSpace(nomComplet) ? nomComplet.Trim() : "Citoyen Trifluvien";
            var parts = source.Split(' ', 2);
            string prenom = parts[0].Trim();
            string nom = parts.Length > 1 ? parts[1].Trim() : prenom;

            citoyen = new Citoyen
            {
                Prenom = prenom,
                Nom = nom,
                Courriel = courrielNorm,
                Telephone = telephone?.Trim() ?? string.Empty,
                DateCreation = maintenant
            };
            _context.Citoyens.Add(citoyen);
            _context.SaveChanges();
        }

        // Création de l'inscription confirmée
        var inscription = new EngagementCitoyen.Backend.Entities.Inscription
        {
            ActiviteId = activiteId,
            CitoyenId = citoyen.Id,
            DateInscription = maintenant,
            DateExpiration = maintenant,
            Statut = StatutInscription.Confirmee,
            ReservationToken = Guid.NewGuid().ToString("N")
        };

        _context.Inscriptions.Add(inscription);
        _context.SaveChanges();
    }
}