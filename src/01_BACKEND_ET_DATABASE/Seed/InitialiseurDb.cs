using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Identity;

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
            _ = context.Activites.Select(a => new { a.DateHeure, a.Latitude, a.Longitude, a.Lieu, a.ImageRef, a.MaterielRequis }).FirstOrDefault();
            _ = context.Inscriptions.Select(i => new { i.JetonAnnulation }).FirstOrDefault();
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

        // Si les activités complètes de test existent déjà (incluant FestiVoix, une activité complète et l'activité passée), on ne réinsère pas
        if (context.Activites.Count() >= 16 && 
            context.Activites.Any(a => a.Titre.Contains("FestiVoix")) &&
            context.Activites.Any(a => a.Titre.Contains("passée")) &&
            context.Inscriptions.Count() >= 20)
        {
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

        // 1. Activités riches et réalistes pour la Ville de Trois-Rivières et la Mauricie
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
                Adresse = "Bibliothèque Gatien-Lapointe, 520 Rue Cécile, Trois-Rivières",
                CapaciteMax = 35,
                ImageUrl = "https://images.unsplash.com/photo-1521587760476-6c12a4b040da?auto=format&fit=crop&w=900&q=80",
                Tags = "Bibliothèques,Famille,Jeunesse",
                Latitude = 46.3530,
                Longitude = -72.5620,
                MaterielRequis = null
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
                Tags = "Développement économique,Affaires,Conférence",
                Latitude = 46.3440,
                Longitude = -72.5410,
                MaterielRequis = null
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
                Tags = "Festivals et événements,Culture,Grand public",
                Latitude = 46.3421,
                Longitude = -72.5385,
                MaterielRequis = null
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
                Tags = "Sport,Plein air,Nautique",
                Latitude = 46.3550,
                Longitude = -72.5250,
                MaterielRequis = "Maillot de bain ou vêtements de sport séchant rapidement, serviette, crème solaire, souliers d'eau ou vieilles espadrilles (veste de sauvetage fournie sur place)."
            },
            new Activite
            {
                Titre = "Atelier Poterie et Céramique Mauricienne",
                Description = "Création manuelle guidée par une artisane locale : tournage, modelage et glaçage de bols en terre cuite.",
                DateDebut = DateTime.UtcNow.AddDays(32).Date.AddHours(14),
                DateFin = DateTime.UtcNow.AddDays(32).Date.AddHours(17),
                Adresse = "Atelier des Métiers d'Art, 1425 Place de l'Hôtel-de-Ville",
                CapaciteMax = 12,
                ImageUrl = "https://images.unsplash.com/photo-1565193566173-7a0ee3dbe261?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Artisanat,Créativité",
                Latitude = 46.3432,
                Longitude = -72.5429,
                MaterielRequis = "Tablier ou vieux vêtements ne craignant pas l'argile, petite serviette à main."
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
                Tags = "Participation publique,Urbanisme,Vie communautaire",
                Latitude = 46.3432,
                Longitude = -72.5429,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Fête des lumières et concert au Sanctuaire",
                Description = "Illuminations féériques et concert d'orgue et violon au bord de l'eau. Visite guidée nocturne des jardins.",
                DateDebut = DateTime.UtcNow.AddDays(15).Date.AddHours(19).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(15).Date.AddHours(22),
                Adresse = "Sanctuaire Notre-Dame-du-Cap, 626 Rue Notre-Dame Est, Cap-de-la-Madeleine",
                CapaciteMax = 200,
                ImageUrl = "https://images.unsplash.com/photo-1519751138087-5bf79df62d5b?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Festivals et événements,Patrimoine",
                Latitude = 46.3688,
                Longitude = -72.4975,
                MaterielRequis = null
            },
            new Activite
            {
                Titre = "Randonnée historique et contes au Moulin Seigneurial",
                Description = "Parcours pédestre d'interprétation dans la forêt seigneuriale suivi d'une dégustation de pain artisanal cuit au four d'époque.",
                DateDebut = DateTime.UtcNow.AddDays(20).Date.AddHours(13).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(20).Date.AddHours(16).AddMinutes(30),
                Adresse = "Moulin seigneurial, 10500 Chemin Sainte-Marguerite, Pointe-du-Lac",
                CapaciteMax = 45,
                ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Plein air,Vie communautaire",
                Latitude = 46.2890,
                Longitude = -72.6840,
                MaterielRequis = "Souliers ou bottes de marche confortables, chasse-moustiques, bouteille d'eau."
            },
            new Activite
            {
                Titre = "Circuit d'escalade et découverte à la Cité de l'Énergie",
                Description = "Journée aventure famille et ados : tyrolienne panoramique et ateliers interactifs sur les sciences et l'hydroélectricité.",
                DateDebut = DateTime.UtcNow.AddDays(22).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(22).Date.AddHours(16),
                Adresse = "Cité de l'Énergie, 1000 Avenue de la Cité de l'Énergie, Shawinigan",
                CapaciteMax = 60,
                ImageUrl = "https://images.unsplash.com/photo-1522163182402-834f871fd851?auto=format&fit=crop&w=900&q=80",
                Tags = "Sport,Famille,Développement économique",
                Latitude = 46.5380,
                Longitude = -72.7530,
                MaterielRequis = "Chaussures de sport fermées (espadrilles obligatoires pour l'escalade), vêtements souples et confortables."
            },
            new Activite
            {
                Titre = "Safari photo et observation de la faune boréale",
                Description = "Excursion guidée par un naturaliste au cœur de la forêt laurentienne : observation des oiseaux migrateurs et du castor.",
                DateDebut = DateTime.UtcNow.AddDays(30).Date.AddHours(8).AddMinutes(30),
                DateFin = DateTime.UtcNow.AddDays(30).Date.AddHours(14),
                Adresse = "Parc national de la Mauricie, Secteur Saint-Jean-des-Piles",
                CapaciteMax = 30,
                ImageUrl = "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?auto=format&fit=crop&w=900&q=80",
                Tags = "Environnement,Plein air,Faune",
                Latitude = 46.7450,
                Longitude = -72.7750,
                MaterielRequis = "Appareil photo ou téléphone intelligent, jumelles d'observation (optionnel), bottes de randonnée, imperméable et collation légère."
            },
            new Activite
            {
                Titre = "Défilé de Noël et Féerie hivernale",
                Description = "Grande célébration hivernale annuelle illuminant le centre-ville historique de Trois-Rivières. Chants traditionnels, chars allégoriques et chocolat chaud offert aux familles.",
                DateDebut = DateTime.UtcNow.AddDays(75).Date.AddHours(18),
                DateFin = DateTime.UtcNow.AddDays(75).Date.AddHours(21).AddMinutes(30),
                Adresse = "Rue des Forges et Place Royale, Centre-ville de Trois-Rivières",
                CapaciteMax = 500,
                ImageUrl = "https://images.unsplash.com/photo-1543589077-47d81606c1bf?auto=format&fit=crop&w=900&q=80",
                Tags = "Festivals et événements,Famille,Culture,Populaire",
                Latitude = 46.3425,
                Longitude = -72.5410,
                MaterielRequis = "Habits chauds d'hiver (mitaines, tuque, bottes chaudes)."
            },
            new Activite
            {
                Titre = "Grand Prix de Trois-Rivières (GP3R) - Bénévolat & Accès citoyen",
                Description = "Événement sportif et festivalier d'envergure internationale tenu chaque année. Pré-inscription citoyenne aux équipes d'accueil et d'animation communautaire.",
                DateDebut = DateTime.UtcNow.AddDays(300).Date.AddHours(9),
                DateFin = DateTime.UtcNow.AddDays(300).Date.AddHours(18),
                Adresse = "Circuit de Trois-Rivières, 1740 Boulevard du Carmel, Trois-Rivières",
                CapaciteMax = 250,
                ImageUrl = "https://images.unsplash.com/photo-1568605117036-5fe5e7bab0b7?auto=format&fit=crop&w=900&q=80",
                Tags = "Sport,Festivals et événements,Vie communautaire,Populaire",
                Latitude = 46.3505,
                Longitude = -72.5650,
                MaterielRequis = "Protection auditive (bouchons ou casque anti-bruit recommandés), casquette, crème solaire et bouteille d'eau."
            },
            new Activite
            {
                Titre = "FestiVoix de Trois-Rivières (Événement annuel majeur)",
                Description = "Le grand festival de musique annuel au cœur du quartier historique et au bord du fleuve. Plus de 100 spectacles d'artistes québécois et internationaux sur 9 jours.",
                DateDebut = DateTime.UtcNow.AddDays(260).Date.AddHours(17),
                DateFin = DateTime.UtcNow.AddDays(260).Date.AddHours(23).AddMinutes(30),
                Adresse = "Parc Portuaire et Scène du Fleuve, Trois-Rivières",
                CapaciteMax = 800,
                ImageUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=900&q=80",
                Tags = "Festivals et événements,Culture,Musique,Populaire",
                Latitude = 46.3421,
                Longitude = -72.5385,
                MaterielRequis = "Passeport ou bracelet du festival, gourde d'eau réutilisable vide."
            },
            new Activite
            {
                Titre = "Festival International de la Poésie (FIPTR - Événement annuel)",
                Description = "Rassemblement annuel prestigieux réunissant des dizaines de poètes du monde entier à Trois-Rivières, Capitale de la poésie. Lectures, fresques poétiques et ateliers.",
                DateDebut = DateTime.UtcNow.AddDays(350).Date.AddHours(13),
                DateFin = DateTime.UtcNow.AddDays(350).Date.AddHours(18),
                Adresse = "Maison de la Poésie, 1425 Place de l'Hôtel-de-Ville, Trois-Rivières",
                CapaciteMax = 120,
                ImageUrl = "https://images.unsplash.com/photo-1455390582262-044cdead277a?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Festivals et événements,Vie communautaire,Populaire",
                Latitude = 46.3432,
                Longitude = -72.5429,
                MaterielRequis = "Carnet de notes ou recueil de poésie personnel si désiré."
            },
            new Activite
            {
                Titre = "Fête du patrimoine et découverte historique (Activité passée)",
                Description = "Visite historique des monuments du Vieux Trois-Rivières avec guides costumés. Événement terminé.",
                DateDebut = DateTime.UtcNow.AddDays(-14).Date.AddHours(10),
                DateFin = DateTime.UtcNow.AddDays(-14).Date.AddHours(16),
                Adresse = "Manoir Boucher de Niverville, 168 Rue Bonaventure, Trois-Rivières",
                CapaciteMax = 50,
                ImageUrl = "https://images.unsplash.com/photo-1448375240586-882707db888b?auto=format&fit=crop&w=900&q=80",
                Tags = "Culture,Patrimoine,Histoire",
                Latitude = 46.3440,
                Longitude = -72.5390,
                MaterielRequis = null
            }
        };

        context.Activites.AddRange(activites);
        context.SaveChanges();

        // 2. Citoyens de test (Mauricie)
        var citoyens = new List<Citoyen>
        {
            new Citoyen { Prenom = "Jean", Nom = "Tremblay", Courriel = "jean.tremblay@email.ca", Telephone = "819-370-1122", DateCreation = DateTime.UtcNow.AddMonths(-2) },
            new Citoyen { Prenom = "Sophie", Nom = "Roy", Courriel = "sophie.roy@email.ca", Telephone = "819-375-4433", DateCreation = DateTime.UtcNow.AddMonths(-1) },
            new Citoyen { Prenom = "Marc", Nom = "Gagnon", Courriel = "marc.gagnon@email.ca", Telephone = "819-691-8899", DateCreation = DateTime.UtcNow.AddDays(-15) },
            new Citoyen { Prenom = "Camille", Nom = "Bouchard", Courriel = "camille.bouchard@email.ca", Telephone = "819-244-5566", DateCreation = DateTime.UtcNow.AddDays(-5) },
            new Citoyen { Prenom = "Alexandre", Nom = "Dumas", Courriel = "alexandre.dumas@email.ca", Telephone = "819-374-1001", DateCreation = DateTime.UtcNow.AddDays(-4) },
            new Citoyen { Prenom = "Émilie", Nom = "Lemay", Courriel = "emilie.lemay@email.ca", Telephone = "819-374-1002", DateCreation = DateTime.UtcNow.AddDays(-4) },
            new Citoyen { Prenom = "David", Nom = "Caron", Courriel = "david.caron@email.ca", Telephone = "819-374-1003", DateCreation = DateTime.UtcNow.AddDays(-3) },
            new Citoyen { Prenom = "Mélissa", Nom = "Plante", Courriel = "melissa.plante@email.ca", Telephone = "819-374-1004", DateCreation = DateTime.UtcNow.AddDays(-3) },
            new Citoyen { Prenom = "Patrick", Nom = "Bélanger", Courriel = "patrick.belanger@email.ca", Telephone = "819-374-1005", DateCreation = DateTime.UtcNow.AddDays(-2) },
            new Citoyen { Prenom = "Julie", Nom = "Lavoie", Courriel = "julie.lavoie@email.ca", Telephone = "819-374-1006", DateCreation = DateTime.UtcNow.AddDays(-2) },
            new Citoyen { Prenom = "Antoine", Nom = "Fortin", Courriel = "antoine.fortin@email.ca", Telephone = "819-374-1007", DateCreation = DateTime.UtcNow.AddDays(-1) },
            new Citoyen { Prenom = "Valérie", Nom = "Morin", Courriel = "valerie.morin@email.ca", Telephone = "819-374-1008", DateCreation = DateTime.UtcNow.AddDays(-1) }
        };

        context.Citoyens.AddRange(citoyens);
        context.SaveChanges();

        // 3. Inscriptions de démonstration
        var inscriptions = new List<Inscription>
        {
            // Activité 0 : 2 inscriptions (148 places restantes / 150)
            new Inscription { ActiviteId = activites[0].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[0].Id, CitoyenId = citoyens[1].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee },

            // Activité 1 : 1 inscription (39 places restantes / 40)
            new Inscription { ActiviteId = activites[1].Id, CitoyenId = citoyens[2].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee },

            // Activité 2 (Poterie, Capacité = 10) : 9 inscriptions -> EXACTEMENT 1 PLACE RESTANTE (1 / 10) !
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[3].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[4].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[5].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[6].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[7].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[8].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[9].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[10].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[2].Id, CitoyenId = citoyens[11].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee },

            // Activité 7 (Poterie Mauricienne, Capacité = 12) : 12 inscriptions -> EXACTEMENT 0 PLACE RESTANTE (ACTIVITÉ COMPLÈTE) !
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-6), DateExpiration = DateTime.UtcNow.AddDays(-6), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[1].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-6), DateExpiration = DateTime.UtcNow.AddDays(-6), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[2].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[3].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-5), DateExpiration = DateTime.UtcNow.AddDays(-5), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[4].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[5].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-4), DateExpiration = DateTime.UtcNow.AddDays(-4), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[6].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[7].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-3), DateExpiration = DateTime.UtcNow.AddDays(-3), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[8].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[9].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-2), DateExpiration = DateTime.UtcNow.AddDays(-2), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[10].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee },
            new Inscription { ActiviteId = activites[7].Id, CitoyenId = citoyens[11].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-1), DateExpiration = DateTime.UtcNow.AddDays(-1), Statut = StatutInscription.Confirmee },

            // Activité 16 (Fête du patrimoine passée) : 1 inscription confirmée par Jean Tremblay (Cas 2 : citoyen ayant participé dans le passé)
            new Inscription { ActiviteId = activites[16].Id, CitoyenId = citoyens[0].Id, ReservationToken = Guid.NewGuid().ToString("N"), DateInscription = DateTime.UtcNow.AddDays(-15), DateExpiration = DateTime.UtcNow.AddDays(-15), Statut = StatutInscription.Confirmee }
        };

        context.Inscriptions.AddRange(inscriptions);
        context.SaveChanges();

        // 4. Utilisateurs de test (Section 4 : Gestionnaires Admin)
        if (!context.Utilisateurs.Any())
        {
            var admin = new Utilisateur
            {
                Identifiant = "gestionnaire@v3r.net",
                Role = "Gestionnaire"
            };

            var passwordHasher = new PasswordHasher<Utilisateur>();

            admin.MotDePasseHash =
                passwordHasher.HashPassword(admin, "Admin123!");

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
