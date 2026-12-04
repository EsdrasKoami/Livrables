using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Backend.Seed;

public static class InitialiseurDb
{
    public static void Initialiser(AppDbContext context)
    {
        // Auto-réparation du schéma SQLite : garantit que toutes les colonnes requises existent
        try
        {
            context.Database.EnsureCreated();
            // Teste la présence réelle de toutes les colonnes en base
            _ = context.Activites.Select(a => new { a.DateHeure, a.Latitude, a.Longitude, a.Lieu, a.ImageRef, a.MaterielRequis, a.OrganisationId }).FirstOrDefault();
            _ = context.Inscriptions.Select(i => new { i.JetonAnnulation, i.NombrePlaces, i.StatutPresence, i.BesoinsParticuliers }).FirstOrDefault();
            _ = context.SuggestionsCitoyennes.Select(s => new { s.Id, s.NombreVotes }).FirstOrDefault();
            _ = context.Organisations.Select(o => new { o.Id, o.CodeSlug }).FirstOrDefault();
            
            try
            {
                _ = context.Citoyens.Select(c => new { c.MotDePasseHash }).FirstOrDefault();
            }
            catch
            {
                try
                {
                    context.Database.ExecuteSqlRaw("ALTER TABLE Citoyens ADD COLUMN MotDePasseHash TEXT;");
                }
                catch { }
            }
        }
        catch
        {
            // Si le schéma SQLite est antérieur (ex: colonne MaterielRequis manquante), réinitialiser proprement
            try
            {
                context.Database.EnsureDeleted();
            }
            catch { }

            context.Database.EnsureCreated();
        }

        // Toujours garantir que les organisations SaaS, comptes administratifs, citoyens, avis et paramètres existent
        AssurerOrganisations(context);
        AssurerUtilisateurs(context);
        AssurerCitoyensMdp(context);
        AssurerAvisCitoyens(context);
        AssurerParametresFonctionnalites(context);

        // Si les activités complètes de test existent déjà (incluant FestiVoix, une activité complète et l'activité passée)
        if (context.Activites.Count() >= 16 && 
            context.Activites.Any(a => a.Titre.Contains("FestiVoix")) &&
            context.Activites.Any(a => a.Titre.Contains("passée")) &&
            context.Inscriptions.Count() >= 20)
        {
            var maintenant = DateTime.UtcNow;
            DateTime dateSamedi;
            DateTime dateDimanche;
            if (maintenant.DayOfWeek == DayOfWeek.Sunday)
            {
                dateSamedi = maintenant.Date.AddDays(-1);
                dateDimanche = maintenant.Date;
            }
            else
            {
                int deltaSamedi = ((int)DayOfWeek.Saturday - (int)maintenant.DayOfWeek);
                dateSamedi = maintenant.Date.AddDays(deltaSamedi);
                dateDimanche = dateSamedi.AddDays(1);
            }

            var actWeekend1 = context.Activites.FirstOrDefault(a => a.Titre.Contains("Marché des saveurs"));
            if (actWeekend1 == null)
            {
                actWeekend1 = new Activite
                {
                    Titre = "Marché des saveurs et artisans trifluviens",
                    Description = "Grand marché public du week-end au bord du fleuve avec kiosques de producteurs locaux, dégustations du terroir, animation musicale et ateliers artisanaux pour toute la famille.",
                    DateDebut = dateSamedi.AddHours(10),
                    DateFin = dateSamedi.AddHours(16),
                    Adresse = "Parc Portuaire, Rue du Fleuve, Trois-Rivières",
                    CapaciteMax = 80,
                    ImageUrl = "https://images.unsplash.com/photo-1488459716781-31db52582fe9?auto=format&fit=crop&w=900&q=80",
                    Tags = "Culture,Famille,Gratuit,Vie communautaire",
                    Latitude = 46.3420,
                    Longitude = -72.5380,
                    OrganisationId = 1,
                    MaterielRequis = "Sacs réutilisables pour les emplettes locales."
                };
                context.Activites.Add(actWeekend1);
            }
            else
            {
                actWeekend1.DateDebut = dateSamedi.AddHours(10);
                actWeekend1.DateFin = dateSamedi.AddHours(16);
            }

            var actWeekend2 = context.Activites.FirstOrDefault(a => a.Titre.Contains("Randonnée d'automne"));
            if (actWeekend2 == null)
            {
                actWeekend2 = new Activite
                {
                    Titre = "Randonnée d'automne et plein air à l'Île Saint-Quentin",
                    Description = "Marche guidée d'observation de la nature et circuit pédestre familial avec animateur naturaliste. Chocolat chaud offert aux participants à l'arrivée.",
                    DateDebut = dateDimanche.AddHours(13).AddMinutes(30),
                    DateFin = dateDimanche.AddHours(16),
                    Adresse = "Parc de l'Île Saint-Quentin, 10 Place de la Piste, Trois-Rivières",
                    CapaciteMax = 50,
                    ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=900&q=80",
                    Tags = "Sport,Plein air,Famille,Gratuit,Environnement",
                    Latitude = 46.3530,
                    Longitude = -72.5250,
                    OrganisationId = 1,
                    MaterielRequis = "Chaussures de marche confortables et vêtements adaptés à la météo."
                };
                context.Activites.Add(actWeekend2);
            }
            else
            {
                actWeekend2.DateDebut = dateDimanche.AddHours(13).AddMinutes(30);
                actWeekend2.DateFin = dateDimanche.AddHours(16);
            }

            context.SaveChanges();
            return;
        }

        // Nettoyage pour insérer la liste complète des activités géolocalisées
        if (context.Activites.Any())
        {
            context.Inscriptions.RemoveRange(context.Inscriptions);
            context.Activites.RemoveRange(context.Activites);
            context.Citoyens.RemoveRange(context.Citoyens);
            context.SaveChanges();
        }

        var maintenantUtc = DateTime.UtcNow;
        DateTime dateSamediMain;
        DateTime dateDimancheMain;
        if (maintenantUtc.DayOfWeek == DayOfWeek.Sunday)
        {
            dateSamediMain = maintenantUtc.Date.AddDays(-1);
            dateDimancheMain = maintenantUtc.Date;
        }
        else
        {
            int deltaSamedi = ((int)DayOfWeek.Saturday - (int)maintenantUtc.DayOfWeek);
            dateSamediMain = maintenantUtc.Date.AddDays(deltaSamedi);
            dateDimancheMain = dateSamediMain.AddDays(1);
        }

        // 1. Activités riches et réalistes pour la Ville de Trois-Rivières et la Mauricie
        var activites = new List<Activite>
        {
            new Activite
            {
                Titre = "Marché des saveurs et artisans trifluviens",
                Description = "Grand marché public du week-end au bord du fleuve avec kiosques de producteurs locaux, dégustations du terroir, animation musicale et ateliers artisanaux pour toute la famille.",
                DateDebut = dateSamediMain.AddHours(10),
                DateFin = dateSamediMain.AddHours(16),
                Adresse = "Parc Portuaire, Rue du Fleuve, Trois-Rivières",
                CapaciteMax = 80,
                ImageUrl = "https://images.unsplash.com/photo-1488459716781-31db52582fe9?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Famille,Gratuit,Vie communautaire",
                Latitude = 46.3420,
                Longitude = -72.5380,
                OrganisationId = 1,
                MaterielRequis = "Sacs réutilisables pour les emplettes locales."
            },
            new Activite
            {
                Titre = "Randonnée d'automne et plein air à l'Île Saint-Quentin",
                Description = "Marche guidée d'observation de la nature et circuit pédestre familial avec animateur naturaliste. Chocolat chaud offert aux participants à l'arrivée.",
                DateDebut = dateDimancheMain.AddHours(13).AddMinutes(30),
                DateFin = dateDimancheMain.AddHours(16),
                Adresse = "Parc de l'Île Saint-Quentin, 10 Place de la Piste, Trois-Rivières",
                CapaciteMax = 50,
                ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=900&q=80",
                Tags = "Sport,Plein air,Famille,Gratuit,Environnement",
                Latitude = 46.3530,
                Longitude = -72.5250,
                OrganisationId = 1,
                MaterielRequis = "Chaussures de marche confortables et vêtements adaptés à la météo."
            },
            new Activite
            {
                Titre = "Soirée estivale en musique au bord du fleuve",
                Description = "Spectacle musical au coucher du soleil avec des artistes de la scène trifluvienne. Ambiance conviviale, food trucks locaux et terrasses ouvertes.",
                DateDebut = DateTime.UtcNow.AddDays(7).Date.AddHours(19),
                DateFin = DateTime.UtcNow.AddDays(7).Date.AddHours(22).AddMinutes(30),
                Adresse = "Amphithéâtre Cogeco, 100 Avenue des Draveurs, Trois-Rivières",
                CapaciteMax = 150,
                ImageUrl = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Festivals et événements,Musique",
                Latitude = 46.3475,
                Longitude = -72.5332,
                MaterielRequis = null // Pas de matériel particulier
            },
            new Activite
            {
                Titre = "Grande corvée citoyenne au Parc Laviolette",
                Description = "Nettoyage écologique des berges du Saint-Laurent et atelier de sensibilisation à la biodiversité fluviale. Gants et collations fournis.",
                DateDebut = DateTime.UtcNow.AddDays(12).Date.AddHours(9).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(12).Date.AddHours(13),
                Adresse = "Parc Laviolette, Rue Notre-Dame Ouest, Trois-Rivières",
                CapaciteMax = 40,
                ImageUrl = "https://images.unsplash.com/photo-1542601906990-b4d3fb778b09?auto=format&fit=crop&w=900&q=80",
                Tags = "Environnement,Vie communautaire,Écologie",
                Latitude = 46.3155,
                Longitude = -72.5855,
                MaterielRequis = "Bottes de travail ou chaussures fermées tout-terrain, gants de travail robustes, bouteille d'eau réutilisable et vêtements adaptés à la météo."
            },
            new Activite
            {
                Titre = "Atelier d'initiation à la poterie et céramique",
                Description = "Atelier pratique de tournage et façonnage de l'argile animé par les maîtres céramistes du Centre culturel Pauline-Julien. Places très limitées pour un apprentissage personnalisé.",
                DateDebut = DateTime.UtcNow.AddDays(10).Date.AddHours(14),
                DateFin = DateTime.UtcNow.AddDays(10).Date.AddHours(17),
                Adresse = "Centre culturel Pauline-Julien, 150 Rue Fusey, Trois-Rivières",
                CapaciteMax = 10,
                ImageUrl = "https://images.unsplash.com/photo-1565193566173-7a0ee3dbe261?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Artisanat,Atelier pratique",
                Latitude = 46.3610,
                Longitude = -72.5320,
                MaterielRequis = "Tablier ou vêtements confortables pouvant être tachés par l'argile, serviette à mains personnelle."
            },
            new Activite
            {
                Titre = "Club de lecture et heure du conte pour familles",
                Description = "Découvertes littéraires animées pour les 4 à 10 ans et leurs parents. Rencontre avec des auteurs jeunesse de la Mauricie.",
                DateDebut = DateTime.UtcNow.AddDays(14).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(14).Date.AddHours(12),
                Adresse = "Bibliothèque Gatien-Lapointe, 1225 Place de l'Hôtel-de-Ville, Trois-Rivières",
                CapaciteMax = 25,
                ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=900&q=80",
                Tags = "Jeunesse,Famille,Lecture",
                Latitude = 46.3425,
                Longitude = -72.5440,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Consultation citoyenne : Le Cœur Urbain de Demain",
                Description = "Forum ouvert et tables rondes citoyennes sur le plan d'aménagement urbain et les pistes cyclables du centre-ville. Venez faire entendre votre voix.",
                DateDebut = DateTime.UtcNow.AddDays(18).Date.AddHours(18).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(18).Date.AddHours(21),
                Adresse = "Hôtel de Ville de Trois-Rivières, 1325 Place de l'Hôtel-de-Ville, Trois-Rivières",
                CapaciteMax = 60,
                ImageUrl = "https://images.unsplash.com/photo-1577495508048-b635879837f1?auto=format&fit=crop&w=900&q=80",
                Tags = "Politique municipale,Consultation,Urbanisme",
                Latitude = 46.3432,
                Longitude = -72.5429,
                MaterielRequis = "Bloc-notes et stylo (documents de consultation fournis sur place)."
            },
            new Activite
            {
                Titre = "Course familiale et marche santé au Parc de l'Île Saint-Quentin",
                Description = "Événement sportif intergénérationnel (boucles de 1 km, 3 km et 5 km). Médailles pour tous les jeunes participants et collations locales offertes à l'arrivée.",
                DateDebut = DateTime.UtcNow.AddDays(21).Date.AddHours(9),
                DateFin = DateTime.UtcNow.AddDays(21).Date.AddHours(12),
                Adresse = "Île Saint-Quentin, 10 Place Saint-Quentin, Trois-Rivières",
                CapaciteMax = 120,
                ImageUrl = "https://images.unsplash.com/photo-1476480862126-209bfaa8edc8?auto=format&fit=crop&w=900&q=80",
                Tags = "Sports et loisirs,Santé,Plein air",
                Latitude = 46.3530,
                Longitude = -72.5180,
                MaterielRequis = "Chaussures de course ou de marche adaptées, tenue sportive selon la météo et gourde d'eau."
            },
            new Activite
            {
                Titre = "Safari photo et observation de la faune boréale",
                Description = "Excursion guidée avec un naturaliste et photographe professionnel à la découverte de la biodiversité des tourbières et forêts du parc national.",
                DateDebut = DateTime.UtcNow.AddDays(15).Date.AddHours(8),
                DateFin = DateTime.UtcNow.AddDays(15).Date.AddHours(12),
                Adresse = "Parc national de la Mauricie, Secteur Saint-Jean-des-Piles",
                CapaciteMax = 30,
                ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=900&q=80",
                Tags = "Environnement,Plein air,Faune",
                Latitude = 46.7200,
                Longitude = -72.7600,
                MaterielRequis = "Appareil photo reflex/hybride ou téléphone avec bon zoom, jumelles recommandées, souliers de marche tout-terrain."
            },
            new Activite
            {
                Titre = "Atelier de poterie mauricienne (Complet - Test Liste d'Attente)",
                Description = "Atelier créatif de poterie traditionnelle québécoise animé par des maîtres artisans locaux. COMPLET : vous pouvez tester la file d'attente prioritaire !",
                DateDebut = DateTime.UtcNow.AddDays(8).Date.AddHours(13).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(8).Date.AddHours(16),
                Adresse = "Centre culturel Pauline-Julien, Trois-Rivières",
                CapaciteMax = 12,
                ImageUrl = "https://images.unsplash.com/photo-1565193566173-7a0ee3dbe261?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Artisanat,Poterie",
                Latitude = 46.3610,
                Longitude = -72.5320,
                MaterielRequis = "Vêtements confortables."
            },
            new Activite
            {
                Titre = "Concert symphonique au coucher du soleil",
                Description = "Les grands airs classiques et œuvres québécoises interprétés par l'Orchestre symphonique de Trois-Rivières.",
                DateDebut = DateTime.UtcNow.AddDays(9).Date.AddHours(20),
                DateFin = DateTime.UtcNow.AddDays(9).Date.AddHours(22),
                Adresse = "Parc Portuaire de Trois-Rivières",
                CapaciteMax = 100,
                ImageUrl = "https://images.unsplash.com/photo-1465847899084-d164df4dedc6?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Musique,Concert",
                Latitude = 46.3420,
                Longitude = -72.5380,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Atelier Zéro Déchet et Compostage Urbain",
                Description = "Apprenez les gestes simples pour réduire vos déchets au quotidien, fabriquer vos produits ménagers naturels et bien composter en ville.",
                DateDebut = DateTime.UtcNow.AddDays(11).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(11).Date.AddHours(12),
                Adresse = "Éco-centre de Trois-Rivières, 1800 Rue Saint-François-Xavier",
                CapaciteMax = 35,
                ImageUrl = "https://images.unsplash.com/photo-1532996122724-e3c354a0b15b?auto=format&fit=crop&w=900&q=80",
                Tags = "Environnement,Écologie,Atelier pratique",
                Latitude = 46.3490,
                Longitude = -72.5510,
                MaterielRequis = "Petits bocaux en verre avec couvercles pour emporter vos confections d'entretien naturel."
            },
            new Activite
            {
                Titre = "Tournoi d'échecs citoyen et blitz du samedi",
                Description = "Tournoi convivial ouvert aux joueurs de tous calibres, des débutants aux maîtres. Horloges et pendules fournies.",
                DateDebut = DateTime.UtcNow.AddDays(13).Date.AddHours(13),
                DateFin = DateTime.UtcNow.AddDays(13).Date.AddHours(17),
                Adresse = "Maison de la culture de Trois-Rivières, Salle Rodolphe-Mathieu",
                CapaciteMax = 48,
                ImageUrl = "https://images.unsplash.com/photo-1529699211952-734e80c4d42b?auto=format&fit=crop&w=900&q=80",
                Tags = "Sports et loisirs,Jeux,Culture",
                Latitude = 46.3440,
                Longitude = -72.5450,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Découverte des étoiles et astronomie au télescope",
                Description = "Soirée d'observation astronomique des constellations, de la lune et des planètes avec le Club d'astronomie de la Mauricie.",
                DateDebut = DateTime.UtcNow.AddDays(16).Date.AddHours(20).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(16).Date.AddHours(23),
                Adresse = "Observatoire du Cégep de Trois-Rivières, 3500 Rue de Courval",
                CapaciteMax = 40,
                ImageUrl = "https://images.unsplash.com/photo-1506703719100-a0f3a48c0f86?auto=format&fit=crop&w=900&q=80",
                Tags = "Sciences,Plein air,Astronomie",
                Latitude = 46.3580,
                Longitude = -72.5760,
                OrganisationId = 2, // Cégep de Trois-Rivières
                MaterielRequis = "Vêtements chauds en couches (soirée fraîche), lampe de poche avec filtre rouge si possible."
            },
            new Activite
            {
                Titre = "Initiation au canot et kayak sur la rivière Saint-Maurice",
                Description = "Sortie nautique sécuritaire encadrée par des moniteurs certifiés. Gilet de sauvetage et pagaies fournis.",
                DateDebut = DateTime.UtcNow.AddDays(17).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(17).Date.AddHours(13),
                Adresse = "Club nautique de la Mauricie, Parc de l'Île Saint-Quentin",
                CapaciteMax = 20,
                ImageUrl = "https://images.unsplash.com/photo-1544551763-46a013bb70d5?auto=format&fit=crop&w=900&q=80",
                Tags = "Sports et loisirs,Plein air,Nautique",
                Latitude = 46.3540,
                Longitude = -72.5200,
                OrganisationId = 4, // Club Plein Air Mauricie
                MaterielRequis = "Maillot de bain ou vêtements synthétiques légers à séchage rapide, serviette et cordon pour lunettes."
            },
            new Activite
            {
                Titre = "Rendez-vous littéraire et poésie au Café Bistro",
                Description = "Micro ouvert, lecture poétique et discussions littéraires animées par des poètes de Trois-Rivières, Capitale de la poésie.",
                DateDebut = DateTime.UtcNow.AddDays(19).Date.AddHours(19),
                DateFin = DateTime.UtcNow.AddDays(19).Date.AddHours(21).AddMinutes(30),
                Adresse = "Café Bistro Le Temps d'une Pinte, 1465 Rue Notre-Dame Centre, Trois-Rivières",
                CapaciteMax = 50,
                ImageUrl = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Poésie,Vie communautaire",
                Latitude = 46.3435,
                Longitude = -72.5405,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Grand pique-nique interculturel et danses traditionnelles",
                Description = "Célébrons la richesse de notre communauté avec des dégustations culinaires du monde, des musiques et des danses traditionnelles.",
                DateDebut = DateTime.UtcNow.AddDays(22).Date.AddHours(11).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(22).Date.AddHours(16),
                Adresse = "Parc Pie-XII, 2400 Rue Saint-Maurice, Trois-Rivières",
                CapaciteMax = 200,
                ImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?auto=format&fit=crop&w=900&q=80",
                Tags = "Vie communautaire,Famille,Diversité",
                Latitude = 46.3650,
                Longitude = -72.5650,
                MaterielRequis = "Couverture de pique-nique ou chaises pliantes, assiettes et ustensiles réutilisables personnels."
            },
            new Activite
            {
                Titre = "FestiVoix de Trois-Rivières - Concert d'ouverture",
                Description = "Grande célébration musicale estivale annuelle au cœur du quartier historique de Trois-Rivières.",
                DateDebut = DateTime.UtcNow.AddMonths(4).Date.AddHours(18),
                DateFin = DateTime.UtcNow.AddMonths(4).Date.AddHours(23),
                Adresse = "Scène du Fleuve, Parc Portuaire, Trois-Rivières",
                CapaciteMax = 500,
                ImageUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=900&q=80",
                Tags = "Festivals et événements,Musique,Culture",
                Latitude = 46.3422,
                Longitude = -72.5375,
                OrganisationId = 3, // FestiVoix de Trois-Rivières
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Fête du patrimoine trifluvien (Activité passée)",
                Description = "Reconstitution historique et visites théâtralisées des rues du Vieux Trois-Rivières.",
                DateDebut = DateTime.UtcNow.AddDays(-15).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(-15).Date.AddHours(16),
                Adresse = "Manoir Boucher de Niverville, 168 Rue Bonaventure, Trois-Rivières",
                CapaciteMax = 80,
                ImageUrl = "https://images.unsplash.com/photo-1569429593410-b498b3fb3387?auto=format&fit=crop&w=900&q=80",
                Tags = "Histoire,Culture,Patrimoine",
                Latitude = 46.3445,
                Longitude = -72.5395,
                MaterielRequis = null
            }
        };

        foreach (var a in activites)
        {
            if (!a.OrganisationId.HasValue)
            {
                a.OrganisationId = 1;
            }
        }

        context.Activites.AddRange(activites);
        context.SaveChanges();

        // 2. Citoyens de test pour la simulation
        var citoyens = new List<Citoyen>
        {
            new Citoyen { Prenom = "Jean", Nom = "Tremblay", Courriel = "jean.tremblay@v3r.net", Telephone = "819-370-1111", DateCreation = DateTime.UtcNow.AddDays(-30) },
            new Citoyen { Prenom = "Marie", Nom = "Gagnon", Courriel = "marie.gagnon@v3r.net", Telephone = "819-370-2222", DateCreation = DateTime.UtcNow.AddDays(-28) },
            new Citoyen { Prenom = "Pierre", Nom = "Roy", Courriel = "pierre.roy@v3r.net", Telephone = "819-370-3333", DateCreation = DateTime.UtcNow.AddDays(-25) },
            new Citoyen { Prenom = "Sophie", Nom = "Côté", Courriel = "sophie.cote@v3r.net", Telephone = "819-370-4444", DateCreation = DateTime.UtcNow.AddDays(-20) },
            new Citoyen { Prenom = "Michel", Nom = "Bouchard", Courriel = "michel.bouchard@v3r.net", Telephone = "819-370-5555", DateCreation = DateTime.UtcNow.AddDays(-18) },
            new Citoyen { Prenom = "Isabelle", Nom = "Gauthier", Courriel = "isabelle.gauthier@v3r.net", Telephone = "819-370-6666", DateCreation = DateTime.UtcNow.AddDays(-15) },
            new Citoyen { Prenom = "Luc", Nom = "Morin", Courriel = "luc.morin@v3r.net", Telephone = "819-370-7777", DateCreation = DateTime.UtcNow.AddDays(-12) },
            new Citoyen { Prenom = "Catherine", Nom = "Lavoie", Courriel = "catherine.lavoie@v3r.net", Telephone = "819-370-8888", DateCreation = DateTime.UtcNow.AddDays(-10) },
            new Citoyen { Prenom = "François", Nom = "Fortin", Courriel = "francois.fortin@v3r.net", Telephone = "819-370-9999", DateCreation = DateTime.UtcNow.AddDays(-8) },
            new Citoyen { Prenom = "Nathalie", Nom = "Ouellet", Courriel = "nathalie.ouellet@v3r.net", Telephone = "819-371-0000", DateCreation = DateTime.UtcNow.AddDays(-6) },
            new Citoyen { Prenom = "Alexandre", Nom = "Pelletier", Courriel = "alexandre.pelletier@v3r.net", Telephone = "819-371-1111", DateCreation = DateTime.UtcNow.AddDays(-4) },
            new Citoyen { Prenom = "Julie", Nom = "Bélanger", Courriel = "julie.belanger@v3r.net", Telephone = "819-371-2222", DateCreation = DateTime.UtcNow.AddDays(-2) }
        };

        context.Citoyens.AddRange(citoyens);
        context.SaveChanges();

        // 3. Inscriptions de test
        var inscriptions = new List<Inscription>
        {
            new Inscription { ActiviteId = activites[0].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee, NombrePlaces = 2, BesoinsParticuliers = "Fauteuil roulant (PMR)", StatutPresence = "Présent" },
            new Inscription { ActiviteId = activites[0].Id, CitoyenId = citoyens[1].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee, NombrePlaces = 1, BesoinsParticuliers = null, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[0].Id, CitoyenId = citoyens[2].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee, NombrePlaces = 3, BesoinsParticuliers = "Accompagné de 2 enfants en bas âge", StatutPresence = "Retard" },
            new Inscription { ActiviteId = activites[1].Id, CitoyenId = citoyens[3].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee, NombrePlaces = 1, BesoinsParticuliers = "Allergie sévère aux piqûres de guêpes", StatutPresence = "Présent" },
            new Inscription { ActiviteId = activites[1].Id, CitoyenId = citoyens[4].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee, NombrePlaces = 2, BesoinsParticuliers = null, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[5].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee, NombrePlaces = 1, BesoinsParticuliers = null, StatutPresence = "Absent" },
            new Inscription { ActiviteId = activites[3].Id, CitoyenId = citoyens[6].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee, NombrePlaces = 1, BesoinsParticuliers = null, StatutPresence = "Présent" },
            new Inscription { ActiviteId = activites[4].Id, CitoyenId = citoyens[7].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee, NombrePlaces = 1, BesoinsParticuliers = null, StatutPresence = "Inscrit" },

            // Activité 7 (Poterie Mauricienne, Capacité = 12) : 12 inscriptions -> EXACTEMENT 0 PLACE RESTANTE (ACTIVITÉ COMPLÈTE) !
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-6), DateExpiration = DateTime.UtcNow.AddDays(-6), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Présent" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[1].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-6), DateExpiration = DateTime.UtcNow.AddDays(-6), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Présent" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[2].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[3].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[4].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[5].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[6].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[7].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[8].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[9].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[10].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[11].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Inscrit" },

            // Activité 16 (Fête du patrimoine passée) : 1 inscription confirmée par Jean Tremblay
            new Inscription { ActiviteId = activites[16].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-15), DateExpiration = DateTime.UtcNow.AddDays(-15), Statut = StatutInscription.Confirmee, NombrePlaces = 1, StatutPresence = "Présent" }
        };

        context.Inscriptions.AddRange(inscriptions);
        context.SaveChanges();

        // 5. Logs Audit initiaux (Section 5 : Traçabilité)
        if (!context.LogsAudit.Any())
        {
            context.LogsAudit.Add(new LogAudit
            {
                Action = "Initialisation Système",
                EntiteConcernee = "Système",
                Details = "Initialisation de la base de données et des activités par défaut de la Ville de Trois-Rivières.",
                DateAction = DateTime.UtcNow,
                Auteur = "Système"
            });
            context.SaveChanges();
        }

        // 6. Suggestions Citoyennes réalistes (Démocratie Participative)
        if (!context.SuggestionsCitoyennes.Any())
        {
            context.SuggestionsCitoyennes.AddRange(new List<SuggestionCitoyenne>
            {
                new SuggestionCitoyenne
                {
                    Titre = "Atelier communautaire de réparation de vélos",
                    Description = "Mise en place d'un atelier participatif avec outils partagés pour apprendre à réparer son vélo avant la saison estivale.",
                    Categorie = "Environnement",
                    Quartier = "Centre-Ville",
                    NombreVotes = 34,
                    DateCreation = DateTime.UtcNow.AddDays(-12),
                    EstApprouvee = true
                },
                new SuggestionCitoyenne
                {
                    Titre = "Grand nettoyage citoyen des berges du Saint-Maurice",
                    Description = "Mobilisation des familles et bénévoles pour ramasser les déchets le long de la promenade fluviale de l'Île Saint-Quentin.",
                    Categorie = "Environnement",
                    Quartier = "Bas-du-Cap",
                    NombreVotes = 52,
                    DateCreation = DateTime.UtcNow.AddDays(-8),
                    EstApprouvee = true
                },
                new SuggestionCitoyenne
                {
                    Titre = "Club de lecture et échange de livres sous les arbres",
                    Description = "Rencontres bimensuelles au parc Pie-XII pour échanger des romans et partager des coups de cœur littéraires.",
                    Categorie = "Culture",
                    Quartier = "Trois-Rivières-Ouest",
                    NombreVotes = 19,
                    DateCreation = DateTime.UtcNow.AddDays(-5),
                    EstApprouvee = true
                },
                new SuggestionCitoyenne
                {
                    Titre = "Initiation au compostage domestique et potagers urbains",
                    Description = "Formation pratique avec démonstration de bacs de compostage et distribution de semences locales.",
                    Categorie = "Développement durable",
                    Quartier = "Sainte-Marthe-du-Cap",
                    NombreVotes = 27,
                    DateCreation = DateTime.UtcNow.AddDays(-3),
                    EstApprouvee = true
                }
            });
            context.SaveChanges();
        }
    }

    /// <summary>
    /// Initialise une base de données avec uniquement le schéma et les comptes administratifs essentiels
    /// Conforme à la consigne de remise Léa (base de données vide).
    /// </summary>
    public static void InitialiserVide(AppDbContext context, bool inclureComptesAdmin = true)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        if (inclureComptesAdmin)
        {
            AssurerOrganisations(context);
            AssurerUtilisateurs(context);
        }
    }

    /// <summary>
    /// Garantit la présence des organisations SaaS multi-locataires (V3R, Cégep, FestiVoix, Plein Air)
    /// </summary>
    public static void AssurerOrganisations(AppDbContext context)
    {
        var orgs = new List<Organisation>
        {
            new Organisation
            {
                Id = 1,
                Nom = "Ville de Trois-Rivières",
                CodeSlug = "v3r",
                Description = "Portail municipal officiel des loisirs et événements de la Ville de Trois-Rivières.",
                LogoUrl = "images/logo-v3r.png",
                CouleurPrimaire = "#1A365D",
                PlanAbonnement = "MunicipalitePro",
                CourrielContact = "engagement@v3r.net",
                EstActif = true
            },
            new Organisation
            {
                Id = 2,
                Nom = "Cégep de Trois-Rivières",
                CodeSlug = "cegep-tr",
                Description = "Activités de la vie étudiante, conférences, sports collégiaux et ateliers du Cégep.",
                LogoUrl = "images/logo-cegep.png",
                CouleurPrimaire = "#005A9C",
                PlanAbonnement = "EducationPro",
                CourrielContact = "activites@cegeptr.qc.ca",
                EstActif = true
            },
            new Organisation
            {
                Id = 3,
                Nom = "FestiVoix de Trois-Rivières",
                CodeSlug = "festivoix",
                Description = "Majeur festival de musique et culture au cœur du quartier historique de Trois-Rivières.",
                LogoUrl = "images/logo-festivoix.png",
                CouleurPrimaire = "#E53E3E",
                PlanAbonnement = "FestivalPro",
                CourrielContact = "benevolat@festivoix.com",
                EstActif = true
            },
            new Organisation
            {
                Id = 4,
                Nom = "Club Plein Air Mauricie",
                CodeSlug = "plein-air",
                Description = "Sorties récréatives, kayak, randonnées pédestres et vélo en Mauricie.",
                LogoUrl = "images/logo-pleinair.png",
                CouleurPrimaire = "#2F855A",
                PlanAbonnement = "Association",
                CourrielContact = "contact@pleinairmauricie.org",
                EstActif = true
            }
        };

        bool modifie = false;
        foreach (var org in orgs)
        {
            var existante = context.Organisations.FirstOrDefault(o => o.Id == org.Id || o.CodeSlug == org.CodeSlug);
            if (existante == null)
            {
                context.Organisations.Add(org);
                modifie = true;
            }
        }

        if (modifie)
        {
            context.SaveChanges();
        }
    }

    /// <summary>
    /// Garantit la présence des 3 comptes administratifs de test : Admin, Gestionnaire, Modérateur
    /// </summary>
    public static void AssurerUtilisateurs(AppDbContext context)
    {
        var passwordHasher = new PasswordHasher<Utilisateur>();
        var comptes = new (string Identifiant, string Role)[]
        {
            ("admin@v3r.net", "Admin"),
            ("gestionnaire@v3r.net", "Gestionnaire"),
            ("moderateur@v3r.net", "Moderateur")
        };

        bool modifie = false;
        foreach (var (identifiant, role) in comptes)
        {
            var existant = context.Utilisateurs.FirstOrDefault(u => u.Identifiant == identifiant);
            if (existant == null)
            {
                var user = new Utilisateur
                {
                    Identifiant = identifiant,
                    Role = role
                };
                user.MotDePasseHash = passwordHasher.HashPassword(user, "Admin123!");
                context.Utilisateurs.Add(user);
                modifie = true;
            }
            else if (existant.Role != role)
            {
                existant.Role = role;
                modifie = true;
            }
        }

        if (modifie)
        {
            context.SaveChanges();
        }
    }

    /// <summary>
    /// Garantit que tous les citoyens disposent d'un mot de passe sécurisé pour leur Espace Citoyen (Défaut démo : Citoyen123!)
    /// </summary>
    public static void AssurerCitoyensMdp(AppDbContext context)
    {
        try
        {
            var passwordHasher = new PasswordHasher<Citoyen>();

            // Compte de démonstration Esdras
            var esdras = context.Citoyens.FirstOrDefault(c => c.Courriel.ToLower() == "esdras.amedjiko@gmail.com");
            if (esdras == null)
            {
                esdras = new Citoyen
                {
                    Prenom = "Esdras",
                    Nom = "Amedjiko",
                    Courriel = "esdras.amedjiko@gmail.com",
                    Telephone = "819-370-9876",
                    DateCreation = DateTime.UtcNow.AddDays(-10)
                };
                esdras.MotDePasseHash = passwordHasher.HashPassword(esdras, "Citoyen123!");
                context.Citoyens.Add(esdras);
            }
            else if (string.IsNullOrEmpty(esdras.MotDePasseHash))
            {
                esdras.MotDePasseHash = passwordHasher.HashPassword(esdras, "Citoyen123!");
            }

            // Tous les autres citoyens existants
            var citoyensSansMdp = context.Citoyens.Where(c => string.IsNullOrEmpty(c.MotDePasseHash)).ToList();
            foreach (var citoyen in citoyensSansMdp)
            {
                citoyen.MotDePasseHash = passwordHasher.HashPassword(citoyen, "Citoyen123!");
            }

            context.SaveChanges();
        }
        catch { }
    }

    /// <summary>
    /// Garantit la présence d'avis citoyens authentiques et anonymisés pour consultation publique (Loi 25)
    /// </summary>
    public static void AssurerAvisCitoyens(AppDbContext context)
    {
        try
        {
            if (!context.LogsAudit.Any(l => l.Action == "Évaluation Postactivité Citoyenne"))
            {
                var activites = context.Activites.Take(5).ToList();
                var maintenant = DateTime.UtcNow;
                var avisExemples = new[]
                {
                    ("Accueil chaleureux, Organisation fluide, Recommandation", 5, "Organisation municipale exemplaire au bord du fleuve. Événement propre, accessible et les animateurs étaient très souriants !"),
                    ("Activité familiale, Ponctualité, Sécurité", 5, "Mes enfants ont adoré leur après-midi. Les consignes étaient claires et le matériel fourni de très haute qualité."),
                    ("Lieu bien aménagé, Accessibilité PMR, Transports", 4, "Très bel aménagement de la Ville de Trois-Rivières. Accès facile en autobus et stationnement sans encombre."),
                    ("Qualité de l'animation, Respect des horaires", 5, "Superbe expérience citoyenne. J'apprécie grandement la transparence et la convivialité de ces rencontres de quartier."),
                    ("Convivialité, Propreté des lieux", 5, "Une magnifique initiative municipale. Le cadre était splendide et l'ambiance formidable.")
                };

                int index = 0;
                foreach (var act in activites)
                {
                    var (criteres, note, comm) = avisExemples[index % avisExemples.Length];
                    context.LogsAudit.Add(new LogAudit
                    {
                        Action = "Évaluation Postactivité Citoyenne",
                        EntiteConcernee = "Activite",
                        EntiteId = act.Id,
                        Details = $"Note: {note}/5 | Critères: {criteres} | Commentaire: {comm}",
                        DateAction = maintenant.AddDays(-(index + 1)),
                        Auteur = "Citoyen (Anonyme)"
                    });
                    index++;
                }

                context.SaveChanges();
            }
        }
        catch { }
    }

    /// <summary>
    /// Crée au besoin la table ParametresFonctionnalites sur une base SQLite existante
    /// et insère les interrupteurs par défaut manquants sans écraser les choix de l'administrateur.
    /// </summary>
    public static void AssurerParametresFonctionnalites(AppDbContext context)
    {
        try
        {
            if (context.Database.IsSqlite())
            {
                context.Database.ExecuteSqlRaw(@"
                    CREATE TABLE IF NOT EXISTS ""ParametresFonctionnalites"" (
                        ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_ParametresFonctionnalites"" PRIMARY KEY AUTOINCREMENT,
                        ""Cle"" TEXT NOT NULL,
                        ""Nom"" TEXT NOT NULL,
                        ""Description"" TEXT NOT NULL DEFAULT '',
                        ""Categorie"" TEXT NOT NULL DEFAULT 'Portail Citoyen',
                        ""IconeCss"" TEXT NOT NULL DEFAULT 'bi-sliders',
                        ""OrdreAffichage"" INTEGER NOT NULL DEFAULT 0,
                        ""EstActive"" INTEGER NOT NULL DEFAULT 1,
                        ""DateMiseAJour"" TEXT NOT NULL
                    );
                    CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ParametresFonctionnalites_Cle"" ON ""ParametresFonctionnalites"" (""Cle"");
                ");
            }

            var existantes = new HashSet<string>(
                context.ParametresFonctionnalites.Select(p => p.Cle).ToList(),
                StringComparer.OrdinalIgnoreCase);

            bool ajouts = false;
            foreach (var item in EngagementCitoyen.Backend.Services.ServiceParametresFonctionnalites.ObtenirCatalogueParDefaut())
            {
                if (!existantes.Contains(item.Cle))
                {
                    context.ParametresFonctionnalites.Add(item);
                    ajouts = true;
                }
            }

            if (ajouts)
            {
                context.SaveChanges();
            }
        }
        catch { }
    }
}

public static class DbInitializer
{
    public static void Initialize(AppDbContext context) => InitialiseurDb.Initialiser(context);
}
