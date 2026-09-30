using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ProximiteEtRayonTests
{
    private static AppDbContext CreerContexteAvecActivitesGeolocalisees(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;

        var context = new AppDbContext(options);

        // 1. Hôtel de ville / Centre (0.0 km)
        context.Activites.Add(new Activite
        {
            Id = 1,
            Titre = "Atelier Hôtel de Ville",
            Description = "Au cœur de Trois-Rivières",
            Lieu = "Hôtel de Ville",
            Latitude = 46.3432,
            Longitude = -72.5429,
            DateHeure = DateTime.UtcNow.AddDays(2),
            CapaciteMax = 50,
            Tags = "Culture,Participation publique"
        });

        // 2. Amphithéâtre Cogeco (~0.9 km)
        context.Activites.Add(new Activite
        {
            Id = 2,
            Titre = "Spectacle Amphithéâtre Cogeco",
            Description = "Bord du fleuve",
            Lieu = "Avenue des Draveurs",
            Latitude = 46.3475,
            Longitude = -72.5332,
            DateHeure = DateTime.UtcNow.AddDays(3),
            CapaciteMax = 100,
            Tags = "Culture,Festivals et événements"
        });

        // 3. Parc Laviolette (~4.5 km)
        context.Activites.Add(new Activite
        {
            Id = 3,
            Titre = "Corvée Parc Laviolette",
            Description = "Trois-Rivières Ouest",
            Lieu = "Parc Laviolette",
            Latitude = 46.3155,
            Longitude = -72.5855,
            DateHeure = DateTime.UtcNow.AddDays(4),
            CapaciteMax = 30,
            Tags = "Environnement,Culture"
        });

        // 4. Pointe-du-Lac (~13.5 km)
        context.Activites.Add(new Activite
        {
            Id = 4,
            Titre = "Randonnée Moulin Seigneurial",
            Description = "Pointe-du-Lac",
            Lieu = "Pointe-du-Lac",
            Latitude = 46.2890,
            Longitude = -72.6840,
            DateHeure = DateTime.UtcNow.AddDays(5),
            CapaciteMax = 40,
            Tags = "Culture,Plein air"
        });

        // 5. Cité de l'Énergie Shawinigan (~28.5 km)
        context.Activites.Add(new Activite
        {
            Id = 5,
            Titre = "Aventure Shawinigan",
            Description = "Cité de l'Énergie",
            Lieu = "Shawinigan",
            Latitude = 46.5380,
            Longitude = -72.7530,
            DateHeure = DateTime.UtcNow.AddDays(6),
            CapaciteMax = 60,
            Tags = "Sport,Culture"
        });

        // 6. Parc National de la Mauricie (~48.0 km)
        context.Activites.Add(new Activite
        {
            Id = 6,
            Titre = "Safari Parc de la Mauricie",
            Description = "Saint-Jean-des-Piles",
            Lieu = "Parc Mauricie",
            Latitude = 46.7450,
            Longitude = -72.7750,
            DateHeure = DateTime.UtcNow.AddDays(7),
            CapaciteMax = 25,
            Tags = "Environnement,Plein air"
        });

        // 7. Activité Hors-Zone (> 70 km, ex: Québec)
        context.Activites.Add(new Activite
        {
            Id = 7,
            Titre = "Événement Hors Zone Mauricie",
            Description = "Hors du rayon maximal de 50 km",
            Lieu = "Québec",
            Latitude = 46.8139,
            Longitude = -71.2080,
            DateHeure = DateTime.UtcNow.AddDays(8),
            CapaciteMax = 200,
            Tags = "Culture"
        });

        context.SaveChanges();
        return context;
    }

    [Fact]
    public void CalculHaversine_DistancePrevue_EstCorrecte()
    {
        // Distance entre Hôtel de Ville et Amphithéâtre Cogeco (~0.9 km)
        double dist = ActiviteService.CalculerDistanceKm(46.3432, -72.5429, 46.3475, -72.5332);
        Assert.InRange(dist, 0.7, 1.2);

        // Distance même point = 0 km
        double distZero = ActiviteService.CalculerDistanceKm(46.3432, -72.5429, 46.3432, -72.5429);
        Assert.Equal(0.0, distZero);
    }

    [Fact]
    public void ObtenirTout_TrieParDefaut_OrdreChronologiqueDate()
    {
        var db = CreerContexteAvecActivitesGeolocalisees(nameof(ObtenirTout_TrieParDefaut_OrdreChronologiqueDate));
        var service = new ActiviteService(db);

        // Position de départ : Hôtel de Ville (46.3432, -72.5429)
        var activites = service.ObtenirTout(46.3432, -72.5429);

        Assert.NotEmpty(activites);
        Assert.Equal(7, activites.Count);

        // Vérification de l'ordre chronologique strict (1er octobre avant 26 octobre)
        for (int i = 0; i < activites.Count - 1; i++)
        {
            Assert.True(activites[i].Date <= activites[i + 1].Date,
                $"L'activité #{activites[i].Id} ({activites[i].Date:yyyy-MM-dd}) doit être antérieure ou égale à #{activites[i+1].Id} ({activites[i+1].Date:yyyy-MM-dd})");
        }
    }

    [Fact]
    public void TriProximite_TrieDuPlusProcheAuMoinsProche()
    {
        var db = CreerContexteAvecActivitesGeolocalisees(nameof(TriProximite_TrieDuPlusProcheAuMoinsProche));
        var service = new ActiviteService(db);

        // Position de départ : Hôtel de Ville (46.3432, -72.5429)
        var activites = service.ObtenirTout(46.3432, -72.5429)
                               .OrderBy(a => a.DistanceKm)
                               .ToList();

        Assert.NotEmpty(activites);
        Assert.Equal(7, activites.Count);

        // Vérification de l'ordre strictement croissant de la distance
        for (int i = 0; i < activites.Count - 1; i++)
        {
            Assert.True(activites[i].DistanceKm <= activites[i + 1].DistanceKm,
                $"L'activité #{activites[i].Id} ({activites[i].DistanceKm} km) doit être plus proche ou égale à #{activites[i+1].Id} ({activites[i+1].DistanceKm} km)");
        }

        // Le premier doit être l'Hôtel de Ville (0 km), puis Cogeco (~0.9 km)
        Assert.Equal(1, activites[0].Id);
        Assert.Equal(2, activites[1].Id);
    }

    [Fact]
    public void FiltrageParRayon_Max50Km_ExclutActivitesAuDelaDe50Km()
    {
        var db = CreerContexteAvecActivitesGeolocalisees(nameof(FiltrageParRayon_Max50Km_ExclutActivitesAuDelaDe50Km));
        var service = new ActiviteService(db);

        var activites = service.ObtenirTout(46.3432, -72.5429);

        // Filtre de rayon max de 50 km
        var dansRayon50Km = activites.Where(a => a.DistanceKm <= 50.0).ToList();

        // 6 activités sur 7 sont dans un rayon <= 50 km, l'activité #7 (> 70 km) est exclue
        Assert.Equal(6, dansRayon50Km.Count);
        Assert.DoesNotContain(dansRayon50Km, a => a.Id == 7);
        Assert.Contains(dansRayon50Km, a => a.Id == 6); // 48 km
    }

    [Theory]
    [InlineData(5, 3)]   // Rayon 5 km : Hôtel de Ville, Cogeco, Parc Laviolette (3 activités)
    [InlineData(15, 4)]  // Rayon 15 km : + Moulin Pointe-du-Lac (4 activités)
    [InlineData(30, 5)]  // Rayon 30 km : + Cité de l'Énergie Shawinigan (5 activités)
    [InlineData(50, 6)]  // Rayon 50 km (Max) : + Parc National Mauricie (6 activités)
    public void FiltrageParRayon_DifferentsRayons_RetourneNombreExact(int rayonKm, int attenduCount)
    {
        var db = CreerContexteAvecActivitesGeolocalisees(nameof(FiltrageParRayon_DifferentsRayons_RetourneNombreExact) + rayonKm);
        var service = new ActiviteService(db);

        var activites = service.ObtenirTout(46.3432, -72.5429);
        var filtrees = activites.Where(a => a.DistanceKm <= rayonKm).ToList();

        Assert.Equal(attenduCount, filtrees.Count);
    }

    [Fact]
    public void FiltrageParCategorie_Et_TriProximite_CombineLesDeuxFiltres()
    {
        var db = CreerContexteAvecActivitesGeolocalisees(nameof(FiltrageParCategorie_Et_TriProximite_CombineLesDeuxFiltres));
        var service = new ActiviteService(db);

        var activites = service.ObtenirTout(46.3432, -72.5429);

        // Filtre sur la catégorie "Culture" dans un rayon de 50 km
        var cultureDans50Km = activites
            .Where(a => a.Tags.Contains("Culture") && a.DistanceKm <= 50.0)
            .OrderBy(a => a.DistanceKm)
            .ToList();

        Assert.NotEmpty(cultureDans50Km);
        Assert.All(cultureDans50Km, a => Assert.Contains("Culture", a.Tags));

        // L'ordre doit être du plus proche au plus éloigné
        for (int i = 0; i < cultureDans50Km.Count - 1; i++)
        {
            Assert.True(cultureDans50Km[i].DistanceKm <= cultureDans50Km[i + 1].DistanceKm);
        }
    }
}
