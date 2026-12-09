using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class InscriptionsApiControllerTests
{
    private static AppDbContext CreerContexteEnMemoire(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;

        var context = new AppDbContext(options);

        // Seed d'une activité active et disponible
        context.Activites.Add(new Activite
        {
            Id = 1,
            Titre = "Atelier de consultation citoyenne",
            Description = "Consultation publique sur le développement urbain",
            Lieu = "Hôtel de Ville de Trois-Rivières",
            DateHeure = DateTime.UtcNow.AddDays(7),
            DateFin = DateTime.UtcNow.AddDays(7).AddHours(2),
            CapaciteMax = 50,
            Statut = StatutActivite.Ouverte,
            Tags = "Consultation,Urbanisme"
        });

        // Seed d'une activité fermée (dans moins de 24h)
        context.Activites.Add(new Activite
        {
            Id = 2,
            Titre = "Activité imminente fermée",
            Description = "Inscriptions closes",
            Lieu = "Centre culturel",
            DateHeure = DateTime.UtcNow.AddHours(12),
            CapaciteMax = 10,
            Statut = StatutActivite.Ouverte,
            Tags = "Culture"
        });

        // Seed d'une activité complète
        context.Activites.Add(new Activite
        {
            Id = 3,
            Titre = "Activité déjà complète",
            Description = "Capacité atteinte",
            Lieu = "Aréna",
            DateHeure = DateTime.UtcNow.AddDays(10),
            CapaciteMax = 1,
            Statut = StatutActivite.Complete,
            Tags = "Sport"
        });

        context.Citoyens.Add(new Citoyen
        {
            Id = 99,
            Nom = "Existant",
            Prenom = "Citoyen",
            Courriel = "existant@v3r.ca"
        });

        context.Inscriptions.Add(new Inscription
        {
            Id = 999,
            ActiviteId = 3,
            CitoyenId = 99,
            Statut = StatutInscription.Confirmee,
            ReservationToken = "token_deja_rempli",
            DateInscription = DateTime.UtcNow,
            DateExpiration = DateTime.UtcNow
        });

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task InscriptionDirecte_PayloadValide_CreeInscriptionEtCitoyen()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_PayloadValide_CreeInscriptionEtCitoyen));
        var controller = new InscriptionsController(db);

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "  François  ",
            Nom = "  Bélanger  ",
            Courriel = "  francois.belanger@v3r.ca  ",
            Telephone = "819-555-4321"
        };

        var resultat = await controller.InscrireDirectement(requete);

        var createdResult = Assert.IsType<CreatedAtActionResult>(resultat);
        var responseDto = Assert.IsType<ReponseInscriptionDto>(createdResult.Value);

        Assert.Equal("francois.belanger@v3r.ca", responseDto.CitoyenCourriel);
        Assert.Equal("François Bélanger", responseDto.CitoyenNom);
        Assert.Equal("Confirmee", responseDto.Statut);

        // Vérification en base de données
        var citoyenEnBd = await db.Citoyens.FirstOrDefaultAsync(c => c.Courriel == "francois.belanger@v3r.ca");
        Assert.NotNull(citoyenEnBd);
        Assert.Equal("François", citoyenEnBd.Prenom);
        Assert.Equal("Bélanger", citoyenEnBd.Nom);
    }

    [Fact]
    public async Task InscriptionDirecte_ModeleInvalide_RetourneBadRequest()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_ModeleInvalide_RetourneBadRequest));
        var controller = new InscriptionsController(db);
        controller.ModelState.AddModelError("Nom", "Le nom contient des caractères invalides.");

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Jean123",
            Nom = "<script>alert(1)</script>",
            Courriel = "invalid-email"
        };

        var resultat = await controller.InscrireDirectement(requete);

        Assert.IsType<BadRequestObjectResult>(resultat);
    }

    [Fact]
    public async Task InscriptionDirecte_ActiviteInexistante_RetourneNotFound()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_ActiviteInexistante_RetourneNotFound));
        var controller = new InscriptionsController(db);

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 9999,
            Prenom = "Émilie",
            Nom = "Gagnon",
            Courriel = "emilie.gagnon@v3r.ca"
        };

        var resultat = await controller.InscrireDirectement(requete);

        Assert.IsType<NotFoundObjectResult>(resultat);
    }

    [Fact]
    public async Task InscriptionDirecte_ActiviteFermeeMoinsDe24h_RetourneBadRequest()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_ActiviteFermeeMoinsDe24h_RetourneBadRequest));
        var controller = new InscriptionsController(db);

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 2,
            Prenom = "Émilie",
            Nom = "Gagnon",
            Courriel = "emilie.gagnon@v3r.ca"
        };

        var resultat = await controller.InscrireDirectement(requete);

        Assert.IsType<BadRequestObjectResult>(resultat);
    }

    [Fact]
    public async Task InscriptionDirecte_ActiviteComplete_RetourneConflict()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_ActiviteComplete_RetourneConflict));
        var controller = new InscriptionsController(db);

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 3,
            Prenom = "Nouveau",
            Nom = "Citoyen",
            Courriel = "nouveau@v3r.ca"
        };

        var resultat = await controller.InscrireDirectement(requete);

        Assert.IsType<ConflictObjectResult>(resultat);
    }

    [Fact]
    public async Task InscriptionDirecte_DoubleInscriptionMemeCourriel_RetourneConflict()
    {
        var db = CreerContexteEnMemoire(nameof(InscriptionDirecte_DoubleInscriptionMemeCourriel_RetourneConflict));
        var controller = new InscriptionsController(db);

        var requete = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Sophie",
            Nom = "Lavigueur",
            Courriel = "sophie.lavigueur@v3r.ca"
        };

        // 1ère inscription : Succès
        var premierResultat = await controller.InscrireDirectement(requete);
        Assert.IsType<CreatedAtActionResult>(premierResultat);

        // 2ème inscription avec le même courriel sur la même activité : Rejet Conflict
        var deuxiemeResultat = await controller.InscrireDirectement(requete);
        Assert.IsType<ConflictObjectResult>(deuxiemeResultat);
    }

    [Fact]
    public async Task HoldSeat_Et_Confirmation_FonctionneCorrectement()
    {
        var db = CreerContexteEnMemoire(nameof(HoldSeat_Et_Confirmation_FonctionneCorrectement));
        var controller = new InscriptionsController(db);

        // Étape 1 : Hold de place
        var holdResult = await controller.ReserverPlace(1);
        var createdHold = Assert.IsType<CreatedAtActionResult>(holdResult);
        var holdDto = Assert.IsType<ReservationTemporaireDto>(createdHold.Value);

        Assert.NotNull(holdDto.ReservationToken);

        // Étape 2 : Confirmation avec données valides
        var confirmDto = new ConfirmationInscriptionDto
        {
            ReservationToken = holdDto.ReservationToken,
            Prenom = "Luc",
            Nom = "Bouchard",
            Courriel = "luc.bouchard@v3r.ca",
            Telephone = "819-555-9876"
        };

        var confirmResult = await controller.ConfirmerInscription(confirmDto);
        var okConfirm = Assert.IsType<OkObjectResult>(confirmResult);
        var confirmResponse = Assert.IsType<ReponseInscriptionDto>(okConfirm.Value);

        Assert.Equal("Confirmee", confirmResponse.Statut);
        Assert.Equal("luc.bouchard@v3r.ca", confirmResponse.CitoyenCourriel);
    }

    [Fact]
    public async Task Confirmation_JetonInvalide_RetourneNotFound()
    {
        var db = CreerContexteEnMemoire(nameof(Confirmation_JetonInvalide_RetourneNotFound));
        var controller = new InscriptionsController(db);

        var confirmDto = new ConfirmationInscriptionDto
        {
            ReservationToken = "jeton_completement_invalide_12345",
            Prenom = "Luc",
            Nom = "Bouchard",
            Courriel = "luc.bouchard@v3r.ca"
        };

        var confirmResult = await controller.ConfirmerInscription(confirmDto);
        Assert.IsType<NotFoundObjectResult>(confirmResult);
    }

    [Fact]
    public async Task FeatureFlagsDesactives_BloqueEndpointsInscriptions_AvecHttp403()
    {
        var db = CreerContexteEnMemoire(nameof(FeatureFlagsDesactives_BloqueEndpointsInscriptions_AvecHttp403));
        db.Activites.Add(new Activite
        {
            Id = 99,
            Titre = "Activité Test Flag",
            Description = "Description",
            Lieu = "Trois-Rivières",
            CapaciteMax = 10,
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            Statut = StatutActivite.Ouverte
        });
        await db.SaveChangesAsync();

        var parametres = new EngagementCitoyen.Backend.Services.ServiceParametresFonctionnalites(db);
        await parametres.BasculerAsync(EngagementCitoyen.Backend.Services.ServiceParametresFonctionnalites.Cles.InscriptionsOuvertes, false, "admin@v3r.net");
        await parametres.BasculerAsync(EngagementCitoyen.Backend.Services.ServiceParametresFonctionnalites.Cles.DesinscriptionAutonome, false, "admin@v3r.net");

        var controller = new InscriptionsController(db, parametresService: parametres);

        var resHold = await controller.ReserverPlace(99);
        var objHold = Assert.IsType<ObjectResult>(resHold);
        Assert.Equal(403, objHold.StatusCode);

        var resCancel = await controller.AnnulerInscription("jeton-test");
        var objCancel = Assert.IsType<ObjectResult>(resCancel);
        Assert.Equal(403, objCancel.StatusCode);
    }
}
