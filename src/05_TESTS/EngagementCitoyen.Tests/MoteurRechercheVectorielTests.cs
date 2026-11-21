using System;
using System.Collections.Generic;
using EngagementCitoyen.Web.Models;
using EngagementCitoyen.Web.Services;
using Xunit;

namespace EngagementCitoyen.Tests;

public class MoteurRechercheVectorielTests
{
    private List<ActiviteAffichage> CreerJeuDeTest()
    {
        var aujourdhui = DateTime.UtcNow.Date;
        DateTime dateSamedi;
        if (aujourdhui.DayOfWeek == DayOfWeek.Sunday)
        {
            dateSamedi = aujourdhui.AddDays(-1);
        }
        else
        {
            int deltaSamedi = ((int)DayOfWeek.Saturday - (int)aujourdhui.DayOfWeek + 7) % 7;
            dateSamedi = aujourdhui.AddDays(deltaSamedi);
        }

        return new List<ActiviteAffichage>
        {
            new ActiviteAffichage
            {
                Id = 1,
                Titre = "Atelier de poterie en famille",
                Description = "Initiation ludique au façonnage de l'argile pour parents et enfants.",
                Adresse = "Centre culturel de Trois-Rivières",
                Date = dateSamedi,
                CapaciteMax = 20,
                InscriptionsCount = 5,
                Tags = new List<string> { "Culture", "Famille", "Gratuit" }
            },
            new ActiviteAffichage
            {
                Id = 2,
                Titre = "Tournoi de soccer citoyen",
                Description = "Matchs amicaux de soccer sur gazon synthétique.",
                Adresse = "Parc des Pins",
                Date = aujourdhui.AddDays(10),
                CapaciteMax = 30,
                InscriptionsCount = 30, // Complet
                Tags = new List<string> { "Sport", "Plein air" }
            },
            new ActiviteAffichage
            {
                Id = 3,
                Titre = "Conférence historique municipale",
                Description = "L'histoire de la Mauricie et de la Nouvelle-France.",
                Adresse = "Bibliothèque Gatien-Lapointe",
                Date = aujourdhui.AddDays(14),
                CapaciteMax = 50,
                InscriptionsCount = 10,
                Tags = new List<string> { "Culture", "Bibliothèque", "Gratuit" }
            },
            new ActiviteAffichage
            {
                Id = 4,
                Titre = "Atelier Zéro Déchet et Décorations Écologiques",
                Description = "Création d'emballages écologiques et décorations durables pour le temps des fêtes.",
                Adresse = "Maison de la culture",
                Date = new DateTime(aujourdhui.Year, aujourdhui.Month, 1).AddMonths(1).AddDays(5),
                CapaciteMax = 25,
                InscriptionsCount = 8,
                Tags = new List<string> { "Environnement", "Famille", "Gratuit" }
            }
        };
    }

    [Fact]
    public void Rechercher_MoisProchain_TrouveActivitesDuMoisProchain()
    {
        var activites = CreerJeuDeTest();
        // Phrase exacte de l'utilisateur dans sa capture : "et pour le mois prochain"
        var res = MoteurRechercheVectoriel.Rechercher("et pour le mois prochain", activites, estAnglais: false);

        Assert.NotEmpty(res.Activites);
        Assert.Contains(res.Activites, a => a.Id == 4);
        Assert.False(res.AucuneActiviteTrouvee);
        Assert.Contains("le mois prochain", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_EtDeCetteSemaine_NeDoitPasDetecterMoisDeMaiMaisCetteSemaine()
    {
        var activites = CreerJeuDeTest();
        // Phrase exacte du citoyen : "et de cette semaine" (ne doit pas confondre "seMAIne" avec "mai")
        var res = MoteurRechercheVectoriel.Rechercher("et de cette semaine", activites, estAnglais: false);

        Assert.NotEmpty(res.Activites);
        Assert.DoesNotContain("mai 2027", res.MessageReponse, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("cette semaine", res.MessageReponse);
        Assert.False(res.AucuneActiviteTrouvee);
    }

    [Fact]
    public void Rechercher_SalutationPure_RetourneAccueilChaleureuxStyleGemini()
    {
        var activites = CreerJeuDeTest();
        var resFr = MoteurRechercheVectoriel.Rechercher("Bonjour", activites, estAnglais: false);

        Assert.Equal("salutation", resFr.IntentionDetectee);
        Assert.Contains("Bonjour !", resFr.MessageReponse);
        Assert.Contains("assistant citoyen", resFr.MessageReponse);

        var resEn = MoteurRechercheVectoriel.Rechercher("Hello! How are you?", activites, estAnglais: true);
        Assert.Equal("salutation", resEn.IntentionDetectee);
        Assert.Contains("Hello!", resEn.MessageReponse);
    }

    [Fact]
    public void Rechercher_Remerciement_RetourneCourtoisieMunicipale()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("Merci beaucoup !", activites, estAnglais: false);

        Assert.Equal("remerciement", res.IntentionDetectee);
        Assert.Contains("Avec grand plaisir", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_WeekendAvecTiret_TrouveActivitesDuWeekend()
    {
        var activites = CreerJeuDeTest();
        // Phrase exacte du citoyen avec le tiret "week-end"
        var res = MoteurRechercheVectoriel.Rechercher("Quelles sont les activités prévues pour ce week-end ?", activites, estAnglais: false);

        Assert.NotEmpty(res.Activites);
        Assert.Contains(res.Activites, a => a.Id == 1);
        Assert.False(res.AucuneActiviteTrouvee);
        Assert.Contains("ce week-end", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_BonjourAvecQuestion_PrefixeBonjour()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("Bonjour ! Quelles sont les activités prévues pour ce week-end ?", activites, estAnglais: false);

        Assert.NotEmpty(res.Activites);
        Assert.StartsWith("Bonjour !", res.MessageReponse);
        Assert.Contains("ce week-end", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_Loi25_RetourneReponseJuridiqueSansActivites()
    {
        var activites = CreerJeuDeTest();
        var resFr = MoteurRechercheVectoriel.Rechercher("Qu'en est-il de la Loi 25 et de mes données ?", activites, estAnglais: false);

        Assert.Equal("loi25", resFr.IntentionDetectee);
        Assert.Contains("Loi 25 québécoise", resFr.MessageReponse);
        Assert.Empty(resFr.Activites);

        var resEn = MoteurRechercheVectoriel.Rechercher("How do you respect privacy and Law 25?", activites, estAnglais: true);
        Assert.Equal("loi25", resEn.IntentionDetectee);
        Assert.Contains("Law 25", resEn.MessageReponse);
    }

    [Fact]
    public void Rechercher_ProcedureInscription_RetourneAideInscription()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("comment s inscrire a une activite ?", activites, estAnglais: false);

        Assert.Equal("aide_inscription", res.IntentionDetectee);
        Assert.Contains("S'inscrire", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_Contact311_RetourneCoordonneesMunicipales()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("quel est le telephone ou contact du 311 ?", activites, estAnglais: false);

        Assert.Equal("contact", res.IntentionDetectee);
        Assert.Contains("311", res.MessageReponse);
    }

    [Fact]
    public void Rechercher_ActivitesGratuites_PrioriseGratuit()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("activites gratuites", activites, estAnglais: false);

        Assert.NotEmpty(res.Activites);
        Assert.All(res.Activites, a => Assert.Contains(a.Tags, t => t.Contains("Gratuit", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void Rechercher_RequeteInconnue_RetourneAucuneActiviteTrouveeAvecSuggestions()
    {
        var activites = CreerJeuDeTest();
        var res = MoteurRechercheVectoriel.Rechercher("cours de pilotage sous-marin spatial", activites, estAnglais: false);

        Assert.True(res.AucuneActiviteTrouvee);
        Assert.Contains("Aucune activité ne correspond à votre recherche", res.MessageReponse);
        Assert.NotEmpty(res.Activites); // Fournit les activités populaires de secours
    }
}
