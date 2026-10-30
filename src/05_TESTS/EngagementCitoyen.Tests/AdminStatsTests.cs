using System;
using System.Collections.Generic;
using System.Linq;
using EngagementCitoyen.Web.Models;
using Xunit;

namespace EngagementCitoyen.Tests;

public class AdminStatsTests
{
    [Fact]
    public void Statistiques_CalculsTauxRemplissageEtCapacite_FonctionnentCorrectement()
    {
        var activites = new List<ActiviteAffichage>
        {
            new ActiviteAffichage
            {
                Id = 1,
                Titre = "Atelier Vélo",
                CapaciteMax = 20,
                InscriptionsCount = 15,
                Tags = new List<string> { "Transport", "Environnement" }
            },
            new ActiviteAffichage
            {
                Id = 2,
                Titre = "Yoga au parc",
                CapaciteMax = 30,
                InscriptionsCount = 30, // Complet
                Tags = new List<string> { "Sport", "Bien-être" }
            },
            new ActiviteAffichage
            {
                Id = 3,
                Titre = "Heure du conte",
                CapaciteMax = 50,
                InscriptionsCount = 5,
                Tags = new List<string> { "Culture", "Famille" }
            }
        };

        var totalInscriptions = activites.Sum(a => a.InscriptionsCount);
        var totalCapacite = activites.Sum(a => a.CapaciteMax);
        var totalPlacesRestantes = activites.Sum(a => a.PlacesRestantes);
        var completCount = activites.Count(a => a.EstComplete);
        var tauxRemplissage = Math.Round((double)totalInscriptions / totalCapacite * 100.0, 1);

        Assert.Equal(50, totalInscriptions);
        Assert.Equal(100, totalCapacite);
        Assert.Equal(50, totalPlacesRestantes);
        Assert.Equal(1, completCount);
        Assert.Equal(50.0, tauxRemplissage);

        // Top 1 par taux de remplissage
        var top1 = activites
            .OrderByDescending(a => (double)a.InscriptionsCount / a.CapaciteMax)
            .First();

        Assert.Equal("Yoga au parc", top1.Titre);
        Assert.True(top1.EstComplete);
    }

    [Fact]
    public void Statistiques_DivisionParZeroEvitee_SiAucuneActivite()
    {
        var activites = new List<ActiviteAffichage>();

        var totalCapacite = activites.Sum(a => a.CapaciteMax);
        var totalInscriptions = activites.Sum(a => a.InscriptionsCount);
        var taux = totalCapacite > 0 ? (double)totalInscriptions / totalCapacite * 100.0 : 0.0;

        Assert.Equal(0.0, taux);
    }
}

