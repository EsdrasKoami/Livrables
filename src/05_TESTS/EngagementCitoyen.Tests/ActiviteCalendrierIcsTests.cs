using System.Text;
using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ActiviteCalendrierIcsTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);

        var activite = new Activite
        {
            Id = 42,
            Titre = "Grande corvée environnementale du Saint-Maurice",
            Description = "Nettoyage et sensibilisation sur les berges du fleuve",
            Lieu = "Parc de l'Île Saint-Quentin",
            DateHeure = new DateTime(2026, 10, 15, 14, 0, 0, DateTimeKind.Utc),
            DateFin = new DateTime(2026, 10, 15, 17, 0, 0, DateTimeKind.Utc),
            CapaciteMax = 100,
            Statut = StatutActivite.Ouverte
        };

        context.Activites.Add(activite);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task ExporterCalendrierIcs_ActiviteExistante_RetourneFichierValideAvecMimeTypeIcs()
    {
        // Arrange
        using var context = CreerContexte(nameof(ExporterCalendrierIcs_ActiviteExistante_RetourneFichierValideAvecMimeTypeIcs));
        var controller = new ActivitesController(context);

        // Act
        var resultat = await controller.ExporterCalendrierIcs(42);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(resultat);
        Assert.Equal("text/calendar; charset=utf-8", fileResult.ContentType);
        Assert.Equal("activite-42.ics", fileResult.FileDownloadName);

        var contenu = Encoding.UTF8.GetString(fileResult.FileContents);
        Assert.Contains("BEGIN:VCALENDAR", contenu);
        Assert.Contains("VERSION:2.0", contenu);
        Assert.Contains("PRODID:-//Ville de Trois-Rivieres//Engagement Citoyen//FR", contenu);
        Assert.Contains("SUMMARY:Grande corvée environnementale du Saint-Maurice", contenu);
        Assert.Contains("LOCATION:Parc de l'Île Saint-Quentin\\, Trois-Rivières\\, QC", contenu);
        Assert.Contains("ORGANIZER;CN=Ville de Trois-Rivières", contenu);
        Assert.Contains("DTSTART:20261015T140000Z", contenu);
        Assert.Contains("DTEND:20261015T170000Z", contenu);
        Assert.Contains("END:VCALENDAR", contenu);
    }

    [Fact]
    public async Task ExporterCalendrierIcs_ActiviteInexistante_RetourneNotFound()
    {
        // Arrange
        using var context = CreerContexte(nameof(ExporterCalendrierIcs_ActiviteInexistante_RetourneNotFound));
        var controller = new ActivitesController(context);

        // Act
        var resultat = await controller.ExporterCalendrierIcs(9999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(resultat);
    }
}
