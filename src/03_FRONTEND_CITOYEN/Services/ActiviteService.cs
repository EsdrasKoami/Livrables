using EngagementCitoyen.Backend.Services;
using System.Collections.Concurrent;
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
    private readonly IEmailService? _emailService;
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> _locks = new();

    public ActiviteService(AppDbContext context, IEmailService? emailService = null)
    {
        _context = context;
        _emailService = emailService;
    }

    /// <summary>
    /// Récupère la liste réelle des activités depuis la base de données avec calcul de distance
    /// </summary>
    public List<ActiviteAffichage> ObtenirTout(double userLat = 46.3432, double userLon = -72.5429)
    {
        var maintenant = DateTime.UtcNow;

        var entites = _context.Activites
            .AsNoTracking()
            .Include(a => a.Inscriptions)
            .Where(a => (a.DateFin != default ? a.DateFin : a.DateHeure) >= maintenant)
            .ToList();

        return entites.Select(a =>
        {
            int count = a.Inscriptions.Count(i =>
                i.Statut == StatutInscription.Confirmee ||
                (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant));

            double dist = CalculerDistanceKm(userLat, userLon, a.Latitude, a.Longitude);

            return new ActiviteAffichage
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
                Tags = a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList(),
                Latitude = a.Latitude,
                Longitude = a.Longitude,
                DistanceKm = dist,
                MaterielRequis = a.MaterielRequis
            };
        })
        .OrderBy(a => a.Date) // Tri chronologique par défaut (1er oct avant 26 oct)
        .ToList();
    }

    /// <summary>
    /// Calcule la distance orthodromique en kilomètres (Formule de Haversine)
    /// </summary>
    public static double CalculerDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0; // Rayon moyen de la Terre en km
        var dLat = (lat2 - lat1) * Math.PI / 180.0;
        var dLon = (lon2 - lon1) * Math.PI / 180.0;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(R * c, 1);
    }

    /// <summary>
    /// Sélectionne une activité aléatoire pour l'affiche promotionnelle parmi les activités courantes de l'année (ouvertes et non lointaines)
    /// </summary>
    public ActiviteAffichage ObtenirAfficheAlea()
    {
        var liste = ObtenirTout()
            .Where(a => !a.InscriptionsNonOuvertes && !a.EstComplete)
            .ToList();

        if (!liste.Any())
        {
            liste = ObtenirTout().Where(a => !a.InscriptionsNonOuvertes).ToList();
        }

        if (!liste.Any()) return new ActiviteAffichage();
        return liste[Random.Shared.Next(liste.Count)];
    }

    /// <summary>
    /// Enregistre une inscription citoyenne réelle dans la base de données SQLite
    /// </summary>
    public void Inscrire(int activiteId, string? nomComplet = null, string? courriel = null, string? telephone = null, bool autoriserIdempotence = false)
    {
        var maintenant = DateTime.UtcNow;
        var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        var lockObj = _locks.GetOrAdd(activiteId, _ => new SemaphoreSlim(1, 1));
        if (!isInMemory)
        {
            lockObj.Wait();
        }

        try
        {
            using var transaction = isInMemory ? null : _context.Database.BeginTransaction();
            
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

        // Assainissement et validation des entrées citoyen
        if (string.IsNullOrWhiteSpace(courriel) || !System.Text.RegularExpressions.Regex.IsMatch(courriel.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("L'adresse courriel fournie est invalide.", nameof(courriel));

        var nomSaisi = nomComplet?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nomSaisi) || nomSaisi.Length < 2 || nomSaisi.Length > 100)
            throw new ArgumentException("Le nom fourni est obligatoire et doit comporter entre 2 et 100 caractères.", nameof(nomComplet));

        var courrielNorm = courriel.Trim().ToLower();
        var citoyen = _context.Citoyens.FirstOrDefault(c => c.Courriel == courrielNorm);

        // Vérification d'unicité d'inscription (RA-VAL-03 et EC1.5)
        if (citoyen != null && _context.Inscriptions.Any(i => i.ActiviteId == activiteId && i.CitoyenId == citoyen.Id && i.Statut == StatutInscription.Confirmee))
        {
            if (autoriserIdempotence)
            {
                return; // Succès silencieux pour appels idempotents
            }
            throw new InvalidOperationException("Un citoyen ne peut s'inscrire qu'une seule fois à une même activité avec la même adresse courriel.");
        }

        if (citoyen == null)
        {
            var parts = nomSaisi.Split(' ', 2);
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
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = Guid.NewGuid().ToString("N")
        };

            _context.Inscriptions.Add(inscription);
            _context.SaveChanges();
            
            transaction?.Commit();

            // Notification résiliente par courriel (IEmailService - EC-4)
            if (_emailService != null)
            {
                try
                {
                    var lienAnnulation = $"/api/inscriptions/annuler/{inscription.JetonAnnulation}";
                    _ = Task.Run(() => _emailService.EnvoyerConfirmationInscriptionAsync(
                        citoyen.Courriel,
                        citoyen.Prenom,
                        citoyen.Nom,
                        activite.Titre,
                        lienAnnulation));
                }
                catch
                {
                    // Résilience : l'échec d'envoi n'affecte jamais l'inscription validée
                }
            }
        }
        finally
        {
            if (!isInMemory)
            {
                lockObj.Release();
            }
        }
    }
}