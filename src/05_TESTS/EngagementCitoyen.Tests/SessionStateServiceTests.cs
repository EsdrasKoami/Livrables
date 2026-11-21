using System.Threading.Tasks;
using EngagementCitoyen.Web.Services;
using Xunit;

namespace EngagementCitoyen.Tests;

public class SessionStateServiceTests
{
    [Fact]
    public void ValeursParDefaut_SontCorrectes()
    {
        var service = new SessionStateService();

        Assert.Equal("normal", service.TaillePolice);
        Assert.True(service.EstTailleMinimale);
        Assert.False(service.EstTailleMaximale);
        Assert.Equal("100%", service.ObtenirPourcentageTaille());
        Assert.Equal("Normal", service.ObtenirNomTaille(false));
        Assert.Equal("Normal", service.ObtenirNomTaille(true));
        Assert.Equal("A", service.ObtenirIndicateurTaille());
    }

    [Fact]
    public async Task AugmenterTaillePolice_ProgresseCorrectementEtSArreteAuMaximum()
    {
        var service = new SessionStateService();

        // normal -> grand
        await service.AugmenterTaillePoliceAsync();
        Assert.Equal("grand", service.TaillePolice);
        Assert.Equal("130%", service.ObtenirPourcentageTaille());
        Assert.Equal("Grand", service.ObtenirNomTaille(false));
        Assert.Equal("Large", service.ObtenirNomTaille(true));
        Assert.Equal("A+", service.ObtenirIndicateurTaille());
        Assert.False(service.EstTailleMinimale);
        Assert.False(service.EstTailleMaximale);

        // grand -> tres-grand
        await service.AugmenterTaillePoliceAsync();
        Assert.Equal("tres-grand", service.TaillePolice);
        Assert.Equal("160%", service.ObtenirPourcentageTaille());
        Assert.Equal("Très grand", service.ObtenirNomTaille(false));
        Assert.Equal("Very Large", service.ObtenirNomTaille(true));
        Assert.Equal("A++", service.ObtenirIndicateurTaille());

        // tres-grand -> extra-grand
        await service.AugmenterTaillePoliceAsync();
        Assert.Equal("extra-grand", service.TaillePolice);
        Assert.Equal("195%", service.ObtenirPourcentageTaille());
        Assert.Equal("Maximum", service.ObtenirNomTaille(false));
        Assert.Equal("Maximum", service.ObtenirNomTaille(true));
        Assert.Equal("A+++", service.ObtenirIndicateurTaille());
        Assert.True(service.EstTailleMaximale);

        // extra-grand -> reste extra-grand (ne déborde pas)
        await service.AugmenterTaillePoliceAsync();
        Assert.Equal("extra-grand", service.TaillePolice);
        Assert.True(service.EstTailleMaximale);
    }

    [Fact]
    public async Task DiminuerTaillePolice_RegresseCorrectementEtSArreteAuMinimum()
    {
        var service = new SessionStateService();
        service.TaillePolice = "extra-grand";

        // extra-grand -> tres-grand
        await service.DiminuerTaillePoliceAsync();
        Assert.Equal("tres-grand", service.TaillePolice);
        Assert.Equal("160%", service.ObtenirPourcentageTaille());

        // tres-grand -> grand
        await service.DiminuerTaillePoliceAsync();
        Assert.Equal("grand", service.TaillePolice);
        Assert.Equal("130%", service.ObtenirPourcentageTaille());

        // grand -> normal
        await service.DiminuerTaillePoliceAsync();
        Assert.Equal("normal", service.TaillePolice);
        Assert.Equal("100%", service.ObtenirPourcentageTaille());
        Assert.True(service.EstTailleMinimale);

        // normal -> reste normal (ne descend pas plus bas)
        await service.DiminuerTaillePoliceAsync();
        Assert.Equal("normal", service.TaillePolice);
        Assert.True(service.EstTailleMinimale);
    }

    [Fact]
    public async Task ReinitialiserTaillePolice_RevientImmediatementANormal()
    {
        var service = new SessionStateService();
        service.TaillePolice = "extra-grand";

        await service.ReinitialiserTaillePoliceAsync();

        Assert.Equal("normal", service.TaillePolice);
        Assert.True(service.EstTailleMinimale);
        Assert.Equal("100%", service.ObtenirPourcentageTaille());
    }

    [Fact]
    public async Task ChangerTaillePolice_DeclencheOnChange()
    {
        var service = new SessionStateService();
        bool declenche = false;
        service.OnChange += () => declenche = true;

        await service.ChangerTaillePoliceAsync("grand");

        Assert.True(declenche);
        Assert.Equal("grand", service.TaillePolice);
    }

    [Fact]
    public async Task EnregistrerConsentementCookies_MetAJourEtatEtDeclencheOnChange()
    {
        var service = new SessionStateService();
        bool declenche = false;
        service.OnChange += () => declenche = true;

        Assert.Null(service.ConsentementCookies);
        Assert.False(service.AfficherGestionnaireCookies);

        await service.EnregistrerConsentementCookiesAsync("tous");

        Assert.True(declenche);
        Assert.Equal("tous", service.ConsentementCookies);
        Assert.False(service.AfficherGestionnaireCookies);
    }

    [Fact]
    public void GestionnaireCookies_OuvrirEtFermer_ModifieEtatEtDeclencheOnChange()
    {
        var service = new SessionStateService();
        int compteDeclenche = 0;
        service.OnChange += () => compteDeclenche++;

        service.OuvrirGestionnaireCookies();
        Assert.True(service.AfficherGestionnaireCookies);
        Assert.Equal(1, compteDeclenche);

        service.FermerGestionnaireCookies();
        Assert.False(service.AfficherGestionnaireCookies);
        Assert.Equal(2, compteDeclenche);
    }
}

