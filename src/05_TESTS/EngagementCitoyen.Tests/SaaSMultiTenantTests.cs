using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Backend.Seed;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class SaaSMultiTenantTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);
        InitialiseurDb.AssurerOrganisations(context);
        return context;
    }

    [Fact]
    public async Task GetAll_RetourneToutesLesOrganisationsActives()
    {
        using var context = CreerContexte("Test_Organisations_GetAll");
        var controller = new OrganisationsController(context);

        var result = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var orgs = Assert.IsAssignableFrom<List<OrganisationDto>>(okResult.Value);
        Assert.True(orgs.Count >= 4);
        Assert.Contains(orgs, o => o.CodeSlug == "v3r");
        Assert.Contains(orgs, o => o.CodeSlug == "cegep-tr");
        Assert.Contains(orgs, o => o.CodeSlug == "festivoix");
        Assert.Contains(orgs, o => o.CodeSlug == "plein-air");
    }

    [Fact]
    public async Task GetByIdOuSlug_AvecSlugValide_RetourneOrganisation()
    {
        using var context = CreerContexte("Test_Organisations_GetBySlug");
        var controller = new OrganisationsController(context);

        var result = await controller.GetByIdOuSlug("festivoix");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var org = Assert.IsType<OrganisationDto>(okResult.Value);
        Assert.Equal("FestiVoix de Trois-Rivières", org.Nom);
        Assert.Equal("#E53E3E", org.CouleurPrimaire);
        Assert.Equal("FestivalPro", org.PlanAbonnement);
    }

    [Fact]
    public async Task ObtenirTout_AvecFiltreOrganisation_IsoleLesActivitesDuTenant()
    {
        using var context = CreerContexte("Test_Activites_FiltreOrg");

        // Activité pour V3R (Org 1)
        context.Activites.Add(new Activite
        {
            Id = 1,
            Titre = "Corvée municipale V3R",
            Description = "Nettoyage du parc",
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            Lieu = "Parc V3R",
            CapaciteMax = 30,
            OrganisationId = 1
        });

        // Activité pour FestiVoix (Org 3)
        context.Activites.Add(new Activite
        {
            Id = 2,
            Titre = "Concert FestiVoix",
            Description = "Musique au fleuve",
            DateHeure = DateTime.UtcNow.AddDays(10),
            DateFin = DateTime.UtcNow.AddDays(10).AddHours(4),
            Lieu = "Scène du fleuve",
            CapaciteMax = 200,
            OrganisationId = 3
        });

        await context.SaveChangesAsync();

        var controller = new ActivitesController(context);

        // Filtrer par FestiVoix (ID 3)
        var result = await controller.ObtenirTout(organisationId: 3);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsAssignableFrom<List<ActiviteDto>>(okResult.Value);
        Assert.Single(dtos);
        Assert.Equal("Concert FestiVoix", dtos[0].Titre);
        Assert.Equal(3, dtos[0].OrganisationId);
    }

    [Fact]
    public async Task ObtenirMesInscriptions_RetournePortailCitoyenComplet()
    {
        using var context = CreerContexte("Test_MesInscriptions_Portail");

        var citoyen = new Citoyen
        {
            Id = 10,
            Nom = "Bouchard",
            Prenom = "Marc",
            Courriel = "marc.bouchard@test.qc.ca",
            DateCreation = DateTime.UtcNow
        };
        context.Citoyens.Add(citoyen);

        var act1 = new Activite
        {
            Id = 101,
            Titre = "Atelier de vélo",
            DateHeure = DateTime.UtcNow.AddDays(3),
            DateFin = DateTime.UtcNow.AddDays(3).AddHours(2),
            Lieu = "Atelier V3R",
            CapaciteMax = 20,
            OrganisationId = 1
        };

        var act2 = new Activite
        {
            Id = 102,
            Titre = "Concert d'ouverture",
            DateHeure = DateTime.UtcNow.AddDays(8),
            DateFin = DateTime.UtcNow.AddDays(8).AddHours(3),
            Lieu = "Parc FestiVoix",
            CapaciteMax = 50,
            OrganisationId = 3
        };

        context.Activites.AddRange(act1, act2);

        // 1 inscription confirmée
        context.Inscriptions.Add(new Inscription
        {
            Id = 501,
            ActiviteId = act1.Id,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.Confirmee,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = "jeton-velo-123",
            DateInscription = DateTime.UtcNow.AddDays(-1),
            DateExpiration = DateTime.UtcNow.AddDays(-1)
        });

        // 1 inscription en liste d'attente
        context.Inscriptions.Add(new Inscription
        {
            Id = 502,
            ActiviteId = act2.Id,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.ListeAttente,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = "jeton-festivoix-456",
            DateInscription = DateTime.UtcNow,
            DateExpiration = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var controller = new InscriptionsController(context);

        var result = await controller.ObtenirMesInscriptions("marc.bouchard@test.qc.ca");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var portal = Assert.IsType<MesInscriptionsDto>(okResult.Value);

        Assert.Equal("marc.bouchard@test.qc.ca", portal.CourrielCitoyen);
        Assert.Single(portal.InscriptionsActives);
        Assert.Equal("Atelier de vélo", portal.InscriptionsActives[0].TitreActivite);
        Assert.Equal("jeton-velo-123", portal.InscriptionsActives[0].JetonAnnulation);

        Assert.Single(portal.InscriptionsEnAttente);
        Assert.Equal("Concert d'ouverture", portal.InscriptionsEnAttente[0].TitreActivite);
        Assert.Equal(1, portal.InscriptionsEnAttente[0].PositionFileAttente);
    }
}
