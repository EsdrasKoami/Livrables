using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EngagementCitoyen.Backend.Controllers;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class SuggestionCitoyenneTests
{
    private static AppDbContext CreerContexte(string nomBd)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"{nomBd}_{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);

        var s1 = new SuggestionCitoyenne
        {
            Id = 1,
            Titre = "Atelier de réparation de vélos au centre-ville",
            Description = "Sensibilisation au transport actif et mécanique de base",
            Categorie = "Environnement",
            Quartier = "Centre-ville",
            NombreVotes = 15,
            DateCreation = DateTime.UtcNow.AddDays(-5),
            EstApprouvee = true
        };

        var s2 = new SuggestionCitoyenne
        {
            Id = 2,
            Titre = "Cinéma sous les étoiles au Parc Laviolette",
            Description = "Projection de films familiaux les vendredis d'été",
            Categorie = "Culture",
            Quartier = "Trois-Rivières-Ouest",
            NombreVotes = 42,
            DateCreation = DateTime.UtcNow.AddDays(-2),
            EstApprouvee = true
        };

        context.SuggestionsCitoyennes.AddRange(s1, s2);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task GetAll_RetourneSuggestionsTrieesParNombreVotesDecroissant()
    {
        // Arrange
        using var context = CreerContexte(nameof(GetAll_RetourneSuggestionsTrieesParNombreVotesDecroissant));
        var controller = new SuggestionsController(context);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsType<List<SuggestionDto>>(okResult.Value);
        Assert.Equal(2, list.Count);
        Assert.Equal("Cinéma sous les étoiles au Parc Laviolette", list[0].Titre); // 42 votes > 15 votes
        Assert.Equal(42, list[0].NombreVotes);
    }

    [Fact]
    public async Task Create_SuggestionValide_CreeSuggestionEtJournaliseAudit()
    {
        // Arrange
        using var context = CreerContexte(nameof(Create_SuggestionValide_CreeSuggestionEtJournaliseAudit));
        var controller = new SuggestionsController(context);

        var nouvelle = new CreerSuggestionDto
        {
            Titre = "Cour de yoga gratuit au parc Populaire",
            Description = "Séances hebdomadaires de yoga en plein air pour tous les citoyens",
            Categorie = "Sport",
            Quartier = "Cap-de-la-Madeleine"
        };

        // Act
        var result = await controller.Create(nouvelle);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var dto = Assert.IsType<SuggestionDto>(createdResult.Value);
        Assert.Equal("Cour de yoga gratuit au parc Populaire", dto.Titre);
        Assert.Equal(1, dto.NombreVotes); // Initialisé avec le 1er vote

        // Vérification en base
        var enregistree = await context.SuggestionsCitoyennes.FindAsync(dto.Id);
        Assert.NotNull(enregistree);
        Assert.Equal("Sport", enregistree.Categorie);

        // Log d'audit
        var log = await context.LogsAudit.FirstOrDefaultAsync(l => l.Action == "Création de suggestion");
        Assert.NotNull(log);
    }

    [Fact]
    public async Task Create_ContenuInjectionHtmlXss_NettoieEtCreeSecurise()
    {
        // Arrange
        using var context = CreerContexte(nameof(Create_ContenuInjectionHtmlXss_NettoieEtCreeSecurise));
        var controller = new SuggestionsController(context);

        var malveillante = new CreerSuggestionDto
        {
            Titre = "<script>alert('xss')</script>Atelier poterie",
            Description = "<b>Description</b> avec des balises <iframe src='hack'></iframe>",
            Categorie = "<p>Culture</p>"
        };

        // Act
        var result = await controller.Create(malveillante);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var dto = Assert.IsType<SuggestionDto>(createdResult.Value);
        Assert.DoesNotContain("<script>", dto.Titre);
        Assert.DoesNotContain("<iframe>", dto.Description);
        Assert.Equal("Atelier poterie", dto.Titre);
        Assert.Equal("Description avec des balises", dto.Description);
    }

    [Fact]
    public async Task Vote_SuggestionExistante_IncrementeNombreVotes()
    {
        // Arrange
        using var context = CreerContexte(nameof(Vote_SuggestionExistante_IncrementeNombreVotes));
        var controller = new SuggestionsController(context);

        // Act : vote pour la suggestion #1 (initialement 15 votes)
        var result = await controller.Vote(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<SuggestionDto>(okResult.Value);
        Assert.Equal(16, dto.NombreVotes);

        var s1Bd = await context.SuggestionsCitoyennes.FindAsync(1);
        Assert.NotNull(s1Bd);
        Assert.Equal(16, s1Bd.NombreVotes);

        var logAudit = await context.LogsAudit.FirstOrDefaultAsync(l => l.Action == "Vote Citoyen");
        Assert.NotNull(logAudit);
    }

    [Fact]
    public async Task GetById_SuggestionInexistante_RetourneNotFound()
    {
        // Arrange
        using var context = CreerContexte(nameof(GetById_SuggestionInexistante_RetourneNotFound));
        var controller = new SuggestionsController(context);

        // Act
        var result = await controller.GetById(9999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
