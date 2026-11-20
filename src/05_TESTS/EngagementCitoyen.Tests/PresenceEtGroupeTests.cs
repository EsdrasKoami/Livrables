using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Admin.Services;
using EngagementCitoyen.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class PresenceEtGroupeTests
{
    private AppDbContext CreerDbContextMemoire(string nomDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomDb)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task PointagePresence_ViaServiceAdmin_MetAJourStatutEtJournalise()
    {
        using var context = CreerDbContextMemoire(Guid.NewGuid().ToString());
        var activite = new Activite
        {
            Titre = "Atelier de poterie",
            Description = "Argile et céramique",
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            Lieu = "Atelier d'art",
            CapaciteMax = 10,
            Statut = StatutActivite.Ouverte
        };
        var citoyen = new Citoyen
        {
            Prenom = "Michel",
            Nom = "Bouchard",
            Courriel = "michel.bouchard@v3r.ca",
            Telephone = "819-555-1234"
        };
        context.Activites.Add(activite);
        context.Citoyens.Add(citoyen);
        await context.SaveChangesAsync();

        var inscription = new Inscription
        {
            ActiviteId = activite.Id,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.Confirmee,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = Guid.NewGuid().ToString("N"),
            StatutPresence = "Inscrit",
            NombrePlaces = 2,
            BesoinsParticuliers = "Accès PMR"
        };
        context.Inscriptions.Add(inscription);
        await context.SaveChangesAsync();

        var adminService = new ServiceAdminActivites(context);

        // Action : pointer Présent
        var resultat = await adminService.MettreAJourPresenceAsync(inscription.Id, "Présent", "Animateur");

        Assert.True(resultat.Succes);
        var inscriptionEnDb = await context.Inscriptions.FindAsync(inscription.Id);
        Assert.NotNull(inscriptionEnDb);
        Assert.Equal("Présent", inscriptionEnDb!.StatutPresence);

        // Vérifier le log d'audit
        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.Action == "Pointage Présence");
        Assert.NotNull(log);
        Assert.Equal("Animateur", log!.Auteur);
        Assert.Contains("Présent", log.Details);

        // Obtenir participants
        var participants = await adminService.ObtenirParticipantsAsync(activite.Id);
        Assert.Single(participants);
        Assert.Equal(inscription.Id, participants[0].InscriptionId);
        Assert.Equal("Présent", participants[0].StatutPresence);
        Assert.Equal(2, participants[0].NombrePlaces);
        Assert.Equal("Accès PMR", participants[0].BesoinsParticuliers);
    }

    [Fact]
    public async Task PointagePresence_ViaApiController_RetourneOkEtNouveauStatut()
    {
        using var context = CreerDbContextMemoire(Guid.NewGuid().ToString());
        var activite = new Activite
        {
            Titre = "Marche historique",
            Description = "Centre historique",
            DateHeure = DateTime.UtcNow.AddDays(3),
            DateFin = DateTime.UtcNow.AddDays(3).AddHours(2),
            Lieu = "Rue des Ursulines",
            CapaciteMax = 20,
            Statut = StatutActivite.Ouverte
        };
        var citoyen = new Citoyen
        {
            Prenom = "Lise",
            Nom = "Gagnon",
            Courriel = "lise.gagnon@v3r.ca"
        };
        context.Activites.Add(activite);
        context.Citoyens.Add(citoyen);
        await context.SaveChangesAsync();

        var inscription = new Inscription
        {
            ActiviteId = activite.Id,
            CitoyenId = citoyen.Id,
            Statut = StatutInscription.Confirmee,
            ReservationToken = Guid.NewGuid().ToString("N"),
            JetonAnnulation = Guid.NewGuid().ToString("N"),
            StatutPresence = "Inscrit"
        };
        context.Inscriptions.Add(inscription);
        await context.SaveChangesAsync();

        var controller = new InscriptionsController(context);

        var patchResult = await controller.MettreAJourPresence(inscription.Id, new MiseAJourPresenceDto { StatutPresence = "Retard" });

        var okResult = Assert.IsType<OkObjectResult>(patchResult);
        var reponse = Assert.IsType<ReponseInscriptionDto>(okResult.Value);
        Assert.Equal("Retard", reponse.StatutPresence);

        var inscriptionMaj = await context.Inscriptions.FindAsync(inscription.Id);
        Assert.Equal("Retard", inscriptionMaj!.StatutPresence);
    }

    [Fact]
    public void InscriptionGroupe_ReserverPlusieursPlaces_DeduitCorrectementCapacite()
    {
        using var context = CreerDbContextMemoire(Guid.NewGuid().ToString());
        var activite = new Activite
        {
            Titre = "Visite guidée du moulin",
            Description = "Patrimoine industriel",
            DateHeure = DateTime.UtcNow.AddDays(4),
            DateFin = DateTime.UtcNow.AddDays(4).AddHours(2),
            Lieu = "Moulin seigneurial",
            CapaciteMax = 5,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);
        context.SaveChanges();

        var activiteService = new ActiviteService(context);

        // Inscription d'un groupe de 3 places
        var hold = activiteService.ReserverPlaceAvecVerificationCourriel(
            activite.Id,
            "Pierre Lemieux",
            "pierre.lemieux@v3r.ca",
            "819-555-9876",
            "http://localhost:5229",
            nombrePlaces: 3,
            besoinsParticuliers: "Poussette double");

        Assert.NotNull(hold);
        Assert.Equal(3, hold.NombrePlaces);
        Assert.Equal("Poussette double", hold.BesoinsParticuliers);

        // Validation du courriel pour confirmer
        var (succes, _, insConfirmee) = activiteService.ValiderCourriel(hold.ReservationToken);
        Assert.True(succes);
        Assert.NotNull(insConfirmee);

        // Maintenant 3 places sur 5 sont occupées. Une demande de 3 places supplémentaires doit être refusée !
        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            activiteService.ReserverPlaceAvecVerificationCourriel(
                activite.Id,
                "Marc Belanger",
                "marc.belanger@v3r.ca",
                null,
                "http://localhost:5229",
                nombrePlaces: 3);
        });

        Assert.Contains("places", ex.Message, StringComparison.OrdinalIgnoreCase);

        // Une demande de 2 places doit réussir car 3 + 2 = 5 <= 5
        var hold2 = activiteService.ReserverPlaceAvecVerificationCourriel(
            activite.Id,
            "Julie Cote",
            "julie.cote@v3r.ca",
            null,
            "http://localhost:5229",
            nombrePlaces: 2);

        Assert.NotNull(hold2);
        Assert.Equal(2, hold2.NombrePlaces);
    }

    [Fact]
    public async Task InscriptionDirecte_AvecGroupeEtBesoins_SauvegardeCorrectement()
    {
        using var context = CreerDbContextMemoire(Guid.NewGuid().ToString());
        var activite = new Activite
        {
            Titre = "Atelier astronomie",
            Description = "Observation des étoiles",
            DateHeure = DateTime.UtcNow.AddDays(7),
            DateFin = DateTime.UtcNow.AddDays(7).AddHours(3),
            Lieu = "Observatoire",
            CapaciteMax = 20,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);
        await context.SaveChangesAsync();

        var controller = new InscriptionsController(context);

        var demande = new DemandeInscriptionDto
        {
            ActiviteId = activite.Id,
            Prenom = "Audrey",
            Nom = "Pelletier",
            Courriel = "audrey.pelletier@v3r.ca",
            Telephone = "819-555-4321",
            NombrePlaces = 4,
            BesoinsParticuliers = "Allergie aux arachides et besoin de chaise pour personne âgée"
        };

        var actionResult = await controller.InscrireDirectement(demande);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult);
        var reponse = Assert.IsType<ReponseInscriptionDto>(createdResult.Value);

        Assert.Equal(4, reponse.NombrePlaces);
        Assert.Equal("Allergie aux arachides et besoin de chaise pour personne âgée", reponse.BesoinsParticuliers);
        Assert.Equal("Inscrit", reponse.StatutPresence);

        // Vérification en base
        var insDb = await context.Inscriptions.FindAsync(reponse.InscriptionId);
        Assert.NotNull(insDb);
        Assert.Equal(4, insDb!.NombrePlaces);
        Assert.Equal("Allergie aux arachides et besoin de chaise pour personne âgée", insDb.BesoinsParticuliers);
        Assert.Equal("Inscrit", insDb.StatutPresence);
    }
}
