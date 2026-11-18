using EngagementCitoyen.Admin.Services;
using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EngagementCitoyen.Tests;

public class EmailServiceResilienceTests
{
    private class FakeEmailService : IEmailService
    {
        public bool AEteAppele { get; private set; }
        public string? DernierCourriel { get; private set; }
        public string? DernierPrenom { get; private set; }
        public string? DernierNom { get; private set; }
        public string? DernierNomActivite { get; private set; }
        public string? DernierLienAnnulation { get; private set; }
        public bool DoitEchouer { get; set; }

        public Task EnvoyerConfirmationInscriptionAsync(
            string courriel,
            string prenom,
            string nom,
            string nomActivite,
            string? lienAnnulation = null)
        {
            if (DoitEchouer)
            {
                throw new InvalidOperationException("Simulation de panne réseau / serveur SMTP indisponible");
            }

            AEteAppele = true;
            DernierCourriel = courriel;
            DernierPrenom = prenom;
            DernierNom = nom;
            DernierNomActivite = nomActivite;
            DernierLienAnnulation = lienAnnulation;

            return Task.CompletedTask;
        }

        public Task EnvoyerNotificationPromotionListeAttenteAsync(
            string courriel,
            string prenom,
            string nom,
            string nomActivite,
            string? lienAnnulation = null)
        {
            if (DoitEchouer)
            {
                throw new InvalidOperationException("Simulation de panne réseau / serveur SMTP indisponible");
            }

            AEteAppele = true;
            DernierCourriel = courriel;
            DernierPrenom = prenom;
            DernierNom = nom;
            DernierNomActivite = nomActivite;
            DernierLienAnnulation = lienAnnulation;

            return Task.CompletedTask;
        }
    }

    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);

        var activite = new Activite
        {
            Id = 1,
            Titre = "Atelier de permaculture trifluvienne",
            Description = "Sensibilisation à l'agriculture urbaine",
            Lieu = "Jardin communautaire Laviolette",
            DateHeure = DateTime.UtcNow.AddDays(10),
            DateFin = DateTime.UtcNow.AddDays(10).AddHours(2),
            CapaciteMax = 20,
            Statut = StatutActivite.Ouverte
        };

        var hold = new Inscription
        {
            Id = 10,
            ActiviteId = 1,
            Statut = StatutInscription.EnAttente,
            ReservationToken = "token-hold-valid",
            JetonAnnulation = "token-annul-secret",
            DateInscription = DateTime.UtcNow,
            DateExpiration = DateTime.UtcNow.AddMinutes(10)
        };

        context.Activites.Add(activite);
        context.Inscriptions.Add(hold);
        context.SaveChanges();

        return context;
    }

    private static InscriptionsController CreerControllerAvecContexteHttp(AppDbContext context, IEmailService emailService)
    {
        var controller = new InscriptionsController(
            context,
            emailService,
            NullLogger<InscriptionsController>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "http";
        httpContext.Request.Host = new HostString("localhost:5229");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        return controller;
    }

    [Fact]
    public async Task Confirmation_EnvoiEmailReussi_AppelleServiceEmailAvecLienAnnulation()
    {
        // Arrange
        using var context = CreerContexte(nameof(Confirmation_EnvoiEmailReussi_AppelleServiceEmailAvecLienAnnulation));
        var emailService = new FakeEmailService();
        var controller = CreerControllerAvecContexteHttp(context, emailService);

        var request = new ConfirmationInscriptionDto
        {
            ReservationToken = "token-hold-valid",
            Nom = "Gagnon",
            Prenom = "Julie",
            Courriel = "julie.gagnon@v3r.ca"
        };

        // Act
        var resultat = await controller.ConfirmerInscription(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultat);
        Assert.NotNull(okResult.Value);

        Assert.True(emailService.AEteAppele);
        Assert.Equal("julie.gagnon@v3r.ca", emailService.DernierCourriel);
        Assert.Equal("Julie", emailService.DernierPrenom);
        Assert.Equal("Gagnon", emailService.DernierNom);
        Assert.Equal("Atelier de permaculture trifluvienne", emailService.DernierNomActivite);
        Assert.NotNull(emailService.DernierLienAnnulation);
        Assert.True(emailService.DernierLienAnnulation.Contains("token-annul-secret") && (emailService.DernierLienAnnulation.Contains("/desinscription/") || emailService.DernierLienAnnulation.Contains("/api/inscriptions/annuler/")));
    }

    [Fact]
    public async Task Confirmation_ServeurEmailEnPanne_InscriptionDemeureConfirmeeEtRetourneOk()
    {
        // Arrange : simulation d'un serveur SMTP en panne
        using var context = CreerContexte(nameof(Confirmation_ServeurEmailEnPanne_InscriptionDemeureConfirmeeEtRetourneOk));
        var emailService = new FakeEmailService { DoitEchouer = true };
        var controller = CreerControllerAvecContexteHttp(context, emailService);

        var request = new ConfirmationInscriptionDto
        {
            ReservationToken = "token-hold-valid",
            Nom = "Gagnon",
            Prenom = "Julie",
            Courriel = "julie.gagnon@v3r.ca"
        };

        // Act
        var resultat = await controller.ConfirmerInscription(request);

        // Assert : Malgré la panne du courriel, l'inscription est garantie et retourne 200 OK
        var okResult = Assert.IsType<OkObjectResult>(resultat);
        var dto = Assert.IsType<ReponseInscriptionDto>(okResult.Value);
        Assert.Equal(StatutInscription.Confirmee.ToString(), dto.Statut);

        // Vérification en base de données : inscription bien persistée
        var inscriptionEnDb = await context.Inscriptions.FindAsync(10);
        Assert.NotNull(inscriptionEnDb);
        Assert.Equal(StatutInscription.Confirmee, inscriptionEnDb.Statut);
    }

    [Fact]
    public async Task InscriptionDirecte_ServeurEmailEnPanne_InscriptionDemeureConfirmeeEtRetourneCreated()
    {
        // Arrange
        using var context = CreerContexte(nameof(InscriptionDirecte_ServeurEmailEnPanne_InscriptionDemeureConfirmeeEtRetourneCreated));
        var emailService = new FakeEmailService { DoitEchouer = true };
        var controller = CreerControllerAvecContexteHttp(context, emailService);

        var request = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Nom = "Bouchard",
            Prenom = "Martin",
            Courriel = "martin.bouchard@v3r.ca"
        };

        // Act
        var resultat = await controller.InscrireDirectement(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(resultat);
        var dto = Assert.IsType<ReponseInscriptionDto>(createdResult.Value);
        Assert.Equal(StatutInscription.Confirmee.ToString(), dto.Statut);

        // Persistance garantie en base
        var inscriptionEnDb = await context.Inscriptions.FindAsync(dto.InscriptionId);
        Assert.NotNull(inscriptionEnDb);
        Assert.Equal(StatutInscription.Confirmee, inscriptionEnDb.Statut);
    }

    [Fact]
    public async Task ConsoleEmailService_EnvoiSimule_SExecuteSansException()
    {
        // Arrange
        var service = new ConsoleEmailService(NullLogger<ConsoleEmailService>.Instance);

        // Act & Assert
        var exception = await Record.ExceptionAsync(() => service.EnvoyerConfirmationInscriptionAsync(
            "test@v3r.ca",
            "Alex",
            "Tremblay",
            "Fête champêtre",
            "http://localhost:5229/api/inscriptions/annuler/123"));

        Assert.Null(exception);
    }
}
