using System;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Web.Models;
using Xunit;

namespace EngagementCitoyen.Tests;

public class CalendrierHelperTests
{
    [Fact]
    public void GenererUrlGoogleCalendar_RetourneUrlConformeGoogle()
    {
        var debut = new DateTime(2026, 11, 15, 14, 0, 0, DateTimeKind.Utc);
        var fin = new DateTime(2026, 11, 15, 16, 0, 0, DateTimeKind.Utc);

        var url = CalendrierHelper.GenererUrlGoogleCalendar(
            "Nettoyage des berges",
            "Activité citoyenne bénévole",
            "Parc Portuaire",
            debut,
            fin);

        Assert.Contains("calendar.google.com/calendar/render?action=TEMPLATE", url);
        Assert.Contains("text=Nettoyage%20des%20berges", url);
        Assert.Contains("dates=20261115T140000Z/20261115T160000Z", url);
        Assert.Contains("location=Parc%20Portuaire", url);
    }

    [Fact]
    public void GenererUrlOutlook_RetourneUrlConformeOutlookLiveDeeplink()
    {
        var debut = new DateTime(2026, 11, 15, 14, 0, 0, DateTimeKind.Utc);
        var fin = new DateTime(2026, 11, 15, 16, 0, 0, DateTimeKind.Utc);

        var url = CalendrierHelper.GenererUrlOutlook(
            "Fête des récoltes",
            "Célébration d'automne",
            "Marché aux poissons",
            debut,
            fin);

        Assert.Contains("outlook.live.com/calendar/0/deeplink/compose", url);
        Assert.Contains("rru=addevent", url);
        Assert.Contains("subject=F%C3%AAte%20des%20r%C3%A9coltes", url);
        Assert.Contains("startdt=", url);
        Assert.Contains("enddt=", url);
    }

    [Fact]
    public void GenererUrlIcs_RetourneUrlEndpointStandardRfc5545()
    {
        var url = CalendrierHelper.GenererUrlIcs(42);
        Assert.Equal("/api/activites/42/calendrier.ics", url);
    }

    [Fact]
    public void GenererUrlGoogleCalendar_ActiviteAffichage_RespecteTraductionAnglaise()
    {
        var activite = new ActiviteAffichage
        {
            Id = 5,
            Titre = "Atelier d'initiation à la poterie et céramique",
            Description = "Découvrez l'art du tournage de l'argile.",
            Adresse = "Centre culturel",
            Date = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
            DateFin = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc)
        };

        var urlEn = CalendrierHelper.GenererUrlGoogleCalendar(activite, estAnglais: true);
        var urlFr = CalendrierHelper.GenererUrlGoogleCalendar(activite, estAnglais: false);

        Assert.Contains("Pottery", urlEn);
        Assert.Contains("poterie", urlFr);
    }

    [Fact]
    public void GenererUrlOutlook_ActiviteDetailDto_RetourneUrlValide()
    {
        var detail = new ActiviteDetailDto
        {
            Id = 12,
            Titre = "Conférence municipale",
            Description = "Présentation des nouveaux projets d'urbanisme.",
            Lieu = "Hôtel de Ville",
            DateHeure = new DateTime(2026, 11, 20, 19, 0, 0, DateTimeKind.Utc)
        };

        var url = CalendrierHelper.GenererUrlOutlook(detail, estAnglais: false);

        Assert.Contains("outlook.live.com", url);
        Assert.Contains("Conf%C3%A9rence%20municipale", url);
    }
}

