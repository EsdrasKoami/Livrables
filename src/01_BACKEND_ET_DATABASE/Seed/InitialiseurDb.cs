using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Backend.Seed;

public static class InitialiseurDb
{
    public static void Initialiser(AppDbContext context)
    {
        // Auto-réparation du schéma SQLite : garantit que les colonnes DateHeure, Lieu, ImageRef existent
        try
        {
            context.Database.EnsureCreated();
            _ = context.Activites.Select(a => a.DateHeure).FirstOrDefault();
        }
        catch
        {
            // Si un ancien fichier .db avec un schéma obsolète était présent, le réinitialiser proprement
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        // Si des activités existent déjà, on ne réinsère pas
        if (context.Activites.Any())
        {
            return;
        }

        // 1. Activités riches et réalistes pour la Ville de Trois-Rivières
        var activites = new List<Activite>
        {
            new Activite
            {
                Titre = "Soirée estivale en musique au bord du fleuve",
                Description = "Spectacle musical au coucher du soleil avec des artistes de la scène trifluvienne. Ambiance conviviale, food trucks locaux et terrasses ouvertes.",
                DateDebut = DateTime.UtcNow.AddDays(7).Date.AddHours(19),
                DateFin = DateTime.UtcNow.AddDays(7).Date.AddHours(22).AddMinutes(30),
                Adresse = "Amphithéâtre Cogeco, 100 Avenue des Draveurs, Trois-Rivières",
                CapaciteMax = 150,
                ImageUrl = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Festivals et événements,Musique"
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
                Tags = "Environnement,Vie communautaire,Écologie"
            },
            new Activite
            {
                Titre = "Club de lecture et heure du conte pour familles",
                Description = "Découvertes littéraires animées pour les 4 à 10 ans et leurs parents. Rencontre avec des auteurs jeunesse de la Mauricie.",
                DateDebut = DateTime.UtcNow.AddDays(14).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(14).Date.AddHours(12),
                Adresse = "Bibliothèque Gatien-Lapointe, 520 Rue Cécile, Trois-Rivières",
                CapaciteMax = 35,
                ImageUrl = "https://images.unsplash.com/photo-1521587760476-6c12a4b040da?auto=format&fit=crop&w=900&q=80",
                Tags = "Bibliothèques,Famille,Jeunesse"
            },
            new Activite
            {
                Titre = "Midi-conférence Innovation et Gens d'affaires",
                Description = "Panel sur la transition verte des PME trifluviennes et opportunités de maillage d'affaires au District 55.",
                DateDebut = DateTime.UtcNow.AddDays(18).Date.AddHours(11).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(18).Date.AddHours(14),
                Adresse = "Centre d'événements, 1620 Rue Notre-Dame Centre, Trois-Rivières",
                CapaciteMax = 80,
                ImageUrl = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?auto=format&fit=crop&w=900&q=80",
                Tags = "Développement économique,Affaires,Conférence"
            },
            new Activite
            {
                Titre = "Grand Festival Sonore Trifluvien",
                Description = "Trois scènes extérieures en plein cœur du quartier historique. Concerts pop-rock, jazz et musiques du monde.",
                DateDebut = DateTime.UtcNow.AddDays(25).Date.AddHours(17),
                DateFin = DateTime.UtcNow.AddDays(25).Date.AddHours(23),
                Adresse = "Parc Portuaire, Rue du Fleuve, Trois-Rivières",
                CapaciteMax = 300,
                ImageUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=900&q=80",
                Tags = "Festivals et événements,Culture,Grand public"
            },
            new Activite
            {
                Titre = "Initiation au Kayak et Planche à Pagaie",
                Description = "Découvrez la rivière Saint-Maurice lors d'un circuit encadré par des moniteurs certifiés. Matériel et gilets de sauvetage inclus.",
                DateDebut = DateTime.UtcNow.AddDays(28).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(28).Date.AddHours(13),
                Adresse = "Île Saint-Quentin, Trois-Rivières",
                CapaciteMax = 25,
                ImageUrl = "https://images.unsplash.com/photo-1544551763-46a013bb70d5?auto=format&fit=crop&w=900&q=80",
                Tags = "Sport,Plein air,Nautique"
            },
            new Activite
            {
                Titre = "Atelier Poterie et Céramique Mauricienne",
                Description = "Création manuelle guidée par une artisane locale : tournage, modelage et glaçage de bols en terre cuite.",
                DateDebut = DateTime.UtcNow.AddDays(32).Date.AddHours(14),
                DateFin = DateTime.UtcNow.AddDays(32).Date.AddHours(17),
                Adresse = "Atelier des Métiers d'Art, 1425 Place de l'Hôtel-de-Ville",
                CapaciteMax = 15,
                ImageUrl = "https://images.unsplash.com/photo-1565193566173-7a0ee3dbe261?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Artisanat,Créativité"
            },
            new Activite
            {
                Titre = "Consultation Citoyenne : Le Cœur Urbain de Demain",
                Description = "Venez partager vos idées pour l'aménagement des pistes cyclables, des îlots de fraîcheur et des espaces piétons.",
                DateDebut = DateTime.UtcNow.AddDays(35).Date.AddHours(18).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(35).Date.AddHours(21),
                Adresse = "Salle du Conseil, Hôtel de Ville, Trois-Rivières",
                CapaciteMax = 100,
                ImageUrl = "https://images.unsplash.com/photo-1517048676732-d65bc937f952?auto=format&fit=crop&w=900&q=80",
                Tags = "Démocratie citoyenne,Urbanisme,Participation"
            }
        };

        context.Activites.AddRange(activites);
        context.SaveChanges();

        // 2. Citoyens de test (Mauricie)
        var citoyens = new List<Citoyen>
        {
            new Citoyen
            {
                Prenom = "Jean",
                Nom = "Tremblay",
                Courriel = "jean.tremblay@email.ca",
                Telephone = "819-370-1122",
                DateCreation = DateTime.UtcNow.AddMonths(-2)
            },
            new Citoyen
            {
                Prenom = "Sophie",
                Nom = "Roy",
                Courriel = "sophie.roy@email.ca",
                Telephone = "819-375-4433",
                DateCreation = DateTime.UtcNow.AddMonths(-1)
            },
            new Citoyen
            {
                Prenom = "Marc",
                Nom = "Gagnon",
                Courriel = "marc.gagnon@email.ca",
                Telephone = "819-691-8899",
                DateCreation = DateTime.UtcNow.AddDays(-15)
            },
            new Citoyen
            {
                Prenom = "Camille",
                Nom = "Bouchard",
                Courriel = "camille.bouchard@email.ca",
                Telephone = "819-244-5566",
                DateCreation = DateTime.UtcNow.AddDays(-5)
            }
        };

        context.Citoyens.AddRange(citoyens);
        context.SaveChanges();

        // 3. Inscriptions de démonstration
        var inscriptions = new List<Inscription>
        {
            new Inscription
            {
                ActiviteId = activites[0].Id,
                CitoyenId = citoyens[0].Id,
                ReservationToken = Guid.NewGuid().ToString("N"),
                DateInscription = DateTime.UtcNow.AddDays(-3),
                DateExpiration = DateTime.UtcNow.AddDays(-3),
                Statut = StatutInscription.Confirmee
            },
            new Inscription
            {
                ActiviteId = activites[0].Id,
                CitoyenId = citoyens[1].Id,
                ReservationToken = Guid.NewGuid().ToString("N"),
                DateInscription = DateTime.UtcNow.AddDays(-2),
                DateExpiration = DateTime.UtcNow.AddDays(-2),
                Statut = StatutInscription.Confirmee
            },
            new Inscription
            {
                ActiviteId = activites[1].Id,
                CitoyenId = citoyens[2].Id,
                ReservationToken = Guid.NewGuid().ToString("N"),
                DateInscription = DateTime.UtcNow.AddDays(-1),
                DateExpiration = DateTime.UtcNow.AddDays(-1),
                Statut = StatutInscription.Confirmee
            },
            new Inscription
            {
                ActiviteId = activites[2].Id,
                CitoyenId = citoyens[3].Id,
                ReservationToken = Guid.NewGuid().ToString("N"),
                DateInscription = DateTime.UtcNow,
                DateExpiration = DateTime.UtcNow,
                Statut = StatutInscription.Confirmee
            }
        };

        context.Inscriptions.AddRange(inscriptions);
        context.SaveChanges();

        // 4. Utilisateurs de test (Section 4 : Gestionnaires Admin)
        if (!context.Utilisateurs.Any())
        {
            var admin = new Utilisateur
            {
                Identifiant = "gestionnaire@v3r.net",
                MotDePasseHash = "AQAAAAEAACcQAAAAEJ...", // Hash simulé pour les tests
                Role = "Gestionnaire"
            };
            context.Utilisateurs.Add(admin);
            context.SaveChanges();
        }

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
    }
}

public static class DbInitializer
{
    public static void Initialize(AppDbContext context) => InitialiseurDb.Initialiser(context);
}
