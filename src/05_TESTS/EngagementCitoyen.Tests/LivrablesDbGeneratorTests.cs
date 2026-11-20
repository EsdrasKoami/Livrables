using System;
using System.IO;
using System.Linq;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Seed;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EngagementCitoyen.Tests;

public class LivrablesDbGeneratorTests
{
    [Fact]
    public void GenererBasesDeDonneesPourLivrablesLea()
    {
        // Chemin de sortie des livrables Léa au niveau racine du projet
        var racineSolution = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        var repertoireLivrables = Path.Combine(racineSolution, "Livrables_Remise", "01_Bases_De_Donnees");
        Directory.CreateDirectory(repertoireLivrables);

        var cheminBdVide = Path.Combine(repertoireLivrables, "EngagementCitoyen_vide.db");
        var cheminBdRealiste = Path.Combine(repertoireLivrables, "EngagementCitoyen_donnees_realistes.db");

        // 1. Génération de la Base de Données Vide
        if (File.Exists(cheminBdVide))
        {
            File.Delete(cheminBdVide);
        }

        var optionsVide = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={cheminBdVide}")
            .Options;

        using (var contextVide = new AppDbContext(optionsVide))
        {
            InitialiseurDb.InitialiserVide(contextVide, inclureComptesAdmin: true);
            Assert.True(contextVide.Utilisateurs.Any(), "La base vide doit contenir les comptes de connexion administrateur pour le professeur.");
            Assert.Empty(contextVide.Activites);
            Assert.Empty(contextVide.Citoyens);
            Assert.Empty(contextVide.Inscriptions);
            Assert.Empty(contextVide.SuggestionsCitoyennes);
        }

        // 2. Génération de la Base de Données Réaliste (Trois-Rivières)
        if (File.Exists(cheminBdRealiste))
        {
            File.Delete(cheminBdRealiste);
        }

        var optionsRealiste = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={cheminBdRealiste}")
            .Options;

        using (var contextRealiste = new AppDbContext(optionsRealiste))
        {
            contextRealiste.Database.EnsureDeleted();
            contextRealiste.Database.EnsureCreated();
            InitialiseurDb.Initialiser(contextRealiste);

            Assert.True(contextRealiste.Activites.Count() >= 16, "La base réaliste doit contenir les activités de Trois-Rivières.");
            Assert.True(contextRealiste.Citoyens.Count() >= 10, "La base réaliste doit contenir des citoyens trifluviens.");
            Assert.True(contextRealiste.Inscriptions.Count() >= 15, "La base réaliste doit contenir des inscriptions réalistes.");
            Assert.True(contextRealiste.Utilisateurs.Count() >= 3, "La base réaliste doit contenir les 3 rôles admin.");
            Assert.True(contextRealiste.SuggestionsCitoyennes.Any(), "La base réaliste doit contenir des suggestions citoyennes.");
            Assert.True(contextRealiste.LogsAudit.Any(), "La base réaliste doit contenir des journaux d'audit Loi 25.");
        }

        Assert.True(File.Exists(cheminBdVide));
        Assert.True(File.Exists(cheminBdRealiste));
    }
}
