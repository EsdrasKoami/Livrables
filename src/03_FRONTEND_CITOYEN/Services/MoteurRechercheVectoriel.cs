using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using EngagementCitoyen.Web.Models;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Moteur de mémoire vectorielle locale (TF-IDF et Similarité Cosinus)
/// Traite les requêtes citoyennes en langage naturel sans dépendance cloud externe (Conformité Loi 25).
/// </summary>
public class MoteurRechercheVectoriel
{
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "le", "la", "les", "un", "une", "des", "du", "de", "d", "l", "et", "ou", "en", "dans", "pour", "par",
        "sur", "avec", "sans", "sous", "ce", "cet", "cette", "ces", "mon", "ma", "mes", "ton", "ta", "tes",
        "son", "sa", "ses", "notre", "nos", "votre", "vos", "leur", "leurs", "qui", "que", "quoi", "dont",
        "ou", "quand", "comment", "pourquoi", "quel", "quelle", "quels", "quelles", "est", "sont", "a", "ont",
        "fait", "faire", "cherche", "veux", "voudrais", "aimerais", "trouver", "avoir", "etre", "y", "il", "elle",
        "on", "nous", "vous", "ils", "elles", "au", "aux", "a", "as", "the", "a", "an", "and", "or", "in", "on", "for"
    };

    public class DocumentVectorise
    {
        public ActiviteAffichage Activite { get; set; } = null!;
        public Dictionary<string, double> PoidsTermes { get; set; } = new();
        public double Norme { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public bool EstGratuit { get; set; }
        public bool EstFamille { get; set; }
        public bool EstSport { get; set; }
        public bool EstCulture { get; set; }
        public bool EstComplet { get; set; }
    }

    public class ResultatRechercheVectorielle
    {
        public string MessageReponse { get; set; } = string.Empty;
        public List<ActiviteAffichage> Activites { get; set; } = new();
        public bool AucuneActiviteTrouvee { get; set; }
        public string IntentionDetectee { get; set; } = string.Empty;
    }

    /// <summary>
    /// Indexe les activités sous forme d'espace vectoriel TF-IDF
    /// </summary>
    public static List<DocumentVectorise> VectoriserActivites(IEnumerable<ActiviteAffichage> activites)
    {
        var listeActivites = activites.ToList();
        var documents = new List<DocumentVectorise>();
        var documentFrequences = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // 1. Extraction des termes pondérés pour chaque activité
        foreach (var act in listeActivites)
        {
            var doc = new DocumentVectorise
            {
                Activite = act,
                DateDebut = act.Date,
                DateFin = act.DateFin != default ? act.DateFin : act.Date,
                EstComplet = act.EstComplete,
                EstGratuit = act.Tags.Any(t => t.Contains("Gratuit", StringComparison.OrdinalIgnoreCase) || t.Contains("Bibliothèque", StringComparison.OrdinalIgnoreCase)),
                EstFamille = act.Tags.Any(t => t.Contains("Famille", StringComparison.OrdinalIgnoreCase)) || act.Titre.Contains("enfant", StringComparison.OrdinalIgnoreCase),
                EstSport = act.Tags.Any(t => t.Contains("Sport", StringComparison.OrdinalIgnoreCase) || t.Contains("Environnement", StringComparison.OrdinalIgnoreCase)),
                EstCulture = act.Tags.Any(t => t.Contains("Culture", StringComparison.OrdinalIgnoreCase) || t.Contains("Bibliothèque", StringComparison.OrdinalIgnoreCase))
            };

            var freqTermes = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            // Pondération sémantique des champs
            AjouterTermes(freqTermes, act.Titre, 4.0);
            foreach (var tag in act.Tags)
            {
                AjouterTermes(freqTermes, tag, 3.5);
            }
            AjouterTermes(freqTermes, act.Lieu, 2.0);
            AjouterTermes(freqTermes, act.Adresse, 1.5);
            AjouterTermes(freqTermes, act.Description, 1.0);
            AjouterTermes(freqTermes, act.Date.ToString("MMMM dddd", CultureInfo.InvariantCulture), 2.0);

            doc.PoidsTermes = freqTermes;
            documents.Add(doc);

            // Comptage Document Frequency
            foreach (var terme in freqTermes.Keys)
            {
                documentFrequences[terme] = documentFrequences.GetValueOrDefault(terme, 0) + 1;
            }
        }

        // 2. Calcul TF-IDF et calcul de la norme Euclidienne
        int totalDocs = Math.Max(1, documents.Count);
        foreach (var doc in documents)
        {
            double sommeCarres = 0;
            var cles = doc.PoidsTermes.Keys.ToList();
            foreach (var terme in cles)
            {
                int df = documentFrequences.GetValueOrDefault(terme, 1);
                double idf = Math.Log(1.0 + ((double)totalDocs / df));
                doc.PoidsTermes[terme] = doc.PoidsTermes[terme] * idf;
                sommeCarres += doc.PoidsTermes[terme] * doc.PoidsTermes[terme];
            }
            doc.Norme = Math.Sqrt(sommeCarres);
        }

        return documents;
    }

    /// <summary>
    /// Recherche sémantique vectorielle avec compréhension des intentions et calcul de similarité cosinus.
    /// </summary>
    public static ResultatRechercheVectorielle Rechercher(string requeteUtilisateur, IEnumerable<ActiviteAffichage> toutesActivites, bool estAnglais)
    {
        var resultat = new ResultatRechercheVectorielle();
        var qBrute = (requeteUtilisateur ?? string.Empty).Trim();
        var qNorm = NormaliserTexte(qBrute);

        // 0. Questions administratives ou légales courantes (FAQ)
        if (qNorm.Contains("loi 25") || qNorm.Contains("confidentialite") || qNorm.Contains("donnees") || qNorm.Contains("privacy"))
        {
            resultat.IntentionDetectee = "loi25";
            resultat.MessageReponse = estAnglais
                ? "The City of Trois-Rivières rigorously complies with <strong>Quebec Law 25</strong>:<br/>" +
                  "• Explicit citizen consent is required before any collection.<br/>" +
                  "• Data is strictly stored for municipal event logistics.<br/>" +
                  "• Automatic anonymization after 30 days for expired events.<br/>" +
                  "• Zero commercial sale or sharing of your personal data."
                : "La Ville de Trois-Rivières respecte rigoureusement la <strong>Loi 25 québécoise</strong> sur la protection des données personnelles :<br/>" +
                  "• Consentement explicite obligatoire lors de l'inscription.<br/>" +
                  "• Hébergement local sécurisé pour la gestion citoyenne.<br/>" +
                  "• Anonymisation automatique après 30 jours pour toute donnée expirée.<br/>" +
                  "• Zéro revente ni transfert commercial de vos données.";
            return resultat;
        }

        if (qNorm.Contains("comment s inscrire") || qNorm.Contains("comment inscrire") || qNorm.Contains("procedure") || qNorm.Contains("how to register"))
        {
            resultat.IntentionDetectee = "aide_inscription";
            resultat.MessageReponse = estAnglais
                ? "Here is how to register for a City of Trois-Rivières activity:<br/>" +
                  "1. Click the <strong>Register</strong> button on the activity card below or in the calendar.<br/>" +
                  "2. Enter your Name, Email, Phone, and number of spots (up to 4).<br/>" +
                  "3. Indicate any special accessibility needs (wheelchair, sign language) if required.<br/>" +
                  "4. You immediately receive your digital ticket with an instant cancellation link."
                : "Voici les étapes pour vous inscrire à une activité municipale :<br/>" +
                  "1. Cliquez sur le bouton <strong>« S'inscrire »</strong> sur la carte de l'activité souhaitée.<br/>" +
                  "2. Remplissez le formulaire en 1 minute (Nom, Courriel, Téléphone, nombre de places jusqu'à 4).<br/>" +
                  "3. Spécifiez vos besoins particuliers ou d'accessibilité (PMR, LSQ) au besoin.<br/>" +
                  "4. Vous recevez immédiatement votre confirmation par courriel avec votre billet numérique.";
            return resultat;
        }

        if (qNorm.Contains("311") || qNorm.Contains("contact") || qNorm.Contains("hotel de ville") || qNorm.Contains("telephone") || qNorm.Contains("city hall"))
        {
            resultat.IntentionDetectee = "contact";
            resultat.MessageReponse = estAnglais
                ? "Municipal Citizen Services of Trois-Rivières:<br/>" +
                  "• Citizen phone: <strong>311</strong> (or 819 374-2002).<br/>" +
                  "• City Hall: 1325, place de l'Hôtel-de-Ville, Trois-Rivières.<br/>" +
                  "• Opening hours: Monday to Friday, 8:30 AM to 4:30 PM."
                : "Pour joindre la Ville de Trois-Rivières :<br/>" +
                  "• Ligne citoyenne : composez le <strong>311</strong> (ou 819 374-2002).<br/>" +
                  "• Hôtel de Ville : 1325, place de l'Hôtel-de-Ville, Trois-Rivières.<br/>" +
                  "• Horaires : Du lundi au vendredi de 8 h 30 à 16 h 30.";
            return resultat;
        }

        // 1. Vectorisation de la base d'activités
        var docs = VectoriserActivites(toutesActivites);
        if (!docs.Any())
        {
            resultat.AucuneActiviteTrouvee = true;
            resultat.MessageReponse = estAnglais
                ? "No activities are currently scheduled in the system."
                : "Aucune activité n'est actuellement répertoriée dans le système.";
            return resultat;
        }

        // 2. Détection d'intentions de filtrage strict (Dates, Gratuité, etc.)
        bool filtreWeekend = qNorm.Contains("weekend") || qNorm.Contains("week end") || qNorm.Contains("fin de semaine") || qNorm.Contains("samedi") || qNorm.Contains("dimanche");
        bool filtreAujourdhui = qNorm.Contains("aujourdhui") || qNorm.Contains("ce soir") || qNorm.Contains("today");
        bool filtreSemaine = qNorm.Contains("cette semaine") || qNorm.Contains("this week");
        bool filtreGratuit = qNorm.Contains("gratuit") || qNorm.Contains("libre") || qNorm.Contains("sans frais") || qNorm.Contains("free");
        bool filtreFamille = qNorm.Contains("famille") || qNorm.Contains("enfant") || qNorm.Contains("jeunesse") || qNorm.Contains("kid");
        bool filtreSport = qNorm.Contains("sport") || qNorm.Contains("velo") || qNorm.Contains("marche") || qNorm.Contains("course") || qNorm.Contains("plein air");
        bool filtreCulture = qNorm.Contains("culture") || qNorm.Contains("theatre") || qNorm.Contains("musique") || qNorm.Contains("concert") || qNorm.Contains("bibliotheque");

        DateTime now = DateTime.UtcNow.Date;
        DateTime? dateDebutFiltre = null;
        DateTime? dateFinFiltre = null;

        if (filtreWeekend)
        {
            if (now.DayOfWeek == DayOfWeek.Saturday)
            {
                dateDebutFiltre = now.AddDays(-1);
                dateFinFiltre = now.AddDays(1);
            }
            else if (now.DayOfWeek == DayOfWeek.Sunday)
            {
                dateDebutFiltre = now.AddDays(-2);
                dateFinFiltre = now;
            }
            else
            {
                int daysUntilFriday = ((int)DayOfWeek.Friday - (int)now.DayOfWeek + 7) % 7;
                dateDebutFiltre = now.AddDays(daysUntilFriday);
                dateFinFiltre = dateDebutFiltre.Value.AddDays(2);
            }
        }
        else if (filtreAujourdhui)
        {
            dateDebutFiltre = now;
            dateFinFiltre = now;
        }
        else if (filtreSemaine)
        {
            dateDebutFiltre = now;
            dateFinFiltre = now.AddDays(7);
        }

        // 3. Vectorisation de la requête citoyenne
        var termesRequete = ExtraireTermes(qBrute);
        var vecteurRequete = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var terme in termesRequete)
        {
            vecteurRequete[terme] = vecteurRequete.GetValueOrDefault(terme, 0) + 1.0;
        }

        double normeRequete = Math.Sqrt(vecteurRequete.Values.Sum(v => v * v));

        // 4. Calcul de similarité cosinus avec bonus sémantique
        var scores = new List<(DocumentVectorise Doc, double Score)>();

        foreach (var doc in docs)
        {
            // Application du filtre strict temporel si demandé
            if (dateDebutFiltre.HasValue && dateFinFiltre.HasValue)
            {
                bool chevauche = doc.DateDebut.Date <= dateFinFiltre.Value && doc.DateFin.Date >= dateDebutFiltre.Value;
                if (!chevauche)
                {
                    continue; // Exclut les activités hors période demandée
                }
            }

            // Calcul du produit scalaire (Dot Product)
            double produitScalaire = 0;
            if (normeRequete > 0 && doc.Norme > 0)
            {
                foreach (var (terme, poidsQ) in vecteurRequete)
                {
                    if (doc.PoidsTermes.TryGetValue(terme, out double poidsDoc))
                    {
                        produitScalaire += poidsQ * poidsDoc;
                    }
                }
            }

            double similariteCosinus = (normeRequete > 0 && doc.Norme > 0)
                ? (produitScalaire / (normeRequete * doc.Norme))
                : 0.0;

            // Bonus de pertinence selon les attributs demandés
            if (filtreGratuit && doc.EstGratuit) similariteCosinus += 0.35;
            if (filtreFamille && doc.EstFamille) similariteCosinus += 0.35;
            if (filtreSport && doc.EstSport) similariteCosinus += 0.35;
            if (filtreCulture && doc.EstCulture) similariteCosinus += 0.35;
            if (similariteCosinus > 0 && !doc.EstComplet) similariteCosinus += 0.10; // Prioriser celles avec places si pertinente

            // Si filtre temporel actif et que l'activité est dans la période
            if (dateDebutFiltre.HasValue)
            {
                similariteCosinus += 0.50; // Forte valorisation temporelle
            }

            scores.Add((doc, similariteCosinus));
        }

        // 5. Sélection des meilleurs résultats
        var meilleurs = scores
            .Where(s => s.Score > 0.08 || (dateDebutFiltre.HasValue && s.Score > 0))
            .OrderByDescending(s => s.Score)
            .Take(4)
            .Select(s => s.Doc.Activite)
            .ToList();

        // 6. Construction de la réponse humaine
        if (meilleurs.Any())
        {
            resultat.Activites = meilleurs;
            if (filtreWeekend)
            {
                resultat.MessageReponse = estAnglais
                    ? $"Here are the activities scheduled for this weekend in Trois-Rivières ({meilleurs.Count} found):"
                    : $"Voici les activités programmées pour ce week-end à Trois-Rivières ({meilleurs.Count} trouvée(s)) :";
            }
            else if (filtreGratuit)
            {
                resultat.MessageReponse = estAnglais
                    ? $"Here are free activities available for you to attend:"
                    : $"Voici les activités gratuites et accessibles à Trois-Rivières :";
            }
            else if (filtreFamille)
            {
                resultat.MessageReponse = estAnglais
                    ? $"Here are the top family-friendly activities for kids and parents:"
                    : $"Voici les activités idéales pour toute la famille et les enfants :";
            }
            else
            {
                resultat.MessageReponse = estAnglais
                    ? $"Based on your inquiry, here are the most relevant activities ({meilleurs.Count} matched):"
                    : $"D'après votre demande, voici les activités les plus pertinentes ({meilleurs.Count} trouvée(s)) :";
            }
        }
        else
        {
            // AUCUNE ACTIVITÉ TROUVÉE : Dire clairement ce qui manque
            resultat.AucuneActiviteTrouvee = true;

            if (filtreWeekend)
            {
                resultat.MessageReponse = estAnglais
                    ? "<strong>No activities are scheduled for this weekend</strong> in the municipal calendar. However, here are other upcoming events you might enjoy:"
                    : "<strong>Aucune activité n'est programmée pour ce week-end</strong> dans le calendrier municipal. Voici toutefois les prochains événements à venir cette semaine :";
                resultat.Activites = docs.OrderBy(d => d.DateDebut).Take(3).Select(d => d.Activite).ToList();
            }
            else if (filtreGratuit)
            {
                resultat.MessageReponse = estAnglais
                    ? "No free activities strictly matching your keywords were found. Here are upcoming community activities:"
                    : "Aucune activité gratuite ne correspond exactement à vos mots-clés. Voici nos activités recommandées à l'affiche :";
                resultat.Activites = docs.Take(3).Select(d => d.Activite).ToList();
            }
            else
            {
                resultat.MessageReponse = estAnglais
                    ? $"<strong>No activities matched your search</strong> for « <em>{qBrute}</em> ». Try searching by general themes (e.g. *Culture*, *Sports*, *Family*) or check out our most popular events below:"
                    : $"<strong>Aucune activité ne correspond à votre recherche</strong> pour « <em>{qBrute}</em> ». Essayez avec des thèmes généraux (*Culture*, *Sports*, *Famille*, *Bibliothèque*) ou découvrez nos activités les plus populaires :";
                resultat.Activites = docs.OrderByDescending(d => d.Activite.InscriptionsCount).Take(3).Select(d => d.Activite).ToList();
            }
        }

        return resultat;
    }

    private static void AjouterTermes(Dictionary<string, double> dict, string texte, double poids)
    {
        var termes = ExtraireTermes(texte);
        foreach (var t in termes)
        {
            dict[t] = dict.GetValueOrDefault(t, 0) + poids;
        }
    }

    private static List<string> ExtraireTermes(string texte)
    {
        if (string.IsNullOrWhiteSpace(texte)) return new List<string>();
        var norm = NormaliserTexte(texte);
        var separs = new[] { ' ', ',', '.', ';', ':', '!', '?', '-', '_', '\'', '"', '(', ')', '[', ']', '/', '\\', '\n', '\r', '\t' };
        
        return norm.Split(separs, StringSplitOptions.RemoveEmptyEntries)
                   .Where(m => m.Length >= 2 && !StopWords.Contains(m))
                   .ToList();
    }

    private static string NormaliserTexte(string texte)
    {
        if (string.IsNullOrWhiteSpace(texte)) return string.Empty;
        string decomposed = texte.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(char.ToLowerInvariant(c));
            }
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
