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
    public void Inscrire_DoubleInscriptionMemeCourriel_RetourneSuccesSilencieux()
    {
        var db = CreerContexte(nameof(Inscrire_DoubleInscriptionMemeCourriel_RetourneSuccesSilencieux));
        var service = new ActiviteService(db);

        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111");
        
        var beforeCount = db.Inscriptions.Count(i => i.Citoyen.Courriel == "jean.dupont@v3r.ca");
        
        // Idempotence : Ne lève pas d'erreur, mais ne duplique pas
        service.Inscrire(1, "Jean Dupont", "jean.dupont@v3r.ca", "819-555-1111");
        
        var afterCount = db.Inscriptions.Count(i => i.Citoyen.Courriel == "jean.dupont@v3r.ca");
        Assert.Equal(1, beforeCount);
        Assert.Equal(1, afterCount);
    }
}
