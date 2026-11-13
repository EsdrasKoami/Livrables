using System;
using System.Linq;
using System.Threading.Tasks;
using EngagementCitoyen.Admin.Services;
using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ListeAttenteTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);

        // Activité avec capacité de 1 place
        var activite = new Activite
        {
            Id = 10,
            Titre = "Atelier de poterie citoyenne",
            Description = "Atelier créatif au centre culturel",
            Lieu = "Centre culturel de Trois-Rivières",
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            CapaciteMax = 1,
            Statut = StatutActivite.Ouverte
        };

        // Citoyen #1 déjà inscrit et confirmé
        var citoyen1 = new Citoyen
        {
            Id = 100,
            Nom = "Dupont",
            Prenom = "Jean",
            Courriel = "jean.dupont@test.ca"
        };

        var inscription1 = new Inscription
        {
            Id = 500,
            ActiviteId = 10,
            CitoyenId = 100,
            Statut = StatutInscription.Confirmee,
            JetonAnnulation = "jeton-jean-dupont",
            DateInscription = DateTime.UtcNow.AddHours(-2)
        };

        context.Activites.Add(activite);
        context.Citoyens.Add(citoyen1);
        context.Inscriptions.Add(inscription1);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task RejoindreListeAttente_ActiviteComplete_InscritEnPosition1()
    {
        // Arrange
        using var context = CreerContexte(nameof(RejoindreListeAttente_ActiviteComplete_InscritEnPosition1));
        var controller = new InscriptionsController(context, new ConsoleEmailService(NullLogger<ConsoleEmailService>.Instance));

        var demande = new DemandeInscriptionDto
        {
            ActiviteId = 10,
            NomComplet = "Tremblay Marie",
            Courriel = "marie.tremblay@test.ca"
        };

        // Act
        var result = await controller.RejoindreListeAttente(10, demande);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var dto = Assert.IsType<ReponseListeAttenteDto>(createdResult.Value);
        Assert.Equal(1, dto.PositionListeAttente);
        Assert.Equal("ListeAttente", dto.Statut);

        var inscriptionBd = await context.Inscriptions.FirstOrDefaultAsync(i => i.Id == dto.InscriptionId);
        Assert.NotNull(inscriptionBd);
        Assert.Equal(StatutInscription.ListeAttente, inscriptionBd.Statut);
    }

    [Fact]
    public async Task RejoindreListeAttente_DeuxCitoyensAttente_AffectePositionsFifo()
    {
        // Arrange
        using var context = CreerContexte(nameof(RejoindreListeAttente_DeuxCitoyensAttente_AffectePositionsFifo));
        var controller = new InscriptionsController(context, new ConsoleEmailService(NullLogger<ConsoleEmailService>.Instance));

        var demande1 = new DemandeInscriptionDto { ActiviteId = 10, NomComplet = "Tremblay Marie", Courriel = "marie@test.ca" };
        var demande2 = new DemandeInscriptionDto { ActiviteId = 10, NomComplet = "Roy Paul", Courriel = "paul@test.ca" };

        // Act
        var res1 = await controller.RejoindreListeAttente(10, demande1);
        var res2 = await controller.RejoindreListeAttente(10, demande2);

        // Assert
        var dto1 = Assert.IsType<ReponseListeAttenteDto>(((CreatedAtActionResult)res1).Value);
        var dto2 = Assert.IsType<ReponseListeAttenteDto>(((CreatedAtActionResult)res2).Value);

        Assert.Equal(1, dto1.PositionListeAttente);
        Assert.Equal(2, dto2.PositionListeAttente);
    }

    [Fact]
    public async Task CancelRegistration_AvecListeAttente_PromutPremierEnAttenteFifo()
    {
        // Arrange
        using var context = CreerContexte(nameof(CancelRegistration_AvecListeAttente_PromutPremierEnAttenteFifo));
        var controller = new InscriptionsController(context, new ConsoleEmailService(NullLogger<ConsoleEmailService>.Instance));

        // Inscription de Marie en liste d'attente
        var demandeMarie = new DemandeInscriptionDto { ActiviteId = 10, NomComplet = "Tremblay Marie", Courriel = "marie@test.ca" };
        await controller.RejoindreListeAttente(10, demandeMarie);

        // Act : Jean annule sa réservation confirmée (place libérée)
        var resultAnnulation = await controller.AnnulerInscription("jeton-jean-dupont");

        // Assert
        Assert.IsType<OkObjectResult>(resultAnnulation);

        // Vérification de la promotion de Marie
        var inscriptionMarie = await context.Inscriptions
            .Include(i => i.Citoyen)
            .FirstOrDefaultAsync(i => i.Citoyen != null && i.Citoyen.Courriel == "marie@test.ca");

        Assert.NotNull(inscriptionMarie);
        Assert.Equal(StatutInscription.Confirmee, inscriptionMarie.Statut);

        // Log d'audit créé
        var logAudit = await context.LogsAudit.FirstOrDefaultAsync(l => l.Action == "Promotion Liste d'Attente");
        Assert.NotNull(logAudit);
        Assert.Contains("Promotion automatique depuis la liste d'attente", logAudit.Details);
    }

    [Fact]
    public async Task RejoindreListeAttente_CitoyenDejaInscrit_RetourneConflict()
    {
        // Arrange
        using var context = CreerContexte(nameof(RejoindreListeAttente_CitoyenDejaInscrit_RetourneConflict));
        var controller = new InscriptionsController(context);

        var demandeExistante = new DemandeInscriptionDto
        {
            ActiviteId = 10,
            NomComplet = "Dupont Jean",
            Courriel = "jean.dupont@test.ca"
        };

        // Act
        var result = await controller.RejoindreListeAttente(10, demandeExistante);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
    }
}
