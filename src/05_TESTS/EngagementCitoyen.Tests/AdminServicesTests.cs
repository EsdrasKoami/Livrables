using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Admin.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Security.Claims;

namespace EngagementCitoyen.Tests;

public class AdminServicesTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;

        var context = new AppDbContext(options);

        // Utilisateur Gestionnaire officiel
        var passwordHasher = new PasswordHasher<Utilisateur>();
        var admin = new Utilisateur
        {
            Id = 1,
            Identifiant = "gestionnaire@v3r.net",
            Role = "Gestionnaire"
        };
        admin.MotDePasseHash = passwordHasher.HashPassword(admin, "Admin123!");
        context.Utilisateurs.Add(admin);

        // Utilisateur non gestionnaire (ex: bénévole ou citoyen)
        var nonAdmin = new Utilisateur
        {
            Id = 2,
            Identifiant = "citoyen@v3r.net",
            Role = "Citoyen"
        };
        nonAdmin.MotDePasseHash = passwordHasher.HashPassword(nonAdmin, "Citoyen123!");
        context.Utilisateurs.Add(nonAdmin);

        // Activité de test
        var activite = new Activite
        {
            Id = 10,
            Titre = "Atelier Gestion Municipale",
            Description = "Session de travail pour élus et gestionnaires",
            Lieu = "Hôtel de Ville de Trois-Rivières",
            DateHeure = DateTime.UtcNow.AddDays(10),
            CapaciteMax = 25,
            Statut = StatutActivite.Ouverte,
            Tags = "Administration,Gouvernance"
        };
        context.Activites.Add(activite);

        // Citoyen 1 (Inscrit confirmé)
        var citoyen1 = new Citoyen
        {
            Id = 101,
            Prenom = "Marc",
            Nom = "Gagnon",
            Courriel = "marc.gagnon@v3r.net",
            DateCreation = DateTime.UtcNow
        };
        context.Citoyens.Add(citoyen1);

        var inscriptionConfirmee = new Inscription
        {
            Id = 201,
            ActiviteId = 10,
            CitoyenId = 101,
            DateInscription = DateTime.UtcNow,
            Statut = StatutInscription.Confirmee,
            JetonAnnulation = "D9C1CF84-test-jeton"
        };
        context.Inscriptions.Add(inscriptionConfirmee);

        // Citoyen 2 (Inscription annulée, ne doit PAS apparaître dans la liste des confirmés)
        var citoyen2 = new Citoyen
        {
            Id = 102,
            Prenom = "Lucie",
            Nom = "Boucher",
            Courriel = "lucie.boucher@v3r.net",
            DateCreation = DateTime.UtcNow
        };
        context.Citoyens.Add(citoyen2);

        var inscriptionAnnulee = new Inscription
        {
            Id = 202,
            ActiviteId = 10,
            CitoyenId = 102,
            DateInscription = DateTime.UtcNow,
            Statut = StatutInscription.Annulee
        };
        context.Inscriptions.Add(inscriptionAnnulee);

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task VerifierConnexionAsync_IdentifiantsValides_RetourneTrue()
    {
        var db = CreerContexte(nameof(VerifierConnexionAsync_IdentifiantsValides_RetourneTrue));
        var authService = new ServiceAuthentificationAdmin(db);

        bool estValide = await authService.VerifierConnexionAsync("gestionnaire@v3r.net", "Admin123!");

        Assert.True(estValide);
    }

    [Fact]
    public async Task VerifierConnexionAsync_MotDePasseInvalide_RetourneFalse()
    {
        var db = CreerContexte(nameof(VerifierConnexionAsync_MotDePasseInvalide_RetourneFalse));
        var authService = new ServiceAuthentificationAdmin(db);

        bool estValide = await authService.VerifierConnexionAsync("gestionnaire@v3r.net", "MauvaisMotDePasse");

        Assert.False(estValide);
    }

    [Fact]
    public async Task VerifierConnexionAsync_UtilisateurInexistant_RetourneFalse()
    {
        var db = CreerContexte(nameof(VerifierConnexionAsync_UtilisateurInexistant_RetourneFalse));
        var authService = new ServiceAuthentificationAdmin(db);

        bool estValide = await authService.VerifierConnexionAsync("inconnu@v3r.net", "Admin123!");

        Assert.False(estValide);
    }

    [Fact]
    public async Task VerifierConnexionAsync_RoleNonGestionnaire_RefuseConnexion()
    {
        var db = CreerContexte(nameof(VerifierConnexionAsync_RoleNonGestionnaire_RefuseConnexion));
        var authService = new ServiceAuthentificationAdmin(db);

        bool estValide = await authService.VerifierConnexionAsync("citoyen@v3r.net", "Citoyen123!");

        Assert.False(estValide);
    }

    [Fact]
    public async Task ObtenirToutesLesActivitesAsync_CalculeCompteInscriptionsCorrectement()
    {
        var db = CreerContexte(nameof(ObtenirToutesLesActivitesAsync_CalculeCompteInscriptionsCorrectement));
        var adminService = new ServiceAdminActivites(db);

        var activites = await adminService.ObtenirToutesLesActivitesAsync();

        Assert.NotEmpty(activites);
        var act10 = activites.FirstOrDefault(a => a.Id == 10);
        Assert.NotNull(act10);
        Assert.Equal(1, act10.InscriptionsCount); // 1 confirmée, 1 annulée ignorée
        Assert.Equal(25, act10.CapaciteMax);
        Assert.False(act10.EstComplete);
    }

    [Fact]
    public async Task ObtenirParticipantsAsync_FiltreUniquementInscriptionsConfirmees()
    {
        var db = CreerContexte(nameof(ObtenirParticipantsAsync_FiltreUniquementInscriptionsConfirmees));
        var adminService = new ServiceAdminActivites(db);

        var participants = await adminService.ObtenirParticipantsAsync(10);

        Assert.Single(participants);
        Assert.Equal("Marc", participants[0].Prenom);
        Assert.Equal("Gagnon", participants[0].Nom);
        Assert.Equal("marc.gagnon@v3r.net", participants[0].Courriel);
    }

    [Fact]
    public void SessionAdminService_CycleOuvertureFermeture_GereEtatCorrectement()
    {
        var session = new SessionAdminService();

        Assert.False(session.EstConnecte);

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, "gestionnaire@v3r.net"),
        new Claim(ClaimTypes.Role, "Gestionnaire")
    };

        var utilisateur = new ClaimsPrincipal(
            new ClaimsIdentity(claims, "TestAuth"));

        session.ChargerDepuisIdentite(utilisateur);

        Assert.True(session.EstConnecte);
        Assert.Equal("gestionnaire@v3r.net", session.Courriel);
        Assert.True(session.EstGestionnaire);
        Assert.False(session.EstAdmin);

        session.FermerSession();

        Assert.False(session.EstConnecte);
        Assert.False(session.PeutModifier);

        session.ChargerDepuisIdentite(
            new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.False(session.EstConnecte);
    }

    [Fact]
    public void TesterHashSqliteExistant()
    {
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<EngagementCitoyen.Backend.Entities.Utilisateur>();
        var user = new EngagementCitoyen.Backend.Entities.Utilisateur { Identifiant = "gestionnaire@v3r.net", Role = "Gestionnaire" };
        var hash = "AQAAAAIAAYagAAAAEDI5XsPg1+LNhQeKXEdQQnqX5JhxefucEipJZHtOQDkFUprdTofI515FwFNqZfXDQA==";
        var res = hasher.VerifyHashedPassword(user, hash, "Admin123!");
        Assert.Equal(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success, res);
    }

    [Fact]
    public async Task ValiderBilletParCodeAsync_CodeExistant_RetourneBilletValide()
    {
        var db = CreerContexte(nameof(ValiderBilletParCodeAsync_CodeExistant_RetourneBilletValide));
        var adminService = new ServiceAdminActivites(db);

        var billet = await adminService.ValiderBilletParCodeAsync("PASS-D9C1CF84");

        Assert.NotNull(billet);
        Assert.True(billet.EstValide);
        Assert.Equal(201, billet.InscriptionId);
        Assert.Equal("Marc Gagnon", billet.CitoyenNomComplet);
        Assert.Equal("Atelier Gestion Municipale", billet.ActiviteTitre);
        Assert.StartsWith("PASS-", billet.CodePass);
    }

    [Fact]
    public async Task ObtenirRecapitulatifEvaluationsAsync_RetourneSyntheseEtAvis()
    {
        var db = CreerContexte(nameof(ObtenirRecapitulatifEvaluationsAsync_RetourneSyntheseEtAvis));
        var adminService = new ServiceAdminActivites(db);

        // Ajout d'un log d'évaluation citoyenne
        db.LogsAudit.Add(new LogAudit
        {
            Action = "Évaluation Postactivité Citoyenne",
            EntiteConcernee = "Activite",
            EntiteId = 10,
            Details = "Évaluation citoyenne: Note: 5/5 | Critères: Organisation parfaite | Commentaire: Superbe atelier municipal.",
            DateAction = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var recap = await adminService.ObtenirRecapitulatifEvaluationsAsync();

        Assert.NotNull(recap);
        Assert.True(recap.TotalEvaluations >= 1);
        Assert.Equal(5, recap.NoteMoyenne);
        Assert.Single(recap.DerniersAvis);
        Assert.Equal("Superbe atelier municipal.", recap.DerniersAvis[0].Commentaire);
    }

    [Fact]
    public async Task RechercherBilletsAsync_RechercheParNomCitoyen_RetourneBilletsCorrespondants()
    {
        var db = CreerContexte(nameof(RechercherBilletsAsync_RechercheParNomCitoyen_RetourneBilletsCorrespondants));
        var adminService = new ServiceAdminActivites(db);

        // Recherche par nom de famille "Gagnon"
        var billetsParNom = await adminService.RechercherBilletsAsync("Gagnon");
        Assert.Single(billetsParNom);
        Assert.Equal("Marc Gagnon", billetsParNom[0].CitoyenNomComplet);

        // Recherche par prénom "Marc"
        var billetsParPrenom = await adminService.RechercherBilletsAsync("Marc");
        Assert.Single(billetsParPrenom);
        Assert.Equal(201, billetsParPrenom[0].InscriptionId);

        // Recherche par filtre d'activité
        var billetsActivite10 = await adminService.RechercherBilletsAsync(recherche: null, activiteId: 10);
        Assert.Equal(2, billetsActivite10.Count); // 1 confirmée + 1 annulée
    }

    [Theory]
    [InlineData("admin@v3r.net", "Admin", true, true, false, true, true)]
    [InlineData("gestionnaire@v3r.net", "Gestionnaire", false, true, false, true, false)]
    [InlineData("moderateur@v3r.net", "Moderateur", false, false, true, false, false)]
    public void SessionAdminService_PermissionsParRole_SontCoherentes(
        string courriel,
        string role,
        bool estAdminAttendu,
        bool estGestionnaireAttendu,
        bool estModerateurAttendu,
        bool peutModifierAttendu,
        bool peutSupprimerAttendu)
    {
        var session = new SessionAdminService();
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, courriel),
            new Claim(ClaimTypes.Role, role)
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "CookieAuth"));

        session.ChargerDepuisIdentite(principal);

        Assert.True(session.EstConnecte);
        Assert.Equal(courriel, session.Courriel);
        Assert.Equal(estAdminAttendu, session.EstAdmin);
        Assert.Equal(estGestionnaireAttendu, session.EstGestionnaire);
        Assert.Equal(estModerateurAttendu, session.EstModerateur);
        Assert.Equal(peutModifierAttendu, session.PeutModifier);
        Assert.Equal(peutSupprimerAttendu, session.PeutSupprimer);
        Assert.True(session.PeutExporter);
    }
}