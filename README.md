# Portail SaaS d'Engagement Citoyen — Ville de Trois-Rivières

Application Web de gestion des activités communautaires, culturelles et citoyennes conçue pour la **Ville de Trois-Rivières**, développée dans le cadre du cours **Projet d'intégration Phase I (420-517-RI)** au **Cégep de Trois-Rivières** par l'équipe **TriNova V3R**.

---

## Vue d'ensemble du système

La plateforme centralise la découverte d'activités municipales et l'inscription en ligne sans friction tout en offrant aux équipes de la Ville une console d'administration complète, conforme à la **Loi 25 du Québec** sur la protection des renseignements personnels et aux normes d'accessibilité **WCAG 2.1 niveau AA**.

### Fonctionnalités principales

#### Parcours Citoyen
* **Catalogue et recherche multicritère :** Recherche textuelle en direct, filtres par thématiques et quartiers, plages de dates prédéfinies ou personnalisées (`Du / Au`) et tri par proximité géographique (formule de Haversine).
* **Cartographie interactive :** Visualisation géolocalisée des activités et points de rassemblement (stationnement, accès PMR, transport en commun STTR) via OpenStreetMap / Leaflet.
* **Inscription individuelle ou familiale :** Réservation sécurisée avec maintien temporaire de place de 20 minutes, prise en charge multi-places (`« 4 personnes et plus »`) et saisie des besoins particuliers (mobilité réduite, allergies).
* **File d'attente intelligente (ordre d'arrivée) :** Attribution automatique des places libérées avec notification par courriel (`IEmailService`) et désinscription autonome en un clic via jeton sécurisé (`GUID`).
* **Mon Espace Citoyen et billetterie numérique :** Accès sécurisé par mot de passe, billet numérique vérifiable avec code `PASS` et code QR SVG (sans exposition de renseignements personnels), téléchargement PNG, impression PDF dédiée et exportation calendrier iCalendar (`.ics`).
* **Évaluations anonymes et accessibilité :** Avis postactivité (1 à 5 étoiles) publiés sans nom ni courriel après validation de présence, mode sombre persistant, contraste élevé, ajustement de taille de police, bilinguisme FR/EN configurable et centre d'aide contextuelle.

#### Console Administrative et Multi-locataires (SaaS)
* **Authentification multi-rôles :** Gestion des accès via cookies HttpOnly (`V3R.Admin.Auth`) et mots de passe hachés PBKDF2 (`Administrateur`, `Gestionnaire`, `Modérateur`).
* **Tableau de bord analytique :** 8 indicateurs temps réel (inscriptions, capacité totale, taux d'occupation global, présences pointées, activités complètes et files d'attente), Top 5 et ventilation sectorielle.
* **Guichet et contrôle d'accès terrain :** Recherche instantanée de billets par nom, prénom, courriel ou code `PASS` et pointage de présence en un clic (`Présent`, `Retard`, `Absent`).
* **Gestion du catalogue et exportation CSV :** Création, modification, programmation récurrente/ressources, annulation traçable (journal d'audit) et exportation CSV UTF-8 BOM (strictement limitée aux colonnes `Prénom,Nom` conformément à la Loi 25).
* **Paramétrage dynamique (31 modules) :** Activation ou désactivation en temps réel de chaque fonctionnalité citoyenne et administrative depuis `/admin/parametres`, avec interface mobile adaptative (`AdminNavbar`).

---

## Architecture logicielle (.NET 8)

La solution `EngagementCitoyen.sln` est structurée en cinq modules découplés :

```text
src/
├── 01_BACKEND_ET_DATABASE/        # Entités EF Core, AppDbContext, Contrôleurs REST, Tâches de fond Loi 25 & Hold
├── 02_DESIGN_ET_ACCESSIBILITE/    # Directives ergonomiques WCAG 2.1 AA et charte visuelle
├── 03_FRONTEND_CITOYEN/           # Application Blazor Interactive Server (.NET 8), composants UI & wwwroot
├── 04_ADMIN_ET_INTEGRATIONS/      # Authentification Admin, service d'administration, export CSV et SMTP résilient
└── 05_TESTS/                      # Suite automatisée xUnit (179 tests unitaires et d'intégration)
```

---

## Modèle relationnel de la base de données (SQLite / Entity Framework Core)

Le schéma relationnel défini dans `AppDbContext.cs` s'appuie sur **8 tables** assurant l'isolation multi-locataires (SaaS), l'intégrité des réservations, la configuration dynamique et la traçabilité Loi 25 :

```mermaid
erDiagram
    ORGANISATIONS ||--o{ ACTIVITES : "héberge"
    ACTIVITES ||--o{ INSCRIPTIONS : "reçoit"
    CITOYENS ||--o{ INSCRIPTIONS : "effectue"

    ORGANISATIONS {
        int Id PK
        string Nom
        string CodeSlug UK
        string Description
        string LogoUrl
        string CouleurPrimaire
        string PlanAbonnement
        bool EstActif
        string CourrielContact
    }

    ACTIVITES {
        int Id PK
        int OrganisationId FK "Nullable, ON DELETE SET NULL"
        string Titre "Max 100"
        string Description
        datetime DateHeure
        datetime DateFin
        string Lieu "Max 255"
        int CapaciteMax
        int Statut "0=Ouverte, 1=Complète, 2=Annulée, 3=Passée"
        string ImageRef
        string Tags
        double Latitude
        double Longitude
        string MaterielRequis
    }

    CITOYENS {
        int Id PK
        string Nom "Max 100 (Anonymisé à J+30)"
        string Prenom "Max 100 (Anonymisé à J+30)"
        string Courriel UK
        string Telephone
        string MotDePasseHash
        datetime DateCreation
    }

    INSCRIPTIONS {
        int Id PK
        int ActiviteId FK "ON DELETE CASCADE"
        int CitoyenId FK "Nullable, ON DELETE RESTRICT"
        datetime DateInscription
        datetime DateExpiration
        int Statut "0=EnAttente, 1=Confirmée, 2=Annulée, 3=ListeAttente, 4=Expirée"
        string ReservationToken UK
        string JetonAnnulation UK
        int NombrePlaces "1 à 4"
        string BesoinsParticuliers "PMR, allergies"
        string StatutPresence "Inscrit, Présent, Absent, Retard"
    }

    UTILISATEURS {
        int Id PK
        string Identifiant UK "Max 150"
        string MotDePasseHash "PBKDF2"
        string Role "Admin, Gestionnaire, Moderateur"
    }

    LOGSAUDIT {
        int Id PK
        string Action "Max 100 (inclut évaluations anonymes)"
        string EntiteConcernee
        int EntiteId
        string Details
        datetime DateAction IX
        string Auteur
    }

    SUGGESTIONSCITOYENNES {
        int Id PK
        string Titre "5 à 150"
        string Description "10 à 1000"
        string Categorie
        string Quartier
        int NombreVotes
        datetime DateCreation
        bool EstApprouvee
    }

    PARAMETRESFONCTIONNALITES {
        int Id PK
        string Cle UK "Max 80 (31 interrupteurs)"
        string Nom "Max 140"
        string Description
        string Categorie
        string IconeCss
        int OrdreAffichage
        bool EstActive
        datetime DateMiseAJour
    }
```

### Règles de persistance et conformité Loi 25
* **Indexation :** Index uniques sur `Organisations.CodeSlug`, `Citoyens.Courriel`, `Inscriptions.ReservationToken`, `Inscriptions.JetonAnnulation`, `Utilisateurs.Identifiant` et `ParametresFonctionnalites.Cle` ; index composite sur `Inscriptions (ActiviteId, CitoyenId)` ; index chronologique sur `LogsAudit.DateAction`.
* **Rétention automatisée (`TacheRetentionLoi25`) :** Anonymisation irréversible des renseignements nominatifs 30 jours après la date de fin des activités.
* **Nettoyage des réservations (`TacheNettoyageReservations`) :** Libération automatique toutes les 60 secondes des gels temporaires expirés (20 minutes) et promotion immédiate du premier citoyen en file d'attente.

---

## Démarrage et installation (environnement externe)

### Prérequis
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Aucune configuration de base de données externe ou de serveur SMTP payant n'est requise : la base SQLite locale et le jeu de données de démonstration réalistes sont générés automatiquement au premier lancement.

### Lancement rapide

* **Windows (double-clic ou invite de commandes) :**
  Exécuter `lancer.bat` à la racine du dépôt. Le script vérifie le SDK .NET, compile la solution et ouvre automatiquement le portail sur `http://localhost:5229`.

* **Linux / macOS / Ligne de commande :**
  ```bash
  git clone https://github.com/EsdrasKoami/Livrables.git
  cd Livrables
  dotnet test EngagementCitoyen.sln -c Release
  dotnet run --project src/03_FRONTEND_CITOYEN
  ```

### Points d'accès locaux
* **Portail Citoyen :** `http://localhost:5229`
* **Console d'Administration :** `http://localhost:5229/admin`
* **Documentation OpenAPI / Swagger :** `http://localhost:5229/swagger`

### Comptes de démonstration préconfigurés
| Profil | Identifiant | Mot de passe | Permissions |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@v3r.net` | `Admin123!` | Accès complet (incluant `/admin/parametres`) |
| **Gestionnaire** | `gestionnaire@v3r.net` | `Admin123!` | Gestion du catalogue d'activités, participants et guichet |
| **Modérateur** | `moderateur@v3r.net` | `Admin123!` | Consultation du tableau de bord, sondages et pointage terrain |
| **Citoyen (démo)** | `jean.tremblay@v3r.net` | `Citoyen123!` | Espace personnel, billets numériques QR et évaluations |

---

## Qualité logicielle et tests automatisés

La solution intègre une suite complète de **179 tests automatisés xUnit** couvrant le calcul de capacité, les files d'attente, la concurrence, les règles H-24 et Loi 25, l'exportation CSV UTF-8 BOM, la recherche vectorielle et les 31 interrupteurs de fonctionnalités :

```bash
dotnet test EngagementCitoyen.sln -c Release
```

Résultat vérifié : **179 tests réussis, 0 échec, 0 test ignoré** et **0 avertissement de compilation**.

---

## Équipe de réalisation — TriNova V3R (Automne 2026)

| Membre | Identifiant GitHub | Rôle principal |
| :--- | :--- | :--- |
| **Esdras Amedjiko** | `@EsdrasKoami` | Tech Lead, architecture Backend .NET 8 / EF Core, sécurité Loi 25 et paramétrage dynamique |
| **Keren Lilia Bombo** | `@liliakeren08` | Scrum Master, interface Frontend Blazor, UI/UX, bilinguisme et réactivité mobile |
| **Émile Raphaël Ntefack** | `@Emile2329015` | Normes graphiques WCAG 2.1 AA, typographie, gestion Jira, médias et qualité du français |
| **Jérémy Beausoleil** | `@Retsnow` | Socle initial d'administration, gestion des activités/participants, cookies d'authentification et QA |
