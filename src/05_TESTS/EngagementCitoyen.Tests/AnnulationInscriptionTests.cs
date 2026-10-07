using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class AnnulationInscriptionTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);

        // Activité future avec capacité de 5
        var activiteFuture = new Activite
        {
            Id = 1,
            Titre = "Corvée citoyenne au Parc Pie-XII",
            Description = "Nettoyage communautaire",
            Lieu = "Parc Pie-XII, Trois-Rivières",
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(3),
            CapaciteMax = 5,
            Statut = StatutActivite.Ouverte
        };

        // Activité passée
        var activitePassee = new Activite
        {
            Id = 2,
            Titre = "Conférence historique passée",
            Description = "Événement terminé",
            Lieu = "Manoir Boucher de Niverville",
            DateHeure = DateTime.UtcNow.AddDays(-2),
            DateFin = DateTime.UtcNow.AddDays(-2).AddHours(2),
            CapaciteMax = 30,
            Statut = StatutActivite.Passee
        };

        var citoyen = new Citoyen
        {
            Id = 10,
            Nom = "Bélanger",
            Prenom = "Marc",
            Courriel = "marc.belanger@v3r.ca"
        };

        var inscriptionValide = new Inscription
        {
            Id = 100,
            ActiviteId = 1,
            CitoyenId = 10,
            Statut = StatutInscription.Confirmee,
            ReservationToken = "token-reservation-123",
            JetonAnnulation = "jeton-annulation-secret-abc",
            DateInscription = DateTime.UtcNow.AddHours(-1)
        };

        var inscriptionPassee = new Inscription
        {
            Id = 200,
            ActiviteId = 2,
            CitoyenId = 10,
            Statut = StatutInscription.Confirmee,
            ReservationToken = "token-reservation-456",
            JetonAnnulation = "jeton-annulation-passee",
            DateInscription = DateTime.UtcNow.AddDays(-3)
        };

        var inscriptionDejaAnnulee = new Inscription
        {
            Id = 300,
            ActiviteId = 1,
            CitoyenId = 10,
            Statut = StatutInscription.Annulee,
            ReservationToken = "token-reservation-789",
            JetonAnnulation = "jeton-deja-annule",
            DateInscription = DateTime.UtcNow.AddHours(-5)
        };

        context.Activites.AddRange(activiteFuture, activitePassee);
        context.Citoyens.Add(citoyen);
        context.Inscriptions.AddRange(inscriptionValide, inscriptionPassee, inscriptionDejaAnnulee);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task AnnulerInscription_JetonValide_RetourneOkEtLibereLaPlace()
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_JetonValide_RetourneOkEtLibereLaPlace));
        var controller = new InscriptionsController(context);

        // Act
        var resultat = await controller.AnnulerInscription("jeton-annulation-secret-abc");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultat);
        var dto = Assert.IsType<AnnulationReponseDto>(okResult.Value);

        Assert.Equal(100, dto.InscriptionId);
        Assert.Equal(StatutInscription.Annulee.ToString(), dto.Statut);
        Assert.Equal(5, dto.PlacesRestantesApresAnnulation); // Capacité 5, 0 confirmée restante

        // Vérification en base de données
        var inscriptionEnDb = await context.Inscriptions.FindAsync(100);
        Assert.NotNull(inscriptionEnDb);
        Assert.Equal(StatutInscription.Annulee, inscriptionEnDb.Statut);
    }

    [Fact]
    public async Task AnnulerInscription_JetonInexistant_RetourneNotFound()
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_JetonInexistant_RetourneNotFound));
        var controller = new InscriptionsController(context);

        // Act
        var resultat = await controller.AnnulerInscription("jeton-completement-faux");

        // Assert
        Assert.IsType<NotFoundObjectResult>(resultat);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task AnnulerInscription_JetonVideOuNull_RetourneBadRequest(string? jetonInvalide)
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_JetonVideOuNull_RetourneBadRequest));
        var controller = new InscriptionsController(context);

        // Act
        var resultat = await controller.AnnulerInscription(jetonInvalide!);

        // Assert
        Assert.IsType<BadRequestObjectResult>(resultat);
    }

    [Fact]
    public async Task AnnulerInscription_DejaAnnulee_RetourneConflict()
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_DejaAnnulee_RetourneConflict));
        var controller = new InscriptionsController(context);

        // Act
        var resultat = await controller.AnnulerInscription("jeton-deja-annule");

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(resultat);
        Assert.Contains("déjà été annulée", conflictResult.Value?.ToString() ?? string.Empty);
    }

    [Fact]
    public async Task AnnulerInscription_ActivitePassee_RetourneBadRequest()
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_ActivitePassee_RetourneBadRequest));
        var controller = new InscriptionsController(context);

        // Act
        var resultat = await controller.AnnulerInscription("jeton-annulation-passee");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(resultat);
        Assert.Contains("déjà passée", badRequestResult.Value?.ToString() ?? string.Empty);
    }

    [Fact]
    public async Task AnnulerInscription_CreeLogAudit_ConformeLoi25SansDonneesNominatives()
    {
        // Arrange
        using var context = CreerContexte(nameof(AnnulerInscription_CreeLogAudit_ConformeLoi25SansDonneesNominatives));
        var controller = new InscriptionsController(context);

        // Act
        await controller.AnnulerInscription("jeton-annulation-secret-abc");

        // Assert
        var log = await context.LogsAudit
            .FirstOrDefaultAsync(l => l.Action == "Annulation" && l.EntiteId == 100);

        Assert.NotNull(log);
        Assert.Equal("Inscription", log.EntiteConcernee);
        Assert.Equal("Citoyen", log.Auteur);
        // Loi 25 : le détail ne doit pas contenir le nom ou courriel du citoyen
        Assert.DoesNotContain("Bélanger", log.Details);
        Assert.DoesNotContain("marc.belanger@v3r.ca", log.Details);
    }
}
