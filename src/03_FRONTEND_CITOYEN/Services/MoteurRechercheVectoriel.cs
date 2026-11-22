using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using EngagementCitoyen.Web.Models;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Moteur de mémoire vectorielle locale et analyse prédictive des intentions citoyennes (TF-IDF, Cosinus, NLP temporel).
/// Traite les requêtes contextuelles et anaphoriques en langage naturel 100% en local (Conformité Loi 25).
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
        "on", "nous", "vous", "ils", "elles", "au", "aux", "as", "the", "an", "and", "in", "for", "of", "to",
        // Mots de cadrage conversationnel
        "activite", "activites", "prevu", "prevus", "prevue", "prevues", "programme", "programmation",
        "evenement", "evenements", "sortie", "sorties", "disponible", "disponibles", "bonjour", "salut",
        "allo", "merci", "sil", "te", "plait", "svp", "dis", "moi", "genre", "donne", "trouve",
        "activity", "activities", "event", "events"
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
        public string? PeriodeDetectee { get; set; }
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
    /// Recherche sémantique vectorielle avec analyse prédictive des intentions, gestion multi-tours et temporalité avancée.
    /// </summary>
    public static ResultatRechercheVectorielle Rechercher(string requeteUtilisateur, IEnumerable<ActiviteAffichage> toutesActivites, bool estAnglais)
    {
        var resultat = new ResultatRechercheVectorielle();
        var qBrute = (requeteUtilisateur ?? string.Empty).Trim();
        var qNorm = NormaliserTexte(qBrute);

        // 0. Détection des salutations et politesses (Style Gemini)
        bool aSalutation = qNorm.StartsWith("bonjour") || qNorm.StartsWith("salut") || qNorm.StartsWith("allo") ||
                           qNorm.StartsWith("bonsoir") || qNorm.StartsWith("coucou") || qNorm.StartsWith("hey") ||
                           qNorm.StartsWith("hello") || qNorm.StartsWith("hi ");

        bool estPureSalutation = qNorm is "bonjour" or "salut" or "allo" or "bonsoir" or "coucou" or "hey" or "hello" or "hi" ||
                                 (qNorm.StartsWith("bonjour") && qNorm.Length <= 15) ||
                                 (qNorm.StartsWith("salut") && qNorm.Length <= 12) ||
                                 (qNorm.StartsWith("hello") && qNorm.Length <= 12) ||
                                 qNorm.Contains("comment ca va") || qNorm.Contains("comment vas tu") ||
                                 qNorm.Contains("how are you") || qNorm.Contains("who are you") ||
                                 qNorm.Contains("qui es tu") || qNorm.Contains("tu es qui") ||
                                 qNorm.Contains("que peux tu faire") || qNorm.Contains("what can you do") ||
                                 qNorm.Contains("aide moi") || qNorm == "aide" || qNorm == "help";

        if (estPureSalutation)
        {
            resultat.IntentionDetectee = "salutation";
            resultat.MessageReponse = estAnglais
                ? "<strong>Hello!</strong> It is a pleasure to assist you. I am the City of Trois-Rivières Virtual Citizen Assistant.<br/><br/>" +
                  "How can I help you today? Feel free to ask me:<br/>" +
                  "• <strong>Activities scheduled for this weekend</strong> or <strong>next month</strong><br/>" +
                  "• <strong>Free events</strong> or activities for the whole <strong>family</strong><br/>" +
                  "• How to <strong>register</strong> for an activity<br/>" +
                  "• How your personal data is protected (<strong>Quebec Law 25</strong>)<br/><br/>" +
                  "What would you like to explore?"
                : "<strong>Bonjour !</strong> C'est un réel plaisir de vous accompagner. Je suis l'assistant citoyen virtuel de la Ville de Trois-Rivières.<br/><br/>" +
                  "Que souhaitez-vous découvrir aujourd'hui ? Vous pouvez par exemple me demander :<br/>" +
                  "• Les <strong>activités pour ce week-end</strong> ou <strong>le mois prochain</strong><br/>" +
                  "• Les événements <strong>100% gratuits</strong> ou pour toute la <strong>famille</strong><br/>" +
                  "• Comment <strong>s'inscrire</strong> ou vérifier les places disponibles<br/>" +
                  "• Notre politique de protection des données (<strong>Loi 25 québécoise</strong>)<br/><br/>" +
                  "Que recherchez-vous aujourd'hui ?";
            return resultat;
        }

        // Remerciements / Politesse
        bool estRemerciement = qNorm == "merci" || qNorm.StartsWith("merci ") || qNorm.Contains("merci beaucoup") ||
                               qNorm.Contains("merci bien") || qNorm == "super" || qNorm == "parfait" ||
                               qNorm.Contains("super merci") || qNorm.Contains("parfait merci") ||
                               qNorm == "thanks" || qNorm.StartsWith("thank you") ||
                               qNorm == "au revoir" || qNorm == "bonne journee" || qNorm == "a bientot";

        if (estRemerciement)
        {
            resultat.IntentionDetectee = "remerciement";
            resultat.MessageReponse = estAnglais
                ? "<strong>You are very welcome!</strong> Don't hesitate to reach out if you have any questions regarding municipal activities or registrations. Have a wonderful day in Trois-Rivières!"
                : "<strong>Avec grand plaisir !</strong> N'hésitez pas si vous avez d'autres questions sur la programmation ou vos inscriptions. Excellente journée à Trois-Rivières !";
            return resultat;
        }

        string salutationPrefix = aSalutation ? (estAnglais ? "Hello! " : "Bonjour ! ") : "";

        // 1. Prétraitement anaphorique / Nettoyage des connecteurs de suivi ("et pour", "et le", "qu'en est-il de")
        string qNettoyee = NettoyerConnecteursConversationnels(qNorm);

        // 2. Questions administratives ou légales courantes (FAQ)
        if (qNettoyee.Contains("loi 25") || qNettoyee.Contains("confidentialite") || qNettoyee.Contains("donnees") || qNettoyee.Contains("privacy"))
        {
            resultat.IntentionDetectee = "loi25";
            resultat.MessageReponse = salutationPrefix + (estAnglais
                ? "The City of Trois-Rivières rigorously complies with <strong>Quebec Law 25</strong>:<br/>" +
                  "• Explicit citizen consent is required before any collection.<br/>" +
                  "• Data is strictly stored for municipal event logistics.<br/>" +
                  "• Automatic anonymization after 30 days for expired events.<br/>" +
                  "• Zero commercial sale or sharing of your personal data."
                : "La Ville de Trois-Rivières respecte rigoureusement la <strong>Loi 25 québécoise</strong> sur la protection des données personnelles :<br/>" +
                  "• Consentement explicite obligatoire lors de l'inscription.<br/>" +
                  "• Hébergement local sécurisé pour la gestion citoyenne.<br/>" +
                  "• Anonymisation automatique après 30 jours pour toute donnée expirée.<br/>" +
                  "• Zéro revente ni transfert commercial de vos données.");
            return resultat;
        }

        if (qNettoyee.Contains("comment s inscrire") || qNettoyee.Contains("comment inscrire") || qNettoyee.Contains("procedure") || qNettoyee.Contains("how to register"))
        {
            resultat.IntentionDetectee = "aide_inscription";
            resultat.MessageReponse = salutationPrefix + (estAnglais
                ? "Here is how to register for a City of Trois-Rivières activity:<br/>" +
                  "1. Click the <strong>Register</strong> button on the activity card below or in the calendar.<br/>" +
                  "2. Enter your Name, Email, Phone, and number of spots (up to 4).<br/>" +
                  "3. Indicate any special accessibility needs (wheelchair, sign language) if required.<br/>" +
                  "4. You immediately receive your digital ticket with an instant cancellation link."
                : "Voici les étapes pour vous inscrire à une activité municipale :<br/>" +
                  "1. Cliquez sur le bouton <strong>« S'inscrire »</strong> sur la carte de l'activité souhaitée.<br/>" +
                  "2. Remplissez le formulaire en 1 minute (Nom, Courriel, Téléphone, nombre de places jusqu'à 4).<br/>" +
                  "3. Spécifiez vos besoins particuliers ou d'accessibilité (PMR, LSQ) au besoin.<br/>" +
                  "4. Vous recevez immédiatement votre confirmation par courriel avec votre billet numérique.");
            return resultat;
        }

        if (qNettoyee.Contains("311") || qNettoyee.Contains("contact") || qNettoyee.Contains("hotel de ville") || qNettoyee.Contains("telephone") || qNettoyee.Contains("city hall"))
        {
            resultat.IntentionDetectee = "contact";
            resultat.MessageReponse = salutationPrefix + (estAnglais
                ? "Municipal Citizen Services of Trois-Rivières:<br/>" +
                  "• Citizen phone: <strong>311</strong> (or 819 374-2002).<br/>" +
                  "• City Hall: 1325, place de l'Hôtel-de-Ville, Trois-Rivières.<br/>" +
                  "• Opening hours: Monday to Friday, 8:30 AM to 4:30 PM."
                : "Pour joindre la Ville de Trois-Rivières :<br/>" +
                  "• Ligne citoyenne : composez le <strong>311</strong> (ou 819 374-2002).<br/>" +
                  "• Hôtel de Ville : 1325, place de l'Hôtel-de-Ville, Trois-Rivières.<br/>" +
                  "• Horaires : Du lundi au vendredi de 8 h 30 à 16 h 30.");
            return resultat;
        }

        // 3. Vectorisation de la base d'activités
        var docs = VectoriserActivites(toutesActivites);
        if (!docs.Any())
        {
            resultat.AucuneActiviteTrouvee = true;
            resultat.MessageReponse = salutationPrefix + (estAnglais
                ? "No activities are currently scheduled in the system."
                : "Aucune activité n'est actuellement répertoriée dans le système.");
            return resultat;
        }

        // 4. Analyse Prédictive Temporelle (Parseur Temporel Avancé)
        DateTime now = DateTime.UtcNow.Date;
        var infoTemporelle = AnalyserTemporalite(qNettoyee, now);

        DateTime? dateDebutFiltre = infoTemporelle.DateDebut;
        DateTime? dateFinFiltre = infoTemporelle.DateFin;
        string? libellePeriode = estAnglais ? infoTemporelle.LibelleEn : infoTemporelle.LibelleFr;
        resultat.PeriodeDetectee = libellePeriode;

        // 5. Détection prédictive d'attributs thématiques
        bool filtreGratuit = qNettoyee.Contains("gratuit") || qNettoyee.Contains("libre") || qNettoyee.Contains("sans frais") || qNettoyee.Contains("free");
        bool filtreFamille = qNettoyee.Contains("famille") || qNettoyee.Contains("enfant") || qNettoyee.Contains("jeunesse") || qNettoyee.Contains("kid");
        bool filtreSport = qNettoyee.Contains("sport") || qNettoyee.Contains("velo") || qNettoyee.Contains("marche") || qNettoyee.Contains("course") || qNettoyee.Contains("plein air") || qNettoyee.Contains("kayak") || qNettoyee.Contains("canot") || qNettoyee.Contains("echecs");
        bool filtreCulture = qNettoyee.Contains("culture") || qNettoyee.Contains("theatre") || qNettoyee.Contains("musique") || qNettoyee.Contains("concert") || qNettoyee.Contains("bibliotheque") || qNettoyee.Contains("poterie") || qNettoyee.Contains("art");
        bool filtrePopulaire = qNettoyee.Contains("populaire") || qNettoyee.Contains("tendance") || qNettoyee.Contains("succes") || qNettoyee.Contains("top") || qNettoyee.Contains("les plus");

        // 6. Vectorisation des termes signifiants de la requête
        var termesRequete = ExtraireTermes(qNettoyee);
        var vecteurRequete = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var terme in termesRequete)
        {
            vecteurRequete[terme] = vecteurRequete.GetValueOrDefault(terme, 0) + 1.0;
        }

        double normeRequete = Math.Sqrt(vecteurRequete.Values.Sum(v => v * v));

        // 7. Calcul de similarité cosinus avec bonus prédictif
        var scores = new List<(DocumentVectorise Doc, double Score)>();

        foreach (var doc in docs)
        {
            // Application du filtre temporel strict si demandé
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

            // Bonus de pertinence prédictive selon les attributs
            if (filtreGratuit && doc.EstGratuit) similariteCosinus += 0.40;
            if (filtreFamille && doc.EstFamille) similariteCosinus += 0.40;
            if (filtreSport && doc.EstSport) similariteCosinus += 0.40;
            if (filtreCulture && doc.EstCulture) similariteCosinus += 0.40;
            if (filtrePopulaire) similariteCosinus += Math.Min(0.50, doc.Activite.InscriptionsCount * 0.02);

            if (similariteCosinus > 0 && !doc.EstComplet) similariteCosinus += 0.10; // Priorité aux places disponibles

            // Si filtre temporel actif et que l'activité est dans la période
            if (dateDebutFiltre.HasValue)
            {
                similariteCosinus += 0.60; // Forte valorisation temporelle
            }

            scores.Add((doc, similariteCosinus));
        }

        // 8. Sélection des meilleurs résultats
        var meilleurs = scores
            .Where(s => s.Score > 0.08 || (dateDebutFiltre.HasValue && s.Score > 0))
            .OrderByDescending(s => s.Score)
            .Take(4)
            .Select(s => s.Doc.Activite)
            .ToList();

        // 9. Construction de la réponse intelligente (style Gemini)
        if (meilleurs.Any())
        {
            resultat.Activites = meilleurs;

            if (!string.IsNullOrEmpty(libellePeriode))
            {
                resultat.IntentionDetectee = "temporelle";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? $"For <strong>{libellePeriode}</strong>, here are scheduled activities in Trois-Rivières ({meilleurs.Count} found):"
                    : $"Pour <strong>{libellePeriode}</strong>, voici les activités au programme à Trois-Rivières ({meilleurs.Count} trouvée(s)) :");
            }
            else if (filtreGratuit)
            {
                resultat.IntentionDetectee = "gratuit";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? "Here are free activities available for you to attend in Trois-Rivières:"
                    : "Voici les activités 100% gratuites et accessibles à Trois-Rivières :");
            }
            else if (filtreFamille)
            {
                resultat.IntentionDetectee = "famille";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? "Here are top family-friendly activities for children and parents:"
                    : "Voici les activités idéales pour toute la famille et les enfants :");
            }
            else if (filtreSport)
            {
                resultat.IntentionDetectee = "sport";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? "Here are the top sports and outdoor activities:"
                    : "Voici nos activités sportives et de plein air recommandées :");
            }
            else if (filtrePopulaire)
            {
                resultat.IntentionDetectee = "populaire";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? "Here are our most popular activities with high citizen participation:"
                    : "Voici les activités les plus populaires avec le plus fort engouement citoyen :");
            }
            else
            {
                resultat.IntentionDetectee = "recherche_vectorielle";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? $"Based on your inquiry, here are the most relevant activities ({meilleurs.Count} matched):"
                    : $"D'après votre demande, voici les activités les plus pertinentes ({meilleurs.Count} trouvée(s)) :");
            }
        }
        else
        {
            // AUCUNE ACTIVITÉ TROUVÉE DANS LA PÉRIODE OU POUR CE THÈME
            resultat.AucuneActiviteTrouvee = true;

            if (!string.IsNullOrEmpty(libellePeriode))
            {
                resultat.IntentionDetectee = "temporelle_vide";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? $"<strong>No activities are currently scheduled for {libellePeriode}</strong> in the municipal calendar. The city's official programming is constantly updated. However, here are upcoming activities you can book right now:"
                    : $"<strong>Aucune activité n'est actuellement répertoriée pour {libellePeriode}</strong> dans le calendrier municipal. La programmation officielle continue d'être enrichie par la Ville. Voici toutefois nos prochains événements à l'affiche :");
                resultat.Activites = docs.OrderBy(d => d.DateDebut).Take(3).Select(d => d.Activite).ToList();
            }
            else if (filtreGratuit)
            {
                resultat.IntentionDetectee = "gratuit_vide";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? "No free activities strictly matching your keywords were found. Here are upcoming community activities:"
                    : "Aucune activité gratuite ne correspond exactement à vos mots-clés. Voici nos activités recommandées à l'affiche :");
                resultat.Activites = docs.Take(3).Select(d => d.Activite).ToList();
            }
            else
            {
                resultat.IntentionDetectee = "recherche_vide";
                resultat.MessageReponse = salutationPrefix + (estAnglais
                    ? $"<strong>No activities matched your search</strong> for « <em>{qBrute}</em> ». Try searching by general themes (<strong>Culture</strong>, <strong>Sports</strong>, <strong>Family</strong>, <strong>Library</strong>) or explore our most popular events below:"
                    : $"<strong>Aucune activité ne correspond à votre recherche</strong> pour « <em>{qBrute}</em> ». Essayez avec des thèmes généraux (<strong>Culture</strong>, <strong>Sports</strong>, <strong>Famille</strong>, <strong>Bibliothèque</strong>) ou découvrez nos activités les plus populaires :");
                resultat.Activites = docs.OrderByDescending(d => d.Activite.InscriptionsCount).Take(3).Select(d => d.Activite).ToList();
            }
        }

        return resultat;
    }

    /// <summary>
    /// Parseur prédictif temporel : infère automatiquement les plages de dates réelles à partir du langage naturel
    /// </summary>
    public static (bool EstTemporel, DateTime? DateDebut, DateTime? DateFin, string? LibelleFr, string? LibelleEn) AnalyserTemporalite(string qNorm, DateTime now)
    {
        // 1. Expressions temporelles prioritaires (Semaine, Journée, Week-end, Mois)

        // A. Aujourd'hui / Ce soir / Today
        if (qNorm.Contains("aujourdhui") || qNorm.Contains("aujourd hui") || qNorm.Contains("ce soir") || qNorm.Contains("cet apres midi") || qNorm.Contains("today"))
        {
            return (true, now, now, "aujourd'hui", "today");
        }

        // B. Demain / Tomorrow
        if (qNorm.Contains("demain") || qNorm.Contains("tomorrow"))
        {
            var dem = now.AddDays(1);
            return (true, dem, dem, "demain", "tomorrow");
        }

        // C. Week-end prochain / Next weekend
        if (qNorm.Contains("weekend prochain") || qNorm.Contains("week end prochain") || qNorm.Contains("prochain weekend") ||
            qNorm.Contains("prochain week end") || qNorm.Contains("fin de semaine prochaine") || qNorm.Contains("next weekend"))
        {
            int deltaVendredi = ((int)DayOfWeek.Friday - (int)now.DayOfWeek + 7) % 7;
            if (deltaVendredi == 0) deltaVendredi = 7;
            var deb = now.AddDays(deltaVendredi);
            var fin = deb.AddDays(2);
            return (true, deb, fin, "le week-end prochain", "next weekend");
        }

        // D. Ce week-end / This weekend
        if (qNorm.Contains("weekend") || qNorm.Contains("week end") || qNorm.Contains("fin de semaine") ||
            qNorm.Contains("ce samedi") || qNorm.Contains("ce dimanche") || qNorm.Contains("samedi") || qNorm.Contains("dimanche") || qNorm.Contains("this weekend"))
        {
            DateTime deb;
            DateTime fin;
            if (now.DayOfWeek == DayOfWeek.Saturday)
            {
                deb = now.AddDays(-1);
                fin = now.AddDays(1);
            }
            else if (now.DayOfWeek == DayOfWeek.Sunday)
            {
                deb = now.AddDays(-2);
                fin = now;
            }
            else
            {
                int daysUntilFriday = ((int)DayOfWeek.Friday - (int)now.DayOfWeek + 7) % 7;
                deb = now.AddDays(daysUntilFriday);
                fin = deb.AddDays(2);
            }
            return (true, deb, fin, "ce week-end", "this weekend");
        }

        // E. Semaine prochaine / Next week
        if (qNorm.Contains("semaine prochaine") || qNorm.Contains("prochaine semaine") || qNorm.Contains("next week"))
        {
            int deltaLundi = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
            if (deltaLundi == 0) deltaLundi = 7;
            var deb = now.AddDays(deltaLundi);
            var fin = deb.AddDays(6);
            return (true, deb, fin, "la semaine prochaine", "next week");
        }

        // F. Cette semaine / This week (DOIT ÊTRE ANALYSÉ AVANT LES MOIS : "semaine" contient les lettres "m-a-i" !)
        if (qNorm.Contains("cette semaine") || qNorm.Contains("de cette semaine") || qNorm.Contains("pour cette semaine") ||
            qNorm.Contains("cette semaine ci") || qNorm == "semaine" || qNorm.Contains("durant la semaine") || qNorm.Contains("this week") || qNorm.Contains("prochains jours"))
        {
            int deltaLundi = ((int)now.DayOfWeek == 0 ? -6 : 1 - (int)now.DayOfWeek);
            var deb = now.AddDays(deltaLundi);
            var fin = deb.AddDays(6).AddDays(now.DayOfWeek == DayOfWeek.Sunday ? 7 : 0);
            return (true, deb, fin, "cette semaine", "this week");
        }

        // G. Le mois prochain / Next month
        if (qNorm.Contains("mois prochain") || qNorm.Contains("prochain mois") || qNorm.Contains("next month"))
        {
            var premierJourMoisProchain = new DateTime(now.Year, now.Month, 1).AddMonths(1);
            var dernierJourMoisProchain = premierJourMoisProchain.AddMonths(1).AddDays(-1);
            string nomMoisFr = premierJourMoisProchain.ToString("MMMM", new CultureInfo("fr-CA"));
            string nomMoisEn = premierJourMoisProchain.ToString("MMMM", CultureInfo.InvariantCulture);

            return (true, premierJourMoisProchain, dernierJourMoisProchain, $"le mois prochain ({nomMoisFr})", $"next month ({nomMoisEn})");
        }

        // H. Ce mois-ci / This month
        if (qNorm.Contains("ce mois") || qNorm.Contains("ce mois ci") || qNorm.Contains("durant le mois") || qNorm.Contains("this month"))
        {
            var finCeMois = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            string nomMois = now.ToString("MMMM", new CultureInfo("fr-CA"));
            return (true, now, finCeMois, $"ce mois-ci ({nomMois})", $"this month ({now:MMMM})");
        }

        // 2. Mois spécifiques nommés (AVEC MOTS ENTIERS STRICTS - Jamais de sous-chaîne partielle !)
        var motsTokens = new HashSet<string>(qNorm.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);

        var moisFr = new Dictionary<string, int>
        {
            { "janvier", 1 }, { "fevrier", 2 }, { "mars", 3 }, { "avril", 4 },
            { "mai", 5 }, { "juin", 6 }, { "juillet", 7 }, { "aout", 8 },
            { "septembre", 9 }, { "octobre", 10 }, { "novembre", 11 }, { "decembre", 12 },
            { "january", 1 }, { "february", 2 }, { "march", 3 }, { "april", 4 },
            { "may", 5 }, { "june", 6 }, { "july", 7 }, { "august", 8 },
            { "september", 9 }, { "october", 10 }, { "november", 11 }, { "december", 12 }
        };

        foreach (var (nomMois, numMois) in moisFr)
        {
            if (motsTokens.Contains(nomMois))
            {
                int anneeCible = (numMois < now.Month && now.Month >= 11) ? now.Year + 1 : now.Year;
                var deb = new DateTime(anneeCible, numMois, 1);
                var fin = deb.AddMonths(1).AddDays(-1);
                string nomAfficheFr = deb.ToString("MMMM yyyy", new CultureInfo("fr-CA"));
                string nomAfficheEn = deb.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

                return (true, deb, fin, nomAfficheFr, nomAfficheEn);
            }
        }

        return (false, null, null, null, null);
    }

    /// <summary>
    /// Nettoie les connecteurs de suivi conversationnel (ex: "et pour le mois prochain" -> "le mois prochain")
    /// </summary>
    public static string NettoyerConnecteursConversationnels(string qNorm)
    {
        var prefixes = new[]
        {
            "quelles sont les activites prevues pour le ", "quelles sont les activites prevues pour la ", "quelles sont les activites prevues pour les ", "quelles sont les activites prevues pour l ", "quelles sont les activites prevues pour ",
            "quelles sont les activites prevues ce ", "quelles sont les activites prevues cette ", "quelles sont les activites prevues ",
            "quelles sont les activites pour le ", "quelles sont les activites pour la ", "quelles sont les activites pour les ", "quelles sont les activites pour l ", "quelles sont les activites pour ",
            "quelles sont les activites de ", "quelles sont les activites ce ", "quelles sont les activites cette ", "quelles sont les activites ",
            "quelles activites sont prevues pour ", "quelles activites sont prevues ", "quelles activites pour ", "quelles activites ce ", "quelles activites cette ", "quelles activites ",
            "qu est ce qui est prevu pour le ", "qu est ce qui est prevu pour ", "qu est ce qui est prevu ce ", "qu est ce qui est prevu cette ", "qu est ce qui est prevu ",
            "qu est ce qu il y a pour le ", "qu est ce qu il y a pour ", "qu est ce qu il y a ce ", "qu est ce qu il y a cette ", "qu est ce qu il y a en ", "qu est ce qu il y a ",
            "y a t il des activites pour ", "y a t il des activites ce ", "y a t il des activites cette ", "y a t il des activites en ", "y a t il des activites ",
            "avez vous des activites pour ", "avez vous des activites ce ", "avez vous des activites cette ", "avez vous des activites ",
            "et pour le ", "et pour la ", "et pour les ", "et pour l ", "et pour ",
            "et de la ", "et du ", "et des ", "et de l ", "et de ",
            "et si pour ", "et concernant ", "et au sujet de ", "et quant a ", "et quant au ",
            "et le ", "et la ", "et les ", "et l ", "et en ",
            "qu en est il de ", "qu en est il du ", "qu en est il des ", "qu en est il pour ", "qu en est il ",
            "dis moi pour ", "dis moi ce qu il y a pour ", "dis moi ce qui est prevu pour ", "dis moi pour le ", "dis moi ",
            "parle moi de ", "donne moi les activites pour ", "donne moi les activites de ", "donne moi les activites ",
            "activites pour ", "activites de ", "activites ce ", "activites cette ",
            "what are the activities scheduled for ", "what are the activities for ", "what activities for ",
            "what is scheduled for ", "what do you have for ", "and for "
        };

        foreach (var p in prefixes)
        {
            if (qNorm.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            {
                return qNorm.Substring(p.Length).Trim();
            }
        }
        return qNorm;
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

    public static string NormaliserTexte(string texte)
    {
        if (string.IsNullOrWhiteSpace(texte)) return string.Empty;
        string decomposed = texte.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                if (c is '-' or '\'' or '’' or '_' or '/' or '`' or '.' or '?' or '!' or ',')
                {
                    sb.Append(' ');
                }
                else
                {
                    sb.Append(char.ToLowerInvariant(c));
                }
            }
        }
        var brut = sb.ToString().Normalize(NormalizationForm.FormC);
        return string.Join(' ', brut.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
    }
}
