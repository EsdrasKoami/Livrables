using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Backend.Services;

/// <summary>
/// Service centralisé de gestion et d'évaluation des interrupteurs de fonctionnalités (Feature Flags).
/// </summary>
public class ServiceParametresFonctionnalites
{
    public static class Cles
    {
        public const string CarteInteractive = "CarteInteractive";
        public const string GeolocalisationProximite = "GeolocalisationProximite";
        public const string FiltresAvancesDates = "FiltresAvancesDates";
        public const string RechercheEtCategories = "RechercheEtCategories";
        public const string AssistantVirtuel = "AssistantVirtuel";
        public const string AvisCitoyensPublics = "AvisCitoyensPublics";

        public const string InscriptionsOuvertes = "InscriptionsOuvertes";
        public const string InscriptionGroupeFamille = "InscriptionGroupeFamille";
        public const string BesoinsParticuliers = "BesoinsParticuliers";
        public const string ListeAttenteFifo = "ListeAttenteFifo";
        public const string BilletsNumeriquesQr = "BilletsNumeriquesQr";
        public const string ExportCalendrierIcs = "ExportCalendrierIcs";
        public const string DesinscriptionAutonome = "DesinscriptionAutonome";

        public const string EspaceCitoyen = "EspaceCitoyen";
        public const string SondagesEvaluations = "SondagesEvaluations";

        public const string ModeSombreCitoyen = "ModeSombreCitoyen";
        public const string AccessibiliteWcag = "AccessibiliteWcag";
        public const string BilinguismeFrEn = "BilinguismeFrEn";
        public const string BanniereTemoinsLoi25 = "BanniereTemoinsLoi25";

        public const string GuichetScannerAdmin = "GuichetScannerAdmin";
        public const string ExportCsvParticipants = "ExportCsvParticipants";
        public const string TableauDeBordKpiAdmin = "TableauDeBordKpiAdmin";
        public const string PointagePresenceTerrain = "PointagePresenceTerrain";
        public const string SuiviListesAttenteAdmin = "SuiviListesAttenteAdmin";
        public const string RecurrenceEtRessourcesAdmin = "RecurrenceEtRessourcesAdmin";
        public const string AnnulationDouceAuditAdmin = "AnnulationDouceAuditAdmin";
        public const string ModeSombreAdmin = "ModeSombreAdmin";
        public const string ComptesDemoMultiRolesAdmin = "ComptesDemoMultiRolesAdmin";

        public const string InfosRassemblementAcces = "InfosRassemblementAcces";
        public const string ActivitesSimilaires = "ActivitesSimilaires";
        public const string RappelCourrielCitoyen = "RappelCourrielCitoyen";
    }

    public static event Action? OnParametresModifiesGlobale;

    private readonly AppDbContext _dbContext;
    private Dictionary<string, bool>? _cacheLocal;

    public ServiceParametresFonctionnalites(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Catalogue officiel des fonctionnalités configurables avec leur état par défaut.
    /// </summary>
    public static IReadOnlyList<ParametreFonctionnalite> ObtenirCatalogueParDefaut() => new List<ParametreFonctionnalite>
    {
        new()
        {
            Cle = Cles.CarteInteractive,
            Nom = "Cartographie interactive (OpenStreetMap / Leaflet)",
            Description = "Affiche la vue Carte sur le catalogue citoyen ainsi que la mini-carte et le mode plein écran sur les fiches d'activités.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-map-fill",
            OrdreAffichage = 1,
            EstActive = true
        },
        new()
        {
            Cle = Cles.GeolocalisationProximite,
            Nom = "Géolocalisation et tri « Activités à proximité »",
            Description = "Active le bouton de localisation par rayon (calcul Haversine) et le badge de proximité sur les cartes.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-geo-alt-fill",
            OrdreAffichage = 2,
            EstActive = true
        },
        new()
        {
            Cle = Cles.RechercheEtCategories,
            Nom = "Barre de recherche en direct et pastilles thématiques",
            Description = "Permet aux citoyens de rechercher par mot-clé/lieu et de filtrer rapidement le catalogue par catégorie.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-search",
            OrdreAffichage = 3,
            EstActive = true
        },
        new()
        {
            Cle = Cles.FiltresAvancesDates,
            Nom = "Filtres avancés par dates et plage personnalisée",
            Description = "Active les pastilles temporelles (Aujourd'hui, Cette semaine, Fin de semaine, Mois) et le sélecteur Du / Au.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-calendar-range",
            OrdreAffichage = 4,
            EstActive = true
        },
        new()
        {
            Cle = Cles.AssistantVirtuel,
            Nom = "Assistant virtuel citoyen V3R",
            Description = "Affiche le widget flottant de clavardage intelligent avec suggestions et recherche vectorielle d'activités.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-chat-dots-fill",
            OrdreAffichage = 5,
            EstActive = true
        },
        new()
        {
            Cle = Cles.AvisCitoyensPublics,
            Nom = "Section publique des avis citoyens anonymes",
            Description = "Affiche la section « Ce que disent les citoyens trifluviens » et les retours vérifiés sur les fiches.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-chat-quote-fill",
            OrdreAffichage = 6,
            EstActive = true
        },
        new()
        {
            Cle = Cles.InscriptionsOuvertes,
            Nom = "Prise d'inscriptions en ligne",
            Description = "Interrupteur principal autorisant les citoyens à soumettre de nouvelles inscriptions aux activités ouvertes.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-pencil-square",
            OrdreAffichage = 7,
            EstActive = true
        },
        new()
        {
            Cle = Cles.InscriptionGroupeFamille,
            Nom = "Inscription familiale et de groupe (4 personnes et plus)",
            Description = "Autorise la réservation multi-places et la saisie des accompagnateurs en une seule démarche.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-people-fill",
            OrdreAffichage = 8,
            EstActive = true
        },
        new()
        {
            Cle = Cles.BesoinsParticuliers,
            Nom = "Saisie des besoins particuliers et accessibilité (PMR)",
            Description = "Affiche le champ dédié aux demandes d'assistance, allergies ou accès universel dans les formulaires.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-universal-access-circle",
            OrdreAffichage = 9,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ListeAttenteFifo,
            Nom = "File d'attente par ordre d'arrivée",
            Description = "Permet de rejoindre une file d'attente lorsqu'une activité est complète et d'être promu automatiquement.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-clock-history",
            OrdreAffichage = 10,
            EstActive = true
        },
        new()
        {
            Cle = Cles.BilletsNumeriquesQr,
            Nom = "Billetterie numérique QR Code & export PNG / PDF",
            Description = "Active l'affichage des billets officiels sécurisés, codes PASS et téléchargement image / impression.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-qr-code-scan",
            OrdreAffichage = 11,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ExportCalendrierIcs,
            Nom = "Exportation agenda (.ics / Google Agenda / Outlook)",
            Description = "Affiche les boutons d'ajout automatique à l'agenda personnel sur les fiches et l'Espace Citoyen.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-calendar2-plus",
            OrdreAffichage = 12,
            EstActive = true
        },
        new()
        {
            Cle = Cles.DesinscriptionAutonome,
            Nom = "Désinscription autonome en 1 clic",
            Description = "Autorise les citoyens à annuler leur réservation par eux-mêmes depuis leur espace ou le lien sécurisé.",
            Categorie = "Inscriptions & Billetterie",
            IconeCss = "bi-x-circle",
            OrdreAffichage = 13,
            EstActive = true
        },
        new()
        {
            Cle = Cles.EspaceCitoyen,
            Nom = "Portail « Mon Espace Citoyen » et pré-remplissage",
            Description = "Active l'espace personnel protégé par mot de passe, le suivi des billets et le pré-remplissage des formulaires.",
            Categorie = "Espace Citoyen",
            IconeCss = "bi-person-badge-fill",
            OrdreAffichage = 14,
            EstActive = true
        },
        new()
        {
            Cle = Cles.SondagesEvaluations,
            Nom = "Sondages et évaluations postactivité (1 à 5 étoiles)",
            Description = "Permet aux participants présents de noter l'activité et alimente l'onglet Statistiques de satisfaction.",
            Categorie = "Espace Citoyen",
            IconeCss = "bi-star-half",
            OrdreAffichage = 15,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ModeSombreCitoyen,
            Nom = "Commutateur Mode Sombre (Dark Theme) côté citoyen",
            Description = "Affiche le bouton lune/soleil permettant aux citoyens de basculer entre le thème clair et sombre.",
            Categorie = "Accessibilité & Conformité",
            IconeCss = "bi-moon-stars-fill",
            OrdreAffichage = 16,
            EstActive = true
        },
        new()
        {
            Cle = Cles.AccessibiliteWcag,
            Nom = "Outils d'accessibilité WCAG (Contraste élevé & Police A+)",
            Description = "Affiche les contrôles de contraste élevé et de taille du texte dans l'en-tête du portail citoyen.",
            Categorie = "Accessibilité & Conformité",
            IconeCss = "bi-eye-fill",
            OrdreAffichage = 17,
            EstActive = true
        },
        new()
        {
            Cle = Cles.BilinguismeFrEn,
            Nom = "Bilinguisme Français / Anglais (FR / EN)",
            Description = "Active le bouton de changement de langue dynamique dans l'en-tête du portail citoyen.",
            Categorie = "Accessibilité & Conformité",
            IconeCss = "bi-translate",
            OrdreAffichage = 18,
            EstActive = true
        },
        new()
        {
            Cle = Cles.BanniereTemoinsLoi25,
            Nom = "Gestionnaire des témoins (cookies) et vie privée Loi 25",
            Description = "Affiche la bannière de consentement granulaire et le lien de gestion dans le pied de page.",
            Categorie = "Accessibilité & Conformité",
            IconeCss = "bi-shield-lock-fill",
            OrdreAffichage = 19,
            EstActive = true
        },
        new()
        {
            Cle = Cles.GuichetScannerAdmin,
            Nom = "Guichet terrain d'émargement et contrôle d'accès",
            Description = "Active l'onglet Guichet dans le tableau de bord gestionnaire pour le pointage par code PASS.",
            Categorie = "Administration",
            IconeCss = "bi-upc-scan",
            OrdreAffichage = 20,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ExportCsvParticipants,
            Nom = "Exportation CSV des feuilles de présence",
            Description = "Affiche les boutons d'exportation CSV (Prénom, Nom conforme Loi 25) dans la gestion des participants.",
            Categorie = "Administration",
            IconeCss = "bi-file-earmark-spreadsheet-fill",
            OrdreAffichage = 21,
            EstActive = true
        },
        new()
        {
            Cle = Cles.InfosRassemblementAcces,
            Nom = "Fiche logistique : rassemblement, stationnement & STTR (Ajout No 14)",
            Description = "Affiche l'encadré détaillé du point de rassemblement, des places PMR et des circuits d'autobus STTR sur chaque fiche.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-bus-front-fill",
            OrdreAffichage = 22,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ActivitesSimilaires,
            Nom = "Suggestions « D'autres activités similaires à découvrir »",
            Description = "Propose automatiquement des activités citoyennes connexes en bas de chaque fiche d'activité.",
            Categorie = "Portail Citoyen",
            IconeCss = "bi-stars",
            OrdreAffichage = 23,
            EstActive = true
        },
        new()
        {
            Cle = Cles.RappelCourrielCitoyen,
            Nom = "Bouton d'envoi de rappel par courriel",
            Description = "Permet aux citoyens de se renvoyer un courriel mémo avec l'heure, le lieu et le billet depuis Mon Espace Citoyen.",
            Categorie = "Espace Citoyen",
            IconeCss = "bi-envelope-paper-fill",
            OrdreAffichage = 24,
            EstActive = true
        },
        new()
        {
            Cle = Cles.TableauDeBordKpiAdmin,
            Nom = "Tableau de bord analytique (KPIs, jauge et Top 5)",
            Description = "Affiche les indicateurs avancés, la jauge globale d'occupation, le Top 5 des activités et la répartition thématique.",
            Categorie = "Administration",
            IconeCss = "bi-bar-chart-line-fill",
            OrdreAffichage = 25,
            EstActive = true
        },
        new()
        {
            Cle = Cles.PointagePresenceTerrain,
            Nom = "Pointage d'assiduité terrain 1-clic (Présent / Retard / Absent)",
            Description = "Active les boutons d'émargement rapide dans la liste des participants et au guichet d'accueil (Ajout No 30).",
            Categorie = "Administration",
            IconeCss = "bi-person-check-fill",
            OrdreAffichage = 26,
            EstActive = true
        },
        new()
        {
            Cle = Cles.SuiviListesAttenteAdmin,
            Nom = "Suivi des listes d'attente par ordre d'arrivée côté gestionnaire",
            Description = "Affiche l'onglet Listes d'attente & Présences dans l'administration ainsi que l'onglet File d'attente par activité.",
            Categorie = "Administration",
            IconeCss = "bi-hourglass-split",
            OrdreAffichage = 27,
            EstActive = true
        },
        new()
        {
            Cle = Cles.RecurrenceEtRessourcesAdmin,
            Nom = "Programmation récurrente et gestion des salles (Ajouts No 11 & No 13)",
            Description = "Affiche les options de séries récurrentes et d'allocation de salles municipales lors de la création ou modification.",
            Categorie = "Administration",
            IconeCss = "bi-calendar2-week-fill",
            OrdreAffichage = 28,
            EstActive = true
        },
        new()
        {
            Cle = Cles.AnnulationDouceAuditAdmin,
            Nom = "Annulation douce avec conservation d'audit (vs suppression directe)",
            Description = "Recommande l'annulation traçable des activités comportant des inscrits au lieu d'une suppression définitive.",
            Categorie = "Administration",
            IconeCss = "bi-shield-check",
            OrdreAffichage = 29,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ModeSombreAdmin,
            Nom = "Commutateur Mode Sombre dans l'espace gestionnaire",
            Description = "Affiche le bouton lune/soleil permettant aux gestionnaires de basculer l'administration en thème sombre.",
            Categorie = "Administration",
            IconeCss = "bi-moon-fill",
            OrdreAffichage = 30,
            EstActive = true
        },
        new()
        {
            Cle = Cles.ComptesDemoMultiRolesAdmin,
            Nom = "Boutons de connexion rapide multi-rôles (Admin / Gestionnaire / Modérateur)",
            Description = "Affiche l'encadré de sélection rapide des rôles de démonstration sur la page de connexion gestionnaire.",
            Categorie = "Administration",
            IconeCss = "bi-person-badge",
            OrdreAffichage = 31,
            EstActive = true
        }
    };

    /// <summary>
    /// Charge (et garantit) tous les paramètres depuis la base de données.
    /// </summary>
    public async Task<List<ParametreFonctionnalite>> ObtenirTousAsync()
    {
        try
        {
            await AssurerDonneesInitialesAsync();
            var liste = await _dbContext.ParametresFonctionnalites
                .AsNoTracking()
                .OrderBy(p => p.OrdreAffichage)
                .ThenBy(p => p.Id)
                .ToListAsync();

            _cacheLocal = liste.ToDictionary(p => p.Cle, p => p.EstActive, StringComparer.OrdinalIgnoreCase);
            return liste;
        }
        catch
        {
            var defaut = ObtenirCatalogueParDefaut().ToList();
            _cacheLocal = defaut.ToDictionary(p => p.Cle, p => p.EstActive, StringComparer.OrdinalIgnoreCase);
            return defaut;
        }
    }

    /// <summary>
    /// Charge le dictionnaire des états en mémoire pour les composants Blazor.
    /// </summary>
    public async Task<Dictionary<string, bool>> ChargerEtatAsync(bool forcerRechargement = false)
    {
        if (!forcerRechargement && _cacheLocal != null)
            return _cacheLocal;

        await ObtenirTousAsync();
        return _cacheLocal ?? new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Vérifie rapidement si une fonctionnalité est activée (actif par défaut si clé absente).
    /// </summary>
    public bool EstActive(string cle)
    {
        if (_cacheLocal == null)
        {
            try
            {
                var p = _dbContext.ParametresFonctionnalites.AsNoTracking()
                    .FirstOrDefault(x => x.Cle == cle);
                if (p != null)
                {
                    return p.EstActive;
                }
            }
            catch
            {
                return true;
            }
            return true;
        }

        return !_cacheLocal.TryGetValue(cle, out var actif) || actif;
    }

    /// <summary>
    /// Active ou désactive une fonctionnalité spécifique et consigne l'action au journal d'audit.
    /// </summary>
    public async Task<(bool Succes, string Message)> BasculerAsync(string cle, bool estActive, string? auteurAdmin = null)
    {
        await AssurerDonneesInitialesAsync();
        var entite = await _dbContext.ParametresFonctionnalites.FirstOrDefaultAsync(p => p.Cle == cle);
        if (entite == null)
        {
            return (false, $"Fonctionnalité introuvable : {cle}");
        }

        entite.EstActive = estActive;
        entite.DateMiseAJour = DateTime.UtcNow;

        _dbContext.LogsAudit.Add(new LogAudit
        {
            Action = "Paramétrage Fonctionnalité",
            EntiteConcernee = "ParametreFonctionnalite",
            EntiteId = entite.Id,
            Auteur = string.IsNullOrWhiteSpace(auteurAdmin) ? "Administrateur" : auteurAdmin,
            DateAction = DateTime.UtcNow,
            Details = $"Fonctionnalité « {entite.Nom} » ({entite.Cle}) {(estActive ? "ACTIVÉE" : "DÉSACTIVÉE")}."
        });

        await _dbContext.SaveChangesAsync();
        _cacheLocal = null;
        NotifierChangementGlobal();

        return (true, $"« {entite.Nom} » a été {(estActive ? "activée" : "désactivée")}.");
    }

    /// <summary>
    /// Active ou désactive en lot toutes les fonctionnalités (ou celles d'une catégorie donnée).
    /// </summary>
    public async Task<int> DefinirEtatGlobalAsync(bool estActive, string? categorie = null, string? auteurAdmin = null)
    {
        await AssurerDonneesInitialesAsync();
        var requete = _dbContext.ParametresFonctionnalites.AsQueryable();
        if (!string.IsNullOrWhiteSpace(categorie))
        {
            requete = requete.Where(p => p.Categorie == categorie);
        }

        var cibles = await requete.ToListAsync();
        var maintenant = DateTime.UtcNow;
        int modifies = 0;

        foreach (var item in cibles)
        {
            if (item.EstActive != estActive)
            {
                item.EstActive = estActive;
                item.DateMiseAJour = maintenant;
                modifies++;
            }
        }

        if (modifies > 0)
        {
            _dbContext.LogsAudit.Add(new LogAudit
            {
                Action = "Paramétrage Global",
                EntiteConcernee = "ParametreFonctionnalite",
                EntiteId = 0,
                Auteur = string.IsNullOrWhiteSpace(auteurAdmin) ? "Administrateur" : auteurAdmin,
                DateAction = maintenant,
                Details = $"{modifies} fonctionnalité(s) {(estActive ? "activée(s)" : "désactivée(s)")}" +
                          (string.IsNullOrWhiteSpace(categorie) ? " sur l'ensemble du portail." : $" dans la catégorie « {categorie} ».")
            });

            await _dbContext.SaveChangesAsync();
            _cacheLocal = null;
            NotifierChangementGlobal();
        }

        return modifies;
    }

    private async Task AssurerDonneesInitialesAsync()
    {
        var existantes = await _dbContext.ParametresFonctionnalites
            .Select(p => p.Cle)
            .ToListAsync();
        var set = new HashSet<string>(existantes, StringComparer.OrdinalIgnoreCase);

        bool ajouts = false;
        foreach (var def in ObtenirCatalogueParDefaut())
        {
            if (!set.Contains(def.Cle))
            {
                _dbContext.ParametresFonctionnalites.Add(def);
                ajouts = true;
            }
        }

        if (ajouts)
        {
            await _dbContext.SaveChangesAsync();
        }
    }

    private static void NotifierChangementGlobal()
    {
        try
        {
            OnParametresModifiesGlobale?.Invoke();
        }
        catch { }
    }
}
