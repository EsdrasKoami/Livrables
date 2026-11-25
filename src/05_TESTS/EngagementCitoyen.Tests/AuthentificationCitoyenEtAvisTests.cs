using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class AuthentificationCitoyenEtAvisTests
{
    private AppDbContext CreerDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task AuthentifierAsync_AvecMotDePasseValide_DoitReussir()
    {
        var db = CreerDbContext("TestAuth_Valide");
        var authService = new ServiceAuthentificationCitoyen(db);

        // Créer un citoyen avec un mot de passe
        var (cree, _, citoyen) = await authService.ConfigurerMotDePasseAsync("citoyen.test@v3r.net", "Secret123!", "Jean", "Tremblay", "819-370-1234");
        Assert.True(cree);
        Assert.NotNull(citoyen.MotDePasseHash);

        // Authentifier
        var (succes, message, citoyenConnecte) = await authService.AuthentifierAsync("citoyen.test@v3r.net", "Secret123!");
        Assert.True(succes);
        Assert.Null(message);
        Assert.NotNull(citoyenConnecte);
        Assert.Equal("Jean", citoyenConnecte.Prenom);
        Assert.Equal("Tremblay", citoyenConnecte.Nom);
    }

    [Fact]
    public async Task AuthentifierAsync_AvecMotDePasseInvalide_DoitRefuser()
    {
        var db = CreerDbContext("TestAuth_Invalide");
        var authService = new ServiceAuthentificationCitoyen(db);

        await authService.ConfigurerMotDePasseAsync("citoyen.test@v3r.net", "Secret123!", "Jean", "Tremblay");

        var (succes, message, citoyenConnecte) = await authService.AuthentifierAsync("citoyen.test@v3r.net", "MauvaisMdp!");
        Assert.False(succes);
        Assert.NotNull(message);
        Assert.Null(citoyenConnecte);
        Assert.Contains("erroné", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AuthentifierAsync_AvecCompteDemo_DoitAccepterMotDePasseParDefaut()
    {
        var db = CreerDbContext("TestAuth_Demo");
        var citoyen = new Citoyen
        {
            Courriel = "esdras.demo@v3r.net",
            Prenom = "Esdras",
            Nom = "Amedjiko",
            Telephone = "819-555-9876",
            MotDePasseHash = null
        };
        db.Citoyens.Add(citoyen);
        await db.SaveChangesAsync();

        var authService = new ServiceAuthentificationCitoyen(db);
        var (succes, _, citoyenConnecte) = await authService.AuthentifierAsync("esdras.demo@v3r.net", ServiceAuthentificationCitoyen.MotDePasseParDefautDemo);

        Assert.True(succes);
        Assert.NotNull(citoyenConnecte);
        Assert.NotNull(citoyenConnecte.MotDePasseHash);
    }

    [Fact]
    public async Task SessionCitoyenService_OuvrirEtFermer_GereEtatCorrectement()
    {
        var session = new SessionCitoyenService();
        Assert.False(session.EstConnecte);

        var citoyen = new Citoyen
        {
            Id = 10,
            Prenom = "Marie",
            Nom = "Bouchard",
            Courriel = "marie.bouchard@v3r.net",
            Telephone = "819-370-5555"
        };

        bool eventDeclenche = false;
        session.OnChange += () => eventDeclenche = true;

        await session.OuvrirSessionAsync(citoyen);
        Assert.True(session.EstConnecte);
        Assert.True(eventDeclenche);
        Assert.Equal("Marie", session.Prenom);
        Assert.Equal("Bouchard", session.Nom);
        Assert.Equal("Marie Bouchard", session.NomComplet);
        Assert.Equal("marie.bouchard@v3r.net", session.Courriel);
        Assert.Equal("819-370-5555", session.Telephone);

        // Modification des coordonnées
        session.MettreAJourCoordonnees("Marie-Claire", "Bouchard", "819-370-9999");
        Assert.Equal("Marie-Claire", session.Prenom);
        Assert.Equal("819-370-9999", session.Telephone);

        // Fermeture
        await session.FermerSessionAsync();
        Assert.False(session.EstConnecte);
        Assert.Equal(string.Empty, session.Courriel);
    }

    [Fact]
    public async Task ObtenirAvisPublicsAsync_DoitEtreStrictementAnonymise_ConformeLoi25()
    {
        var db = CreerDbContext("TestAvis_Anonyme");
        var activite = new Activite
        {
            Id = 1,
            Titre = "Soirée estivale en musique au bord du fleuve",
            Description = "Concert en plein air.",
            Lieu = "Parc Portuaire",
            CapaciteMax = 100
        };
        db.Activites.Add(activite);

        // Ajout d'une évaluation avec des données potentiellement sensibles dans d'autres champs
        db.LogsAudit.Add(new LogAudit
        {
            Action = "Évaluation Postactivité Citoyenne",
            EntiteConcernee = "Activite",
            EntiteId = 1,
            Details = "Note: 5/5 | Critères: Accueil parfait, Organisation fluide | Commentaire: Événement remarquable au coucher du soleil !",
            DateAction = DateTime.UtcNow,
            Auteur = "Citoyen (Anonyme)"
        });
        await db.SaveChangesAsync();

        var activiteService = new ActiviteService(db);
        var avisList = await activiteService.ObtenirAvisPublicsAsync(1);

        Assert.NotEmpty(avisList);
        foreach (var avis in avisList)
        {
            // Vérification stricte de l'anonymisation Loi 25 : aucun nom, aucun courriel, mention anonyme certifiée
            Assert.Equal("Citoyen vérifié (Anonyme - Loi 25)", avis.AuteurAnonyme);
            Assert.DoesNotContain("@", avis.AuteurAnonyme);
            Assert.DoesNotContain("Jean", avis.AuteurAnonyme);
            Assert.DoesNotContain("Tremblay", avis.AuteurAnonyme);
            Assert.True(avis.Note >= 1 && avis.Note <= 5);
            Assert.False(string.IsNullOrWhiteSpace(avis.Commentaire));
        }
    }
}
