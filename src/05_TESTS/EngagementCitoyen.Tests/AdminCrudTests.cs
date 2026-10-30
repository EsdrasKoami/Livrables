using System;
using System.Linq;
using System.Threading.Tasks;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Inscription = EngagementCitoyen.Backend.Entities.Inscription;
using EngagementCitoyen.Backend.Enums;
using EngagementCitoyen.Web.Admin.Services;
using EngagementCitoyen.Web.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class AdminCrudTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreerActivite_ChampsValides_CreeActiviteEtEnregistreLogAudit()
    {
        using var context = CreerContexte(nameof(CreerActivite_ChampsValides_CreeActiviteEtEnregistreLogAudit));
        var service = new ServiceAdminActivites(context);

        var nouveau = new ActiviteEditionModel
        {
            Id = 0,
            Titre = "Foire Éco-Citoyenne 2026",
            Description = "Grande foire environnementale au Parc Laviolette.",
            DateDebut = DateTime.UtcNow.AddDays(15),
            DateFin = DateTime.UtcNow.AddDays(15).AddHours(4),
            Lieu = "Parc Laviolette, Trois-Rivières",
            CapaciteMax = 150,
            Tags = "Environnement, Famille",
            ImageRef = "/images/activites/eco.jpg"
        };

        var resultat = await service.EnregistrerActiviteAsync(nouveau, "gestionnaire@v3r.net");

        Assert.True(resultat.Succes);
        Assert.True(resultat.ActiviteId > 0);

        var activiteEnBd = await context.Activites.FindAsync(resultat.ActiviteId);
        Assert.NotNull(activiteEnBd);
        Assert.Equal("Foire Éco-Citoyenne 2026", activiteEnBd.Titre);
        Assert.Equal(150, activiteEnBd.CapaciteMax);
        Assert.Equal(StatutActivite.Ouverte, activiteEnBd.Statut);

        // Vérification de la journalisation obligatoire Loi 25 / Audit
        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.Details.Contains("Foire Éco-Citoyenne 2026"));
        Assert.NotNull(log);
        Assert.Equal("Création d'activité", log.Action);
        Assert.Equal("gestionnaire@v3r.net", log.Auteur);
    }

    [Fact]
    public async Task CreerActivite_DateFinAnterieureADebut_RetourneErreurValidation()
    {
        using var context = CreerContexte(nameof(CreerActivite_DateFinAnterieureADebut_RetourneErreurValidation));
        var service = new ServiceAdminActivites(context);

        var invalide = new ActiviteEditionModel
        {
            Id = 0,
            Titre = "Test Invalide",
            Description = "Description",
            DateDebut = DateTime.UtcNow.AddDays(10),
            DateFin = DateTime.UtcNow.AddDays(9), // Antérieure !
            Lieu = "Trois-Rivières",
            CapaciteMax = 20
        };

        var resultat = await service.EnregistrerActiviteAsync(invalide, "admin@v3r.net");

        Assert.False(resultat.Succes);
        Assert.Contains("postérieure", resultat.Message);
    }

    [Fact]
    public async Task ModifierActivite_CapaciteSuperieureAuxInscrits_MetAJourAvecSucces()
    {
        using var context = CreerContexte(nameof(ModifierActivite_CapaciteSuperieureAuxInscrits_MetAJourAvecSucces));
        var activite = new Activite
        {
            Id = 50,
            Titre = "Atelier Ébénisterie",
            Description = "Ancienne description",
            DateHeure = DateTime.UtcNow.AddDays(20),
            DateFin = DateTime.UtcNow.AddDays(20).AddHours(2),
            Lieu = "Atelier Populaire",
            CapaciteMax = 15,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);

        // 3 inscriptions existantes
        context.Inscriptions.AddRange(
            new Inscription { Id = 1, ActiviteId = 50, Statut = StatutInscription.Confirmee, DateInscription = DateTime.UtcNow },
            new Inscription { Id = 2, ActiviteId = 50, Statut = StatutInscription.Confirmee, DateInscription = DateTime.UtcNow },
            new Inscription { Id = 3, ActiviteId = 50, Statut = StatutInscription.Confirmee, DateInscription = DateTime.UtcNow }
        );
        await context.SaveChangesAsync();

        var service = new ServiceAdminActivites(context);

        var modification = new ActiviteEditionModel
        {
            Id = 50,
            Titre = "Atelier Ébénisterie et Menuiserie Pro",
            Description = "Nouvelle description enrichie",
            DateDebut = DateTime.UtcNow.AddDays(22),
            DateFin = DateTime.UtcNow.AddDays(22).AddHours(3),
            Lieu = "Grand Atelier Municipal",
            CapaciteMax = 25, // Augmentation autorisée
            Tags = "Artisanat, Bois"
        };

        var resultat = await service.EnregistrerActiviteAsync(modification, "gestionnaire@v3r.net");

        Assert.True(resultat.Succes);

        var actMaj = await context.Activites.FindAsync(50);
        Assert.NotNull(actMaj);
        Assert.Equal("Atelier Ébénisterie et Menuiserie Pro", actMaj.Titre);
        Assert.Equal(25, actMaj.CapaciteMax);
        Assert.Equal("Grand Atelier Municipal", actMaj.Lieu);

        // Vérification audit
        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.EntiteId == 50 && l.Action == "Modification d'activité");
        Assert.NotNull(log);
    }

    [Fact]
    public async Task ModifierActivite_CapaciteInferieureAuxInscrits_RefuseModificationAvecErreur()
    {
        using var context = CreerContexte(nameof(ModifierActivite_CapaciteInferieureAuxInscrits_RefuseModificationAvecErreur));
        var activite = new Activite
        {
            Id = 60,
            Titre = "Initiation Escalade",
            Description = "Grimpe sur paroi rocheuse",
            DateHeure = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            Lieu = "Centre d'escalade",
            CapaciteMax = 10,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);

        // 8 inscriptions existantes
        for (int i = 1; i <= 8; i++)
        {
            context.Inscriptions.Add(new Inscription
            {
                Id = 100 + i,
                ActiviteId = 60,
                Statut = StatutInscription.Confirmee,
                DateInscription = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync();

        var service = new ServiceAdminActivites(context);

        var modification = new ActiviteEditionModel
        {
            Id = 60,
            Titre = "Initiation Escalade Réduite",
            Description = "Desc",
            DateDebut = DateTime.UtcNow.AddDays(5),
            DateFin = DateTime.UtcNow.AddDays(5).AddHours(2),
            Lieu = "Centre d'escalade",
            CapaciteMax = 5 // Invalide : 5 < 8 inscrits !
        };

        var resultat = await service.EnregistrerActiviteAsync(modification, "admin@v3r.net");

        Assert.False(resultat.Succes);
        Assert.Contains("8 inscriptions confirmées", resultat.Message);

        var act = await context.Activites.FindAsync(60);
        Assert.NotNull(act);
        Assert.Equal(10, act.CapaciteMax); // Inchangée
    }

    [Fact]
    public async Task AnnulerActivite_PasseStatutEnAnnuleeEtCreeLogAudit()
    {
        using var context = CreerContexte(nameof(AnnulerActivite_PasseStatutEnAnnuleeEtCreeLogAudit));
        var activite = new Activite
        {
            Id = 70,
            Titre = "Spectacle de Marionnettes",
            Description = "Spectacle jeune public",
            DateHeure = DateTime.UtcNow.AddDays(12),
            DateFin = DateTime.UtcNow.AddDays(12).AddHours(1),
            Lieu = "Bibliothèque municipale",
            CapaciteMax = 40,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);
        await context.SaveChangesAsync();

        var service = new ServiceAdminActivites(context);

        var resultat = await service.AnnulerActiviteAsync(70, "gestionnaire@v3r.net");

        Assert.True(resultat.Succes);

        var act = await context.Activites.FindAsync(70);
        Assert.NotNull(act);
        Assert.Equal(StatutActivite.Annulee, act.Statut);

        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.EntiteId == 70 && l.Action == "Annulation d'activité");
        Assert.NotNull(log);
    }

    [Fact]
    public async Task SupprimerActivite_SupprimeActiviteEtInscriptionsAssociees()
    {
        using var context = CreerContexte(nameof(SupprimerActivite_SupprimeActiviteEtInscriptionsAssociees));
        var activite = new Activite
        {
            Id = 80,
            Titre = "Atelier Éphémère",
            Description = "Atelier annulé ou test",
            DateHeure = DateTime.UtcNow.AddDays(1),
            DateFin = DateTime.UtcNow.AddDays(1).AddHours(1),
            Lieu = "Salle municipale B",
            CapaciteMax = 10,
            Statut = StatutActivite.Ouverte
        };
        context.Activites.Add(activite);
        context.Inscriptions.Add(new Inscription
        {
            Id = 201,
            ActiviteId = 80,
            Statut = StatutInscription.Confirmee,
            DateInscription = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new ServiceAdminActivites(context);

        var resultat = await service.SupprimerActiviteAsync(80, "gestionnaire@v3r.net");

        Assert.True(resultat.Succes);

        var actSupprimee = await context.Activites.FindAsync(80);
        Assert.Null(actSupprimee);

        var inscriptionsRestantes = await context.Inscriptions.Where(i => i.ActiviteId == 80).ToListAsync();
        Assert.Empty(inscriptionsRestantes);

        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.Action == "Suppression définitive d'activité" && l.EntiteId == 80);
        Assert.NotNull(log);
    }
}
