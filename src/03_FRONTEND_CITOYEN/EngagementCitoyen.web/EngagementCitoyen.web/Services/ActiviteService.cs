using EngagementCitoyen.Web.Models;

namespace EngagementCitoyen.Web.Services;

public class ActiviteService
{
    private readonly List<Activity> _activites = new()
    {
        new Activity
        {
            Id = 1,
            Titre = "Soirée estivale en musique",
            Description = "Spectacle musical au bord de l'eau avec des artistes trifluviens.",
            Date = new DateTime(2026, 6, 14, 19, 0, 0),
            DateFin = new DateTime(2026, 6, 14, 22, 30, 0),
            Adresse = "123 Rue Principale",
            CapaciteMax = 100,
            InscriptionsCount = 24,
            ImageUrl = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=700&q=80",
            Tags = new() { "Culture", "Festivals et événements" }
        },
        new Activity
        {
            Id = 2,
            Titre = "Corvée citoyenne au parc",
            Description = "Nettoyage écologique des berges et sensibilisation environnementale.",
            Date = new DateTime(2026, 6, 20, 9, 30, 0),
            DateFin = new DateTime(2026, 6, 20, 14, 0, 0),
            Adresse = "Île Saint-Quentin, Trois-Rivières",
            CapaciteMax = 20,
            InscriptionsCount = 20, // Activité complète pour test
            ImageUrl = "https://images.unsplash.com/photo-1542601906990-b4d3fb778b09?auto=format&fit=crop&w=700&q=80",
            Tags = new() { "Environnement", "Vie communautaire" }
        },
        new Activity
        {
            Id = 3,
            Titre = "Club de lecture et heure du conte",
            Description = "Découvertes littéraires pour petits et grands.",
            Date = new DateTime(2026, 6, 25, 10, 0, 0),
            DateFin = new DateTime(2026, 6, 25, 12, 0, 0),
            Adresse = "520 Rue Cécile",
            CapaciteMax = 30,
            InscriptionsCount = 12,
            ImageUrl = "https://images.unsplash.com/photo-1521587760476-6c12a4b040da?auto=format&fit=crop&w=700&q=80",
            Tags = new() { "Bibliothèques", "Famille" }
        },
        new Activity
        {
            Id = 4,
            Titre = "Midi-conférence gens d'affaires",
            Description = "Réseautage et développement commercial régional.",
            Date = new DateTime(2026, 7, 2, 11, 30, 0),
            DateFin = new DateTime(2026, 7, 2, 14, 0, 0),
            Adresse = "1620 Rue Notre-Dame Centre",
            CapaciteMax = 60,
            InscriptionsCount = 40,
            ImageUrl = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?auto=format&fit=crop&w=700&q=80",
            Tags = new() { "Développement économique" }
        }
    };

    private readonly List<Activity> _affichesPromos = new()
    {
        new Activity
        {
            Id = 91,
            Titre = "Grand Festival Sonore",
            Description = "Trois jours de concerts électrisants en plein air sur les rives du fleuve Saint-Laurent.",
            Date = new DateTime(2026, 7, 17, 18, 0, 0),
            DateFin = new DateTime(2026, 7, 17, 23, 0, 0),
            Adresse = "Parc Portuaire, Rue du Fleuve",
            CapaciteMax = 500,
            InscriptionsCount = 412,
            ImageUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=900&q=80",
            Tags = new() { "Festivals et événements", "Culture" }
        }
    };

    public List<Activity> ObtenirTout() => _activites;

    public Activity ObtenirAfficheAlea()
    {
        int position = Random.Shared.Next(_affichesPromos.Count);
        return _affichesPromos[position];
    }

    public void Inscrire(int activiteId)
    {
        Activity? cible = _activites.Find(a => a.Id == activiteId) ?? _affichesPromos.Find(a => a.Id == activiteId);

        if (cible == null)
            throw new InvalidOperationException("Activité introuvable.");

        if (cible.EstComplete)
            throw new InvalidOperationException("Cette activité est complète.");

        cible.InscriptionsCount++;
    }
}