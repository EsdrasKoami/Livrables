using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ParametresFonctionnalitesTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: nomBd)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task ObtenirTousAsync_InitialiseToutesLesFonctionnalitesActivesParDefaut()
    {
        using var context = CreerContexte(Guid.NewGuid().ToString());
        var service = new ServiceParametresFonctionnalites(context);

        var liste = await service.ObtenirTousAsync();

        Assert.Equal(31, liste.Count);
        Assert.Equal(ServiceParametresFonctionnalites.ObtenirCatalogueParDefaut().Count, liste.Count);
        Assert.Equal(liste.Count, liste.Select(x => x.Cle).Distinct().Count());
        Assert.All(liste, item => Assert.True(item.EstActive));
    }

    [Fact]
    public async Task BasculerAsync_DesactiveEtReactiveUneFonctionnaliteAvecAudit()
    {
        var dbName = Guid.NewGuid().ToString();
        using (var context = CreerContexte(dbName))
        {
            var service = new ServiceParametresFonctionnalites(context);
            await service.ObtenirTousAsync();

            var res = await service.BasculerAsync(
                ServiceParametresFonctionnalites.Cles.AssistantVirtuel,
                false,
                "admin@v3r.net");

            Assert.True(res.Succes);
            Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.AssistantVirtuel));

            var audit = await context.LogsAudit.FirstOrDefaultAsync(l => l.EntiteConcernee == "ParametreFonctionnalite");
            Assert.NotNull(audit);
            Assert.Equal("admin@v3r.net", audit.Auteur);
            Assert.Contains("DÉSACTIVÉE", audit.Details);
        }

        // Vérification de la persistance dans une nouvelle instance de service
        using (var context2 = CreerContexte(dbName))
        {
            var service2 = new ServiceParametresFonctionnalites(context2);
            await service2.ChargerEtatAsync();
            Assert.False(service2.EstActive(ServiceParametresFonctionnalites.Cles.AssistantVirtuel));
            Assert.True(service2.EstActive(ServiceParametresFonctionnalites.Cles.CarteInteractive));
        }
    }

    [Fact]
    public async Task DefinirEtatGlobalAsync_ParCategorie_DesactiveUniquementLaCategorieCiblee()
    {
        using var context = CreerContexte(Guid.NewGuid().ToString());
        var service = new ServiceParametresFonctionnalites(context);
        var catalogue = await service.ObtenirTousAsync();
        var attendu = catalogue.Count(c => c.Categorie == "Espace Citoyen");

        var nbModifies = await service.DefinirEtatGlobalAsync(false, "Espace Citoyen", "gestionnaire@v3r.net");

        Assert.Equal(attendu, nbModifies);
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.EspaceCitoyen));
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.SondagesEvaluations));
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.RappelCourrielCitoyen));
        Assert.True(service.EstActive(ServiceParametresFonctionnalites.Cles.CarteInteractive));
    }

    [Fact]
    public async Task DefinirEtatGlobalAsync_ToutDesactiverPuisToutActiver_Fonctionne()
    {
        using var context = CreerContexte(Guid.NewGuid().ToString());
        var service = new ServiceParametresFonctionnalites(context);
        var catalogue = await service.ObtenirTousAsync();

        var nbDesactives = await service.DefinirEtatGlobalAsync(false, null, "admin@v3r.net");
        Assert.Equal(catalogue.Count, nbDesactives);

        var tous = await service.ObtenirTousAsync();
        Assert.All(tous, p => Assert.False(p.EstActive));

        var nbReactives = await service.DefinirEtatGlobalAsync(true, null, "admin@v3r.net");
        Assert.Equal(catalogue.Count, nbReactives);

        tous = await service.ObtenirTousAsync();
        Assert.All(tous, p => Assert.True(p.EstActive));
    }

    [Fact]
    public async Task BasculerAsync_CleInconnue_RetourneEchecSansException()
    {
        using var context = CreerContexte(Guid.NewGuid().ToString());
        var service = new ServiceParametresFonctionnalites(context);

        var res = await service.BasculerAsync("CleInexistante", false, "admin@v3r.net");

        Assert.False(res.Succes);
    }

    [Fact]
    public async Task DefinirEtatGlobalAsync_AdministrationEtAjoutsProf_DesactiveUniquementAdmin()
    {
        using var context = CreerContexte(Guid.NewGuid().ToString());
        var service = new ServiceParametresFonctionnalites(context);
        var catalogue = await service.ObtenirTousAsync();
        var nbAdmin = catalogue.Count(c => c.Categorie == "Administration");

        var nbModifies = await service.DefinirEtatGlobalAsync(false, "Administration", "admin@v3r.net");

        Assert.Equal(nbAdmin, nbModifies);
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.TableauDeBordKpiAdmin));
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.PointagePresenceTerrain));
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.RecurrenceEtRessourcesAdmin));
        Assert.False(service.EstActive(ServiceParametresFonctionnalites.Cles.ModeSombreAdmin));
        Assert.True(service.EstActive(ServiceParametresFonctionnalites.Cles.InfosRassemblementAcces));
        Assert.True(service.EstActive(ServiceParametresFonctionnalites.Cles.ActivitesSimilaires));
    }
}
