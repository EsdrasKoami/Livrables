using System;
using System.Collections.Generic;
using System.Globalization;

namespace EngagementCitoyen.Web.Models;

public static class TraductionActiviteHelper
{
    private static readonly Dictionary<string, string> TitresEn = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Soirée estivale en musique au bord du fleuve", "Summer Music Night by the River" },
        { "Grande corvée citoyenne au Parc Laviolette", "Great Community Cleanup at Laviolette Park" },
        { "Atelier d'initiation à la poterie et céramique", "Introduction to Pottery and Ceramics Workshop" },
        { "Club de lecture et heure du conte pour familles", "Book Club and Family Storytime" },
        { "Midi-conférence Innovation et Gens d'affaires", "Innovation and Business Lunch Conference" },
        { "Grand Festival Sonore Trifluvien", "Grand Trifluvian Sound Festival" },
        { "Initiation au Kayak et Planche à Pagaie", "Introduction to Kayaking and Paddleboarding" },
        { "Atelier Poterie et Céramique Mauricienne", "Mauricie Pottery and Ceramic Workshop" },
        { "Consultation Citoyenne : Le Cœur Urbain de Demain", "Citizen Consultation: Tomorrow's Urban Heart" },
        { "Fête des lumières et concert au Sanctuaire", "Festival of Lights and Concert at the Shrine" },
        { "Randonnée historique et contes au Moulin Seigneurial", "Historical Hike and Tales at the Seigneurial Mill" },
        { "Circuit d'escalade et découverte à la Cité de l'Énergie", "Climbing Circuit and Discovery at Cité de l'Énergie" },
        { "Safari photo et observation de la faune boréale", "Photo Safari and Boreal Wildlife Watching" },
        { "Défilé de Noël et Féerie hivernale (Événement annuel)", "Christmas Parade and Winter Wonderland (Annual Event)" },
        { "Grand Prix de Trois-Rivières (GP3R) - Bénévolat & Accès citoyen", "Grand Prix de Trois-Rivières (GP3R) - Volunteering & Citizen Access" },
        { "FestiVoix de Trois-Rivières (Événement annuel majeur)", "FestiVoix de Trois-Rivières (Major Annual Event)" },
        { "Festival International de la Poésie (FIPTR - Événement annuel)", "International Poetry Festival (FIPTR - Annual Event)" },
        { "Fête du patrimoine et découverte historique (Activité passée)", "Heritage Celebration and Historical Discovery (Past Activity)" }
    };

    private static readonly Dictionary<string, string> DescriptionsEn = new(StringComparer.OrdinalIgnoreCase)
    {
        {
            "Spectacle musical au coucher du soleil avec des artistes de la scène trifluvienne. Ambiance conviviale, food trucks locaux et terrasses ouvertes.",
            "Sunset musical performance featuring artists from the Trois-Rivières local scene. Friendly atmosphere, local food trucks, and open terraces."
        },
        {
            "Nettoyage écologique des berges du Saint-Laurent et atelier de sensibilisation à la biodiversité fluviale. Gants et collations fournis.",
            "Ecological cleanup of the Saint Lawrence riverbanks and fluvial biodiversity workshop. Gloves and snacks provided."
        },
        {
            "Atelier pratique de tournage et façonnage de l'argile animé par les maîtres céramistes du Centre culturel Pauline-Julien. Places très limitées pour un apprentissage personnalisé.",
            "Hands-on pottery throwing and clay sculpting workshop led by master ceramicists from the Pauline-Julien Cultural Centre. Very limited spots for personalized learning."
        },
        {
            "Découvertes littéraires animées pour les 4 à 10 ans et leurs parents. Rencontre avec des auteurs jeunesse de la Mauricie.",
            "Interactive literary discoveries for ages 4 to 10 and their parents. Meet children's book authors from the Mauricie region."
        },
        {
            "Panel sur la transition verte des PME trifluviennes et opportunités de maillage d'affaires au District 55.",
            "Panel on the green transition for local SMEs and business networking opportunities at District 55."
        },
        {
            "Trois scènes extérieures en plein cœur du quartier historique. Concerts pop-rock, jazz et musiques du monde.",
            "Three outdoor stages in the heart of the historic district. Pop-rock, jazz, and world music concerts."
        },
        {
            "Découvrez la rivière Saint-Maurice lors d'un circuit encadré par des moniteurs certifiés. Matériel et gilets de sauvetage inclus.",
            "Discover the Saint-Maurice River on a guided excursion supervised by certified instructors. Equipment and life jackets included."
        },
        {
            "Création manuelle guidée par une artisane locale : tournage, modelage et glaçage de bols en terre cuite.",
            "Hands-on crafting guided by a local artisan: throwing, modeling, and glazing terracotta bowls."
        },
        {
            "Venez partager vos idées pour l'aménagement des pistes cyclables, des îlots de fraîcheur et des espaces piétons.",
            "Share your ideas for bike paths, cool urban spaces, and pedestrian areas in downtown Trois-Rivières."
        },
        {
            "Illuminations féériques et concert d'orgue et violon au bord de l'eau. Visite guidée nocturne des jardins.",
            "Magical light illuminations and organ & violin concert by the water. Guided nighttime tour of the historic gardens."
        },
        {
            "Parcours pédestre d'interprétation dans la forêt seigneuriale suivi d'une dégustation de pain artisanal cuit au four d'époque.",
            "Guided interpretive trail walk in the seigneurial forest followed by artisan bread tasting baked in a period wood oven."
        },
        {
            "Journée aventure famille et ados : tyrolienne panoramique et ateliers interactifs sur les sciences et l'hydroélectricité.",
            "Family and teen adventure day: panoramic zipline and interactive workshops on science and hydroelectricity."
        },
        {
            "Excursion guidée par un naturaliste au cœur de la forêt laurentienne : observation des oiseaux migrateurs et du castor.",
            "Guided naturalist excursion in the heart of the Laurentian forest: migratory birds and beaver watching."
        },
        {
            "Grande célébration hivernale annuelle illuminant le centre-ville historique de Trois-Rivières. Chants traditionnels, chars allégoriques et chocolat chaud offert aux familles.",
            "Annual winter celebration illuminating downtown Trois-Rivières. Traditional carols, illuminated floats, and hot chocolate for families."
        },
        {
            "Événement sportif et festivalier d'envergure internationale tenu chaque année. Pré-inscription citoyenne aux équipes d'accueil et d'animation communautaire.",
            "Major international motorsport and festival event held annually. Early citizen registration for welcoming and community host teams."
        },
        {
            "Le grand festival de musique annuel au cœur du quartier historique et au bord du fleuve. Plus de 100 spectacles d'artistes québécois et internationaux sur 9 jours.",
            "Major annual music festival in the heart of the historic district by the river. Over 100 shows by Quebec and international artists across 9 days."
        },
        {
            "Rassemblement annuel prestigieux réunissant des dizaines de poètes du monde entier à Trois-Rivières, Capitale de la poésie. Lectures, fresques poétiques et ateliers.",
            "Prestigious annual gathering bringing dozens of poets worldwide to Trois-Rivières, Poetry Capital. Poetry readings, murals, and workshops."
        },
        {
            "Visite historique des monuments du Vieux Trois-Rivières avec guides costumés. Événement terminé.",
            "Historical tour of Old Trois-Rivières monuments with costumed guides. Event concluded."
        }
    };

    private static readonly Dictionary<string, string> TagsEn = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Bibliothèques", "Libraries" },
        { "Culture", "Culture" },
        { "Développement économique", "Economic Development" },
        { "Environnement", "Environment" },
        { "Famille", "Family" },
        { "Festivals et événements", "Festivals & Events" },
        { "Participation publique", "Public Participation" },
        { "Sport", "Sports" },
        { "Vie communautaire", "Community Life" },
        { "Tous", "All" },
        { "Musique", "Music" },
        { "Écologie", "Ecology" },
        { "Artisanat", "Crafts" },
        { "Atelier pratique", "Workshop" },
        { "Jeunesse", "Youth" },
        { "Affaires", "Business" },
        { "Conférence", "Conference" },
        { "Grand public", "General Public" },
        { "Plein air", "Outdoors" },
        { "Nautique", "Water Sports" },
        { "Créativité", "Creativity" },
        { "Urbanisme", "Urban Planning" },
        { "Patrimoine", "Heritage" },
        { "Histoire", "History" },
        { "Faune", "Wildlife" },
        { "Populaire", "Popular" }
    };

    private static readonly Dictionary<string, string> MaterielEn = new(StringComparer.OrdinalIgnoreCase)
    {
        {
            "Bottes de travail ou chaussures fermées tout-terrain, gants de travail robustes, bouteille d'eau réutilisable et vêtements adaptés à la météo.",
            "Work boots or closed all-terrain shoes, sturdy work gloves, reusable water bottle, and weather-appropriate clothing."
        },
        {
            "Tablier ou vêtements confortables pouvant être tachés par l'argile, serviette à mains personnelle.",
            "Apron or comfortable clothes that can get clay stains, personal hand towel."
        },
        {
            "Tablier ou vieux vêtements ne craignant pas l'argile, petite serviette à main.",
            "Apron or old clothes that can get dirty, small hand towel."
        },
        {
            "Maillot de bain ou vêtements de sport séchant rapidement, serviette, crème solaire, souliers d'eau ou vieilles espadrilles (veste de sauvetage fournie sur place).",
            "Swimsuit or quick-drying sportswear, towel, sunscreen, water shoes or old sneakers (life jacket provided on site)."
        },
        {
            "Souliers ou bottes de marche confortables, chasse-moustiques, bouteille d'eau.",
            "Comfortable walking shoes or boots, bug spray, water bottle."
        },
        {
            "Chaussures de sport fermées (espadrilles obligatoires pour l'escalade), vêtements souples et confortables.",
            "Closed athletic shoes (sneakers required for climbing), flexible and comfortable clothing."
        },
        {
            "Appareil photo ou téléphone intelligent, jumelles d'observation (optionnel), bottes de randonnée, imperméable et collation légère.",
            "Camera or smartphone, binoculars (optional), hiking boots, raincoat, and light snacks."
        },
        {
            "Habits chauds d'hiver (mitaines, tuque, bottes chaudes).",
            "Warm winter clothes (mittens, winter hat, warm boots)."
        },
        {
            "Protection auditive (bouchons ou casque anti-bruit recommandés), casquette, crème solaire et bouteille d'eau.",
            "Ear protection (earplugs or earmuffs recommended), cap, sunscreen, and water bottle."
        },
        {
            "Passeport ou bracelet du festival, gourde d'eau réutilisable vide.",
            "Festival pass or wristband, empty reusable water bottle."
        },
        {
            "Carnet de notes ou recueil de poésie personnel si désiré.",
            "Notebook or personal poetry collection if desired."
        }
    };

    private static readonly Dictionary<string, string> TitresCourtsFr = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Consultation Citoyenne : Le Cœur Urbain de Demain", "Consultation Citoyenne" },
        { "Fête des lumières et concert au Sanctuaire", "Fête des lumières au Sanctuaire" },
        { "Safari photo et observation de la faune boréale", "Safari photo faune boréale" },
        { "Randonnée historique et contes au Moulin Seigneurial", "Randonnée au Moulin Seigneurial" },
        { "Circuit d'escalade et découverte à la Cité de l'Énergie", "Escalade à la Cité de l'Énergie" },
        { "Grand Prix de Trois-Rivières (GP3R) - Bénévolat & Accès citoyen", "Grand Prix de Trois-Rivières" },
        { "FestiVoix de Trois-Rivières (Événement annuel majeur)", "FestiVoix de Trois-Rivières" },
        { "Festival International de la Poésie (FIPTR - Événement annuel)", "Festival de la Poésie" },
        { "Fête du patrimoine et découverte historique (Activité passée)", "Fête du patrimoine" },
        { "Soirée estivale en musique au bord du fleuve", "Soirée estivale au fleuve" },
        { "Grande corvée citoyenne au Parc Laviolette", "Grande corvée au Parc" },
        { "Atelier d'initiation à la poterie et céramique", "Atelier poterie et céramique" },
        { "Club de lecture et heure du conte pour familles", "Club de lecture pour familles" },
        { "Midi-conférence Innovation et Gens d'affaires", "Midi-conférence Innovation" },
        { "Initiation au Kayak et Planche à Pagaie", "Kayak et Planche à Pagaie" },
        { "Atelier Poterie et Céramique Mauricienne", "Atelier Poterie Mauricienne" },
        { "Défilé de Noël et Féerie hivernale", "Défilé de Noël et Féerie" }
    };

    private static readonly Dictionary<string, string> TitresCourtsEn = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Citizen Consultation: Tomorrow's Urban Heart", "Citizen Consultation" },
        { "Festival of Lights and Concert at the Shrine", "Festival of Lights at Shrine" },
        { "Photo Safari and Boreal Wildlife Watching", "Boreal Photo Safari" },
        { "Historical Hike and Tales at the Seigneurial Mill", "Hike at Seigneurial Mill" },
        { "Climbing Circuit and Discovery at Cité de l'Énergie", "Climbing at Cité de l'Énergie" },
        { "Grand Prix de Trois-Rivières (GP3R) - Volunteering & Citizen Access", "Grand Prix de Trois-Rivières" },
        { "FestiVoix de Trois-Rivières (Major Annual Event)", "FestiVoix de Trois-Rivières" },
        { "International Poetry Festival (FIPTR - Annual Event)", "International Poetry Festival" },
        { "Heritage Celebration and Historical Discovery (Past Activity)", "Heritage Celebration" },
        { "Summer Music Night by the River", "Summer Music Night" },
        { "Great Community Cleanup at Laviolette Park", "Cleanup at Laviolette Park" },
        { "Introduction to Pottery and Ceramics Workshop", "Pottery & Ceramics Workshop" },
        { "Book Club and Family Storytime", "Family Book Club" },
        { "Innovation and Business Lunch Conference", "Innovation Lunch Conference" },
        { "Introduction to Kayaking and Paddleboarding", "Kayaking & Paddleboarding" },
        { "Mauricie Pottery and Ceramic Workshop", "Mauricie Pottery Workshop" },
        { "Christmas Parade and Winter Wonderland (Annual Event)", "Christmas Parade & Wonderland" }
    };

    public static string TraduireTitreCourt(string titreFr, bool estAnglais)
    {
        if (string.IsNullOrWhiteSpace(titreFr)) return string.Empty;

        var titreTraduit = TraduireTitre(titreFr, estAnglais);

        var dict = estAnglais ? TitresCourtsEn : TitresCourtsFr;
        if (dict.TryGetValue(titreTraduit.Trim(), out var court))
            return court;

        foreach (var kvp in dict)
        {
            if (titreTraduit.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }

        // Règle générique : simplifier si contient ":" ou " - " ou parenthèses
        if (titreTraduit.Contains(" : "))
        {
            return titreTraduit.Split(" : ")[0].Trim();
        }
        if (titreTraduit.Contains(" - "))
        {
            return titreTraduit.Split(" - ")[0].Trim();
        }
        if (titreTraduit.Contains('('))
        {
            var sansParen = System.Text.RegularExpressions.Regex.Replace(titreTraduit, @"\s*\([^)]*\)", "").Trim();
            if (!string.IsNullOrWhiteSpace(sansParen)) return sansParen;
        }

        return titreTraduit;
    }

    public static string TraduireTitre(string titreFr, bool estAnglais)
    {
        if (!estAnglais || string.IsNullOrWhiteSpace(titreFr)) return titreFr;
        if (TitresEn.TryGetValue(titreFr.Trim(), out var titreEn)) return titreEn;

        // Si le titre contient une clé connue
        foreach (var kvp in TitresEn)
        {
            if (titreFr.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }
        return titreFr;
    }

    public static string TraduireDescription(string descFr, bool estAnglais)
    {
        if (!estAnglais || string.IsNullOrWhiteSpace(descFr)) return descFr;
        if (DescriptionsEn.TryGetValue(descFr.Trim(), out var descEn)) return descEn;

        foreach (var kvp in DescriptionsEn)
        {
            if (descFr.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }
        return descFr;
    }

    public static string TraduireTag(string tagFr, bool estAnglais)
    {
        if (!estAnglais || string.IsNullOrWhiteSpace(tagFr)) return tagFr;
        return TagsEn.TryGetValue(tagFr.Trim(), out var tagEn) ? tagEn : tagFr;
    }

    public static List<string> TraduireTags(IEnumerable<string> tags, bool estAnglais)
    {
        if (!estAnglais || tags == null) return tags?.ToList() ?? new List<string>();
        return tags.Select(t => TraduireTag(t, estAnglais)).ToList();
    }

    public static string? TraduireMateriel(string? matFr, bool estAnglais)
    {
        if (!estAnglais || string.IsNullOrWhiteSpace(matFr)) return matFr;
        if (MaterielEn.TryGetValue(matFr.Trim(), out var matEn)) return matEn;

        foreach (var kvp in MaterielEn)
        {
            if (matFr.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }
        return matFr;
    }

    public static string FormaterPlageHoraire(DateTime debut, DateTime fin, bool estAnglais)
    {
        var culture = new CultureInfo(estAnglais ? "en-CA" : "fr-CA");
        if (estAnglais)
        {
            string dateJour = debut.ToString("dddd, MMMM d, yyyy", culture);
            string heureDebut = debut.ToString("h:mm tt", culture);
            string heureFin = fin != default ? fin.ToString("h:mm tt", culture) : "";

            return string.IsNullOrEmpty(heureFin)
                ? $"{dateJour} at {heureDebut}"
                : $"{dateJour} from {heureDebut} to {heureFin}";
        }
        else
        {
            string dateJour = debut.ToString("dddd d MMMM yyyy", culture);
            string heureDebut = debut.ToString("HH'h'mm");
            string heureFin = fin != default ? fin.ToString("HH'h'mm") : "";

            return string.IsNullOrEmpty(heureFin)
                ? $"{dateJour} à {heureDebut}"
                : $"{dateJour} de {heureDebut} à {heureFin}";
        }
    }

    public static string FormaterDistance(double distanceKm, bool estAnglais)
    {
        if (estAnglais)
        {
            if (distanceKm < 0.1) return "Less than 100 m away";
            if (distanceKm < 1.0) return $"{Math.Round(distanceKm * 1000)} m away";
            return $"{distanceKm:F1} km away";
        }
        else
        {
            if (distanceKm < 0.1) return "À moins de 100 m";
            if (distanceKm < 1.0) return $"À {Math.Round(distanceKm * 1000)} m";
            return $"À {distanceKm:F1} km";
        }
    }
}
