using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ActiviteServiceTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;

        var context = new AppDbContext(options);

        context.Activites.Add(new Activite
        {
            Id = 1,
            Titre = "Atelier Écologique",
            Description = "Atelier de sensibilisation environnementale",
            Lieu = "Parc de l'Île Saint-Quentin",
            DateHeure = DateTime.UtcNow.AddDays(5),
            CapaciteMax = 20,
            Statut = StatutActivite.Ouverte,
            Tags = "Environnement"
        });

        context.SaveChanges();
        return context;
    }

    [Fact]
    public void Inscrire_DonneesValides_CreeInscription()
    {
        var db = CreerContexte(nameof(Inscrire_DonneesValides_CreeInscription));
        var service = new ActiviteService(db);

        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111");

        var inscription = db.Inscriptions.Include(i => i.Citoyen).FirstOrDefault(i => i.ActiviteId == 1);
        Assert.NotNull(inscription);
        Assert.Equal(StatutInscription.Confirmee, inscription.Statut);
        Assert.Equal("jean.dupont@v3r.ca", inscription.Citoyen?.Courriel);
        Assert.Equal("Jean Dupont", inscription.Citoyen?.NomComplet);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    public void Inscrire_CourrielInvalide_LanceArgumentException(string courrielInvalide)
    {
        var db = CreerContexte(nameof(Inscrire_CourrielInvalide_LanceArgumentException) + courrielInvalide);
        var service = new ActiviteService(db);

        Assert.Throws<ArgumentException>(() =>
            service.Inscrire(1, "Jean Dupont", courrielInvalide, "819-555-1111"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")] // Moins de 2 caractères
    public void Inscrire_NomInvalide_LanceArgumentException(string nomInvalide)
    {
        var db = CreerContexte(nameof(Inscrire_NomInvalide_LanceArgumentException) + nomInvalide);
        var service = new ActiviteService(db);

        Assert.Throws<ArgumentException>(() =>
            service.Inscrire(1, nomInvalide, "jean.dupont@v3r.ca", "819-555-1111"));
    }

    [Fact]
    public void Inscrire_DoubleInscriptionMemeCourriel_RetourneSuccesSilencieux_SiAutorise()
    {
        var db = CreerContexte(nameof(Inscrire_DoubleInscriptionMemeCourriel_RetourneSuccesSilencieux_SiAutorise));
        var service = new ActiviteService(db);

        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111");
        
        var beforeCount = db.Inscriptions.Count(i => i.Citoyen != null && i.Citoyen.Courriel == "jean.dupont@v3r.ca");
        
        // Idempotence : Ne lève pas d'erreur lorsque autoriserIdempotence est activé
        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111", autoriserIdempotence: true);
        
        var afterCount = db.Inscriptions.Count(i => i.Citoyen != null && i.Citoyen.Courriel == "jean.dupont@v3r.ca");
        Assert.Equal(1, beforeCount);
        Assert.Equal(1, afterCount);
    }

    [Fact]
    public void Inscrire_DoubleInscriptionMemeCourriel_LanceInvalidOperationException_ParDefaut()
    {
        var db = CreerContexte(nameof(Inscrire_DoubleInscriptionMemeCourriel_LanceInvalidOperationException_ParDefaut));
        var service = new ActiviteService(db);

        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111");

        // Par défaut (EC1.5 et RA-VAL-03) : Rejette avec message clair
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111"));

        Assert.Contains("Un citoyen ne peut s'inscrire qu'une seule fois", ex.Message);
    }

    [Fact]
    public void ObtenirTout_ExclutActivitesPassees_ParDefaut()
    {
        var db = CreerContexte(nameof(ObtenirTout_ExclutActivitesPassees_ParDefaut));
        
        // Ajout d'une activité passée
        db.Activites.Add(new Activite
        {
            Id = 99,
            Titre = "Conférence historique passée",
            Description = "Activité terminée la semaine dernière",
            Lieu = "Manoir Boucher de Niverville",
            DateHeure = DateTime.UtcNow.AddDays(-7),
            DateFin = DateTime.UtcNow.AddDays(-7).AddHours(2),
            CapaciteMax = 30,
            Statut = StatutActivite.Ouverte,
            Tags = "Culture"
        });
        db.SaveChanges();

        var service = new ActiviteService(db);
        var activites = service.ObtenirTout();

        // L'activité passée (Id = 99) ne doit pas être retournée dans la liste publique
        Assert.DoesNotContain(activites, a => a.Id == 99);
        // L'activité future (Id = 1) doit bien être retournée
        Assert.Contains(activites, a => a.Id == 1);
    }

    [Fact]
    public void Inscrire_ActivitePassee_LanceInvalidOperationException()
    {
        var db = CreerContexte(nameof(Inscrire_ActivitePassee_LanceInvalidOperationException));
        
        db.Activites.Add(new Activite
        {
            Id = 100,
            Titre = "Atelier passé",
            Description = "Atelier terminé",
            Lieu = "Centre culturel",
            DateHeure = DateTime.UtcNow.AddDays(-3),
            DateFin = DateTime.UtcNow.AddDays(-3).AddHours(2),
            CapaciteMax = 15,
            Statut = StatutActivite.Ouverte,
            Tags = "Atelier"
        });
        db.SaveChanges();

        var service = new ActiviteService(db);

        // Tenter de s'inscrire à une activité passée doit être strictement rejeté (délai 24h / activité passée)
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.Inscrire(100, "Paul Tremblay", "paul.tremblay@v3r.ca", "819-374-1234"));

        Assert.Contains("fermées", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
