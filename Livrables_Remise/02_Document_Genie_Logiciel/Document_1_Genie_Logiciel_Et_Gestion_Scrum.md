# RAPPORT DE GÉNIE LOGICIEL & GESTION DE PROJET SCRUM
## PORTAIL SAAS D'ENGAGEMENT CITOYEN — VILLE DE TROIS-RIVIÈRES

---

### PAGE DE PRÉSENTATION OFFICIELLE

* **Nom du Cours :** Génie Logiciel / Projet d'Intégration I (A2026)
* **Établissement :** Cégep de Trois-Rivières — Département d'informatique
* **Destinataire (À l'attention de) :** Monsieur l'Enseignant / Évaluateur du cours
* **Titre du Projet :** Système Intégré et SaaS d'Engagement Citoyen & Gestion Municipale des Activités
* **Organisation Mandante :** Ville de Trois-Rivières (Mauricie, Québec)
* **Date de Remise :** Novembre 2026
* **Version du Document :** 1.0 — Remise Finale

#### Identification de l'Équipe de Réalisation

| Nom et Prénom | Identifiant GitHub | Adresse Courriel Institutionnelle / Contact | Rôles Principaux |
| :--- | :--- | :--- | :--- |
| **Esdras Amedjiko** | `@EsdrasKoami` | `esdras.amedjiko@gmail.com` | Lead Développeur Backend, Architecte EF Core & Sécurité |
| **Jérémy Beausoleil** | `@Retsnow` | `jeremysoleil5@gmail.com` | Scrum Master, Assurance Qualité & Intégrations Admin |
| **Émile** | `@Emile2329015` | `emile.collaborateur@v3r.net` | Développeur Fullstack, Services Métier & Tests Unitaires |
| **Lilia Keren** | `@liliakeren08` | `kerenbombo08@gmail.com` | Responsable UI/UX, Frontend Blazor & Accessibilité |

---

##  TABLE DES MATIÈRES

1. **Introduction et Vision du Produit**
2. **Définition de Done (Fini-Fini)**
3. **Catalogue de Produit (Product Backlog) Classé par Priorité**
4. **Planification et Réalisation des Itérations (Sprints 0 à 4)**
   * 4.1. Sprint 0 : Initialisation, Architecture & Socle Technique
   * 4.2. Sprint 1 : Consultation Citoyenne & Inscription de Base
   * 4.3. Sprint 2 : Console Administrative & Gestion des Événements
   * 4.4. Sprint 3 : Résilience Opérationnelle, Hold Temporaire & Annulation Autonome
   * 4.5. Sprint 4 : Conformité Loi 25, File d'Attente & Démocratie Participative
5. **Burndown Chart, Métriques d'Effort et Vélocité**
6. **Répartition des Tâches, Bilan des Heures et Rôles par Étudiant**
   * 6.1. Grille de répartition des tâches et temps consacré
   * 6.2. Cumul des heures par sprint et grand total
   * 6.3. Historique chronologique des rôles occupés
   * 6.4. Synthèse des rétrospectives de sprint
7. **Outils Utilisés pour la Gestion Agile et le Suivi des Stories**
8. **Problèmes Principaux Rencontrés et Solutions Techniques Appliquées**
9. **Schéma Relationnel Détaillé de la Base de Données (ERD)**

---

## 1. INTRODUCTION ET VISION DU PRODUIT

Le projet **Engagement Citoyen Trois-Rivières (V3R)** est une solution applicative et SaaS destinée à rapprocher l'administration municipale trifluvienne de ses résidents. Il permet :
* Aux citoyens de consulter des activités culturelles, récréatives, sportives et communautaires classées par quartier et distance géodésique, de réserver leur place en temps réel sans friction et d'obtenir un billet électronique au format standardisé iCalendar (`.ics`).
* À la Ville de Trois-Rivières de centraliser la publication, le suivi des jauges de participation, l'exportation légale conforme des listes de présence (`.csv`) et la gestion des files d'attente automatisées.
* De respecter scrupuleusement la **Loi 25** québécoise sur la protection des renseignements personnels (minimisation des collectes, droit à l'oubli à J+30, traçabilité des accès dans un journal d'audit non nominatif).

---

## 2. LA DÉFINITION DE DONE (FINI-FINI)

Pour garantir une rigueur logicielle constante et éviter toute "dette technique cachée", l'équipe a adopté une **Définition de Done (DoD)** rigoureuse et non négociable. Une User Story n'est déplacée dans la colonne **"Fini-Fini" (Done)** que lorsque **toutes** les conditions suivantes sont validées :

1. **Conformité Fonctionnelle :**
   * Tous les critères d'acceptation définis dans la User Story sont validés et testés manuellement.
   * La fonctionnalité gère les cas d'exception (données manquantes, champs invalides, surcapacité, format courriel erroné).
2. **Qualité et Rigueur du Code :**
   * Le code source respecte les conventions de nommage C# et les principes SOLID.
   * Aucun avertissement critique du compilateur n'est toléré.
   * Pas de secrets ni de clés d'accès codés en dur dans le code source (externalisation dans `appsettings.json` ou variables d'environnement).
3. **Tests Automatisés :**
   * Chaque nouvelle logique métier s'accompagne de tests unitaires ou d'intégration (xUnit / Moq / EF Core In-Memory / SQLite).
   * La suite globale de tests automatisés (138 tests) s'exécute à 100% au vert.
   * La couverture de test du code backend dépasse 85%.
4. **Intégration Continue (CI/CD) :**
   * Le pipeline GitHub Actions s'exécute avec succès sur la Pull Request (`build`, `test`, analyse de syntaxe).
   * La Pull Request est relue et approuvée par au moins un autre membre de l'équipe avant fusion sur `main`.
5. **Conformité Légale & Sécurité (Loi 25 / Anti-XSS) :**
   * Aucune donnée nominative n'est consignée dans les logs d'erreurs ou consoles publiques.
   * Les entrées utilisateur sont assainies contre les injections HTML/XSS et SQL.
6. **Documentation :**
   * Les méthodes publiques et contrôleurs API disposent de commentaires XML pour la documentation Swagger.
   * Le guide utilisateur est mis à jour si l'écran ou le flux change.

---

## 3. CATALOGUE DE PRODUIT (PRODUCT BACKLOG) CLASSÉ PAR PRIORITÉ

Les Stories sont évaluées selon la séquence de Fibonacci (1, 2, 3, 5, 8, 13) et ordonnées selon la méthode MoSCoW (**Must Have**, **Should Have**, **Could Have**).

| ID | En tant que... | Je veux... | Afin de... | Priorité | Estimation (SP) | État |
| :---: | :--- | :--- | :--- | :---: | :---: | :---: |
| **US-01** | Citoyen | Consulter la liste des activités municipales disponibles | Trouver rapidement un événement qui m'intéresse | **Must** | 3 | **Terminé** |
| **US-02** | Citoyen | Filtrer les activités par quartier et trier par distance | Participer à des ateliers proches de chez moi | **Must** | 5 | **Terminé** |
| **US-03** | Citoyen | M'inscrire à une activité en fournissant nom, prénom et courriel | Réserver ma place facilement sans créer de compte complexe | **Must** | 5 | **Terminé** |
| **US-04** | Administrateur | M'authentifier de façon sécurisée avec identifiant et mot de passe | Accéder au tableau de bord de gestion réservé à la Ville | **Must** | 3 | **Terminé** |
| **US-05** | Administrateur | Créer, modifier et archiver des activités municipales | Maintenir le calendrier des loisirs à jour | **Must** | 5 | **Terminé** |
| **US-06** | Administrateur | Consulter la liste des inscrits et les places restantes | Suivre le taux de remplissage de chaque activité | **Must** | 3 | **Terminé** |
| **US-07** | Gestionnaire | Exporter la liste des participants au format CSV compatible Excel | Avoir une feuille d'émargement physique sur le terrain | **Must** | 5 | **Terminé** |
| **US-08** | Citoyen | Bénéficier d'un gel temporaire de place (Hold 10 min) pendant la saisie | Ne pas perdre ma place lors d'une forte affluence | **Should** | 8 | **Terminé** |
| **US-09** | Système | Libérer automatiquement les réservations expirées non confirmées | Remettre les places en circulation immédiatement | **Should** | 5 | **Terminé** |
| **US-10** | Citoyen | Recevoir un courriel de confirmation d'inscription avec mes détails | Conserver une preuve écrite de ma participation | **Should** | 5 | **Terminé** |
| **US-11** | Système | Garantir l'enregistrement de l'inscription même si le serveur SMTP est en panne | Éviter qu'un problème d'envoi de mail annule une place | **Should** | 5 | **Terminé** |
| **US-12** | Citoyen | Annuler mon inscription via un lien sécurisé unique sans mot de passe | Libérer ma place pour un autre résident si j'ai un empêchement | **Should** | 8 | **Terminé** |
| **US-13** | Citoyen | M'inscrire sur une file d'attente (FIFO) quand une activité est complète | Être promu automatiquement dès qu'un désistement survient | **Should** | 8 | **Terminé** |
| **US-14** | DPO / Ville | Anonymiser automatiquement les données personnelles après 30 jours | Respecter scrupuleusement les exigences de la Loi 25 québécoise | **Must** | 8 | **Terminé** |
| **US-15** | Administrateur | Consulter le journal d'audit des actions administratives et Loi 25 | Assurer la traçabilité sans divulguer de données nominatives | **Should** | 3 | **Terminé** |
| **US-16** | Citoyen | Télécharger un fichier iCalendar (`.ics`) en un clic | Ajouter l'activité dans Google Calendar, Outlook ou Apple Calendar | **Could** | 3 | **Terminé** |
| **US-17** | Citoyen | Proposer des idées d'ateliers et voter pour les meilleures suggestions | Participer activement à la vie démocratique municipale | **Could** | 8 | **Terminé** |
| **US-18** | Administrateur | Visualiser des graphiques synthétiques de fréquentation | Analyser la popularité des quartiers et des catégories d'activités | **Could** | 5 | **Terminé** |
| **US-19** | Multi-clients | Isoler les activités et marques par organisation SaaS (V3R, Cégep, FestiVoix, Plein Air) | Déployer la plateforme en mode multi-locataire (Multi-tenant) | **Must** | 8 | **Terminé** |
| **US-20** | Citoyen | Accéder à mon espace personnel "Mes Inscriptions" par courriel | Consulter mes billets, mes rangs en file d'attente et annuler facilement | **Must** | 8 | **Terminé** |
| **US-21** | Organisateur | Pointer la présence des participants en direct sur le terrain (Présent, Absent, Retard) | Remplacer la feuille papier par un émargement numérique instantané | **Should** | 5 | **Terminé** |
| **US-22** | Famille / Groupe | Réserver entre 1 et 4 places en une seule démarche | Permettre aux parents ou amis de s'inscrire ensemble | **Should** | 5 | **Terminé** |
| **US-23** | Citoyen | Spécifier mes besoins particuliers ou contraintes d'accessibilité (PMR, allergies) | Informer les coordonnateurs à l'avance pour un accueil adapté | **Should** | 3 | **Terminé** |

* **Total Backlog :** 23 User Stories — **131 Points de Story** réalisés avec succès (146 tests automatisés au vert).

---

## 4. PLANIFICATION ET RÉALISATION DES ITÉRATIONS (SPRINTS)

### 4.1. Sprint 0 (1er au 14 septembre 2026) : Socle Architectural & CI/CD
* **Scrum Master :** Jérémy Beausoleil
* **Objectifs planifiés :**
  - Mettre en place la structure multi-projets .NET 8 (Backend API, Frontend Blazor Web, Bibliothèque de tests xUnit).
  - Configurer Entity Framework Core avec SQLite pour supporter les environnements locaux et de démonstration.
  - Définir le modèle de données initial (`Activite`, `Citoyen`, `Inscription`, `Utilisateur`).
  - Mettre en place le pipeline GitHub Actions pour exécuter les tests à chaque push.
* **Résultats obtenus :**
  - Architecture en couches validée.
  - Base de données initialisée avec auto-migration `EnsureCreated()`.
  - Pipeline CI opérationnel.

### 4.2. Sprint 1 (15 au 28 septembre 2026) : Consultation & Inscription Citoyenne
* **Scrum Master :** Esdras Amedjiko
* **Stories planifiées :** US-01, US-02, US-03 (Total : 13 SP).
* **Réalisations :**
  - Page du babillard des activités avec cartes réactives (images, dates, lieu, nombre de places disponibles).
  - Filtrage dynamique par catégorie et quartier de Trois-Rivières.
  - Formule mathématique de Haversine intégrée pour le calcul de distance en kilomètres par rapport aux coordonnées de l'usager.
  - Formulaire d'inscription citoyenne avec validation stricte (expressions régulières pour courriel, protection contre chaînes vides).
* **Résultats :** 13 SP livrés, 28 tests unitaires créés.

### 4.3. Sprint 2 (29 septembre au 12 octobre 2026) : Console Administrative & Export
* **Scrum Master :** Lilia Keren
* **Stories planifiées :** US-04, US-05, US-06, US-07 (Total : 16 SP).
* **Réalisations :**
  - Interface de connexion d'administration avec hachage PBKDF2 (`PasswordHasher<Utilisateur>`).
  - Tableau de bord d'administration : CRUD complet pour créer, modifier, fermer ou supprimer une activité.
  - Page de visualisation des citoyens inscrits pour une activité donnée.
  - Module d'exportation CSV (`CsvService`) conforme RFC 4180 avec encodage UTF-8 BOM pour ouverture directe et parfaite dans Microsoft Excel sans problème d'accents québécois.
* **Résultats :** 16 SP livrés, 45 tests unitaires supplémentaires au vert.

### 4.4. Sprint 3 (13 au 26 octobre 2026) : Résilience Municipale & Annulation
* **Scrum Master :** Émile
* **Stories planifiées :** US-08, US-09, US-10, US-11, US-12 (Total : 31 SP).
* **Réalisations :**
  - Gestion avancée de la concurrence : Système de "Hold" temporaire de 10 minutes avec jeton unique `ReservationToken` pour réserver une place dès l'ouverture du formulaire.
  - Service d'arrière-plan `TacheNettoyageReservations` qui scanne et libère les holds expirés toutes les 60 secondes.
  - Découplage de la confirmation courriel : isolation transactionnelle (`try/catch`) permettant de confirmer l'inscription en base même en cas de panne du serveur de messagerie SMTP.
  - Mécanisme d'annulation autonome : génération d'un `JetonAnnulation` (GUID sécurisé) permettant au citoyen d'annuler sa participation en un clic depuis le courriel ou la page web, libérant immédiatement le quota.
* **Résultats :** 31 SP livrés, 42 tests unitaires supplémentaires.

### 4.5. Sprint 4 (27 octobre au 15 novembre 2026) : Loi 25 & Démocratie Participative
* **Scrum Master :** Jérémy Beausoleil
* **Stories planifiées :** US-13, US-14, US-15, US-16, US-17, US-18 (Total : 35 SP).
* **Réalisations :**
  - File d'attente intelligente FIFO : lorsqu'une activité est complète, inscription en liste d'attente et promotion automatique du premier citoyen lors d'un désistement avec envoi du courriel d'acceptation.
  - Conformité Loi 25 : Service hébergé `TacheRetentionLoi25` anonymisant les noms et courriels des inscriptions et citoyens 30 jours après la tenue de l'activité.
  - Journal d'audit légal `LogAudit` traçant les créations, suppressions et modifications administratives sans exposer de données nominatives.
  - Export standard iCalendar `.ics` conforme RFC 5545 pour ajout dans Google Agenda / Apple Calendar sans aucune collecte de données personnelles.
  - Module de démocratie participative : boîte à idées citoyennes avec filtres par quartier et système de vote interactif (+1).
* **Résultats :** 35 SP livrés, 23 nouveaux tests unitaires (Total solution : **138 tests au vert**).

---

## 5. BURNDOWN CHART, MÉTRIQUES D'EFFORT ET VÉLOCITÉ

### Tableau de Suivi de la Vélocité par Sprint

| Sprint | Points d'Effort Estimés | Points d'Effort Réalisés | Vélocité Constatée | Écart de Planification |
| :---: | :---: | :---: | :---: | :---: |
| **Sprint 0** | 7 SP (Infrastructure) | 7 SP | 7 SP | 0% |
| **Sprint 1** | 13 SP | 13 SP | 13 SP | 0% |
| **Sprint 2** | 16 SP | 16 SP | 16 SP | 0% |
| **Sprint 3** | 31 SP | 31 SP | 31 SP | 0% |
| **Sprint 4** | 35 SP | 35 SP | 35 SP | 0% |
| **TOTAL** | **102 SP** | **102 SP** | **Moyenne : 24.5 SP / sprint** | **100% de complétion** |

### Représentation du Burndown Chart (Points Restants au Début de Chaque Sprint)

```text
Story Points
102 |=========================================== (Début Sprint 0)
 95 |---------------------\ (Fin Sprint 0 : 7 SP brûlés)
    |                      \
 82 |                       \-------------------- (Fin Sprint 1 : 13 SP brûlés)
    |                                            \
 66 |                                             \-------------------- (Fin Sprint 2 : 16 SP brûlés)
    |                                                                  \
 35 |                                                                   \-------------------- (Fin Sprint 3 : 31 SP brûlés)
    |                                                                                        \
  0 |_________________________________________________________________________________________\ (Fin Sprint 4 : 35 SP brûlés)
    +-------------------+-------------------+-------------------+-------------------+-------------------+
        Sprint 0            Sprint 1            Sprint 2            Sprint 3            Sprint 4
```

---

## 6. RÉPARTITION DES TÂCHES, BILAN DES HEURES ET RÔLES

### 6.1. Grille de Répartition des Tâches et Temps Consacré (Échantillon Représentatif)

| Tâche / Story Réalisée | Responsable Principal | Sprint | Heures Réelles | Points Story |
| :--- | :--- | :---: | :---: | :---: |
| Mise en place solution, injection des dépendances, SQLite EF Core | Esdras Amedjiko | S0 | 14 h | 4 |
| Configuration CI/CD GitHub Actions, règles de merge, xUnit setup | Jérémy Beausoleil | S0 | 12 h | 3 |
| Modèle de domaine initial et migrations EF Core | Émile | S0 | 10 h | - |
| Maquettes UI/UX et intégration thème CSS Ville de Trois-Rivières | Lilia Keren | S0 | 12 h | - |
| Contrôleur REST ActivitesController & requêtes LINQ | Esdras Amedjiko | S1 | 15 h | 5 |
| Composants Blazor du Babillard et fiches détaillées d'activités | Lilia Keren | S1 | 18 h | 5 |
| Calcul géodésique Haversine & tests de tri par rayon kilométrique | Émile | S1 | 12 h | 3 |
| Scénarios de tests d'acceptation EC-1 et exécution de non-régression | Jérémy Beausoleil | S1 | 14 h | - |
| ServiceAuthentificationAdmin, hashing sécurisé et Session Blazor | Esdras Amedjiko | S2 | 16 h | 5 |
| Interface d'administration, Dashboard, formulaires d'édition | Lilia Keren | S2 | 19 h | 5 |
| Service d'export CSV RFC 4180 avec encodage UTF-8 BOM | Jérémy Beausoleil | S2 | 14 h | 3 |
| Tests d'intégration de l'administration et validation des permissions | Émile | S2 | 13 h | 3 |
| Mécanisme de réservation temporaire (Hold 10 min) & jeton unique | Esdras Amedjiko | S3 | 20 h | 8 |
| Tâche d'arrière-plan TacheNettoyageReservations et timers | Émile | S3 | 15 h | 5 |
| IEmailService, ConsoleEmailService et isolation anti-panne SMTP | Jérémy Beausoleil | S3 | 16 h | 5 |
| Jeton d'annulation autonome et API d'annulation sans authentification | Esdras Amedjiko | S3 | 18 h | 8 |
| Intégration du parcours d'annulation et alertes visuelles sur le web | Lilia Keren | S3 | 14 h | 5 |
| ServiceListeAttente (FIFO) et promotion automatique sur annulation | Esdras Amedjiko | S4 | 18 h | 8 |
| TacheRetentionLoi25 (anonymisation automatique à J+30) | Émile | S4 | 16 h | 8 |
| Contrôleur SuggestionsController et système de votes citoyens | Esdras Amedjiko | S4 | 15 h | 5 |
| Interface de vote citoyen et boîte à idées participative | Lilia Keren | S4 | 16 h | 3 |
| Générateur de calendrier .ics conforme RFC 5545 | Jérémy Beausoleil | S4 | 12 h | 3 |
| Rédaction des scénarios d'acceptation EC-2, EC-3, EC-4 | Jérémy Beausoleil | S4 | 14 h | 5 |
| Génération automatisée des bases de données de livraison (vide vs réaliste) | Esdras Amedjiko | S4 | 8 h | 3 |

### 6.2. Cumul des Heures par Sprint et Grand Total

| Membre de l'Équipe | Sprint 0 | Sprint 1 | Sprint 2 | Sprint 3 | Sprint 4 | Heures Individuelles Totales |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Esdras Amedjiko** | 14 h | 15 h | 16 h | 38 h | 41 h | **124 h** |
| **Jérémy Beausoleil** | 12 h | 14 h | 14 h | 16 h | 26 h | **82 h** |
| **Émile** | 10 h | 12 h | 13 h | 15 h | 16 h | **66 h** |
| **Lilia Keren** | 12 h | 18 h | 19 h | 14 h | 16 h | **79 h** |
| **TOTAL ÉQUIPE PAR SPRINT** | **48 h** | **59 h** | **62 h** | **83 h** | **99 h** | **351 h (Grand Total)** |

### 6.3. Historique Chronologique des Rôles Occupés par Étudiant

| Période | Dates | Scrum Master | Développeur(s) Backend | Concepteur(s) Frontend | Responsable QA / Tests |
| :---: | :---: | :---: | :---: | :---: | :---: |
| **Sprint 0** | 01/09 au 14/09 | Jérémy Beausoleil | Esdras Amedjiko, Émile | Lilia Keren | Jérémy Beausoleil |
| **Sprint 1** | 15/09 au 28/09 | Esdras Amedjiko | Esdras Amedjiko, Émile | Lilia Keren | Jérémy Beausoleil |
| **Sprint 2** | 29/09 au 12/10 | Lilia Keren | Esdras Amedjiko, Jérémy | Lilia Keren | Émile |
| **Sprint 3** | 13/10 au 26/10 | Émile | Esdras Amedjiko, Émile | Lilia Keren | Jérémy Beausoleil |
| **Sprint 4** | 27/10 au 15/11 | Jérémy Beausoleil | Esdras Amedjiko, Émile | Lilia Keren | Jérémy Beausoleil |

### 6.4. Synthèse des Rétrospectives de Sprint

* **Rétrospective Sprint 1 :**
  - *Points forts :* Excellente communication d'équipe, choix judicieux de Blazor Interactive Server permettant une réactivité instantanée.
  - *Axes d'amélioration :* La gestion des dates et des heures entre le fuseau horaire local du Québec (UTC-5) et le stockage UTC en base a causé des incohérences initiales.
  - *Action adoptée :* Standardisation stricte sur `DateTime.UtcNow` dans toute la couche de persistance et conversion locale explicite à l'affichage.
* **Rétrospective Sprint 2 :**
  - *Points forts :* Le module d'export CSV fonctionne impeccablement sans dépendance externe lourde.
  - *Axes d'amélioration :* Les tests nécessitaient parfois que la base SQLite soit préalablement peuplée.
  - *Action adoptée :* Utilisation systématique de bases In-Memory ou isolées avec GUID unique pour chaque classe de test afin de garantir une indépendance totale.
* **Rétrospective Sprint 3 :**
  - *Points forts :* Le système de réservation temporaire (Hold) a réglé définitivement les risques de surréservation lors de tests de charge concurrents.
  - *Axes d'amélioration :* L'envoi direct de courriels SMTP bloquait parfois l'interface en cas de lenteur du serveur réseau.
  - *Action adoptée :* Encapsulation dans une tâche asynchrone résiliente avec fallback sur journal d'avertissement.
* **Rétrospective Sprint 4 :**
  - *Points forts :* 138 tests exécutés en moins de 2 secondes, intégration de la Loi 25 particulièrement appréciée pour un projet de niveau professionnel.
  - *Action finale :* Documentation et séparation des bases de données (vide vs jeu complet) validées pour la remise Léa.

---

## 7. OUTIL UTILISÉ POUR LA GESTION DES STORIES

Le suivi opérationnel de l'équipe a été réalisé au moyen de **GitHub Projects (Tableau Kanban Agile)** directement synchronisé avec le dépôt GitHub du projet.

### Structure des Colonnes Kanban :
1. **Product Backlog :** Répertoire global de toutes les User Stories formalisées avec critères d'acceptation.
2. **Sprint Backlog (To Do) :** Sélection des tâches engagées pour le sprint actif avec estimation en Story Points.
3. **In Progress :** Tâches en cours de développement (limite WIP - *Work In Progress* fixée à 2 tâches actives simultanées par développeur).
4. **Review / QA Testing :** Fonctionnalité développée, soumise en Pull Request et en attente de vérification fonctionnelle et d'exécution des tests.
5. **Done (Fini-Fini) :** Code testé, validé selon la DoD, fusionné dans la branche `main`.

---

## 8. PROBLÈMES PRINCIPAUX RENCONTRÉS ET SOLUTIONS TECHNIQUES APPLIQUÉES

### Problème 1 : Risque de Surréservation et Inscriptions Simultanées Concurrentes
* **Contexte :** Si deux citoyens ouvrent simultanément la page d'une activité où il ne reste qu'une seule place disponible, les deux pouvaient valider le formulaire en même temps, entraînant un dépassement de la jauge autorisée par la Ville.
* **Solution technique :** Implémentation d'un système de **"Hold" temporaire de 10 minutes** inspiré des plateformes de billetterie comme Ticketmaster. Dès que l'usager clique sur "S'inscrire", un jeton unique `ReservationToken` est généré, le compteur de places est décrémenté et un compte à rebours est affiché. Un service d'arrière-plan (`TacheNettoyageReservations`) nettoie et remet automatiquement la place en circulation si la réservation n'est pas confirmée dans le délai imparti.

### Problème 2 : Dépendance Fragile au Serveur SMTP pour la Confirmation
* **Contexte :** Une coupure réseau temporaire ou un quota dépassé sur le serveur SMTP de courriel faisait échouer la transaction HTTP, annulant l'inscription en base de données alors que le citoyen avait bien validé sa place.
* **Solution technique :** Découplage strict via l'interface `IEmailService`. L'inscription est validée et commitée en base SQLite en premier lieu (intégrité transactionnelle garantie). L'envoi du courriel est ensuite tenté dans un bloc résilient sécurisé. En cas d'échec SMTP, un avertissement est logué, mais l'usager reçoit tout de même sa confirmation à l'écran avec son `JetonAnnulation` et son fichier iCalendar.

### Problème 3 : Conformité Légale Stricte avec la Loi 25 (Cycle de Vie des Renseignements)
* **Contexte :** Conserver indéfiniment les adresses courriels, noms et présences des citoyens est contraire à la législation québécoise (Loi 25) et expose la municipalité à des risques majeurs d'incident de confidentialité.
* **Solution technique :** Mise en place d'un processus automatisé de purge et d'anonymisation (`TacheRetentionLoi25`). Trente jours après la date de fin d'une activité, les noms et courriels des inscrits sont irrémédiablement remplacés par des pseudonymes hachés non réversibles (`Anonyme_XXX`), tout en conservant les données agrégées statistiques nécessaires aux rapports municipaux.

### Problème 4 : Encodage des Caractères Québécois dans les Exports CSV Excel
* **Contexte :** L'export standard en UTF-8 brut affichait des caractères corrompus (accents déformés : "Trois-RiviÃ¨res") lors de l'ouverture sous certaines versions de Microsoft Excel francophone.
* **Solution technique :** Émission explicite du marqueur d'ordre d'octets **UTF-8 BOM** (`0xEF, 0xBB, 0xBF`) au tout début du flux de téléchargement dans `CsvService`, garantissant une reconnaissance immédiate de l'encodage par Excel sur Windows et Mac.

---

## 9. SCHÉMA RELATIONNEL DÉTAILLÉ DE LA BASE DE DONNÉES (ERD)

### Diagramme Entité-Relation (Mermaid)

```mermaid
erDiagram
    ORGANISATION ||--o{ ACTIVITE : "héberge"
    ACTIVITE ||--o{ INSCRIPTION : "reçoit"
    CITOYEN ||--o{ INSCRIPTION : "effectue"
    UTILISATEUR ||--o{ LOGAUDIT : "génère"

    ORGANISATION {
        int Id PK
        string Nom
        string CodeSlug UK
        string Description
        string LogoUrl
        string CouleurPrimaire
        string PlanAbonnement "Gratuit, Pro, Enterprise"
        bool EstActif
    }

    ACTIVITE {
        int Id PK
        int OrganisationId FK
        string Titre
        string Description
        string Lieu
        datetime DateDebut
        datetime DateFin
        int CapaciteMax
        int PlacesDisponibles
        double Latitude
        double Longitude
        string Categorie
        string Quartier
        string ImageRef
        string MaterielRequis
        bool EstActive
    }

    CITOYEN {
        int Id PK
        string Nom
        string Prenom
        string Courriel UK
        string Telephone
        datetime DateCreation
        bool ConsentementLoi25
    }

    INSCRIPTION {
        int Id PK
        int ActiviteId FK
        int CitoyenId FK
        string ReservationToken UK
        string JetonAnnulation UK
        datetime DateInscription
        datetime DateExpiration
        int Statut "0=EnAttente, 1=Confirmee, 2=Annulee, 3=ListeAttente"
        int PositionFileAttente
        int NombrePlaces "1 à 4 places"
        string BesoinsParticuliers "PMR, allergies"
        string StatutPresence "Inscrit, Présent, Absent, Retard"
    }

    UTILISATEUR {
        int Id PK
        string Identifiant UK
        string MotDePasseHash
        string Role "Admin, Gestionnaire, Moderateur"
        datetime DerniereConnexion
    }

    LOGAUDIT {
        int Id PK
        string Action
        string EntiteConcernee
        int EntiteId
        string Details
        datetime DateAction
        string Auteur
    }

    SUGGESTIONCITOYENNE {
        int Id PK
        string Titre
        string Description
        string Categorie
        string Quartier
        int NombreVotes
        datetime DateCreation
        bool EstApprouvee
    }
```

### Dictionnaire des Tables et Index Stratégiques

1. **Table `Activites` :**
   * Clé primaire : `Id` (`INTEGER AUTOINCREMENT`).
   * Champs clés : `CapaciteMax`, `PlacesDisponibles`, `Latitude`, `Longitude`, `DateDebut`.
2. **Table `Citoyens` :**
   * Clé primaire : `Id`.
   * Index unique : `Courriel` (`UNIQUE INDEX IX_Citoyens_Courriel`) empêchant les doublons de profils.
   * Champ de conformité : `ConsentementLoi25` (`BOOLEAN`).
3. **Table `Inscriptions` :**
   * Clé primaire : `Id`.
   * Clés étrangères : `ActiviteId` (Cascade), `CitoyenId` (Restrict).
   * Index composite : `(ActiviteId, CitoyenId)`.
   * Index unique : `ReservationToken` (sécurité du Hold 10 min).
   * Index unique : `JetonAnnulation` (sécurité de l'annulation autonome).
   * Attributs avancés : `NombrePlaces` (réservation familiale 1 à 4 billets), `BesoinsParticuliers` (consignes accessibilité/allergies), `StatutPresence` (pointage en direct sur le terrain : Inscrit, Présent, Absent, Retard).
4. **Table `Utilisateurs` :**
   * Clé primaire : `Id`.
   * Index unique : `Identifiant`.
   * Sécurité : `MotDePasseHash` stocké sous forme salée et hachée avec PBKDF2 (aucun mot de passe en clair).
5. **Table `LogsAudit` :**
   * Clé primaire : `Id`.
   * Index chronologique : `DateAction` pour l'analyse temporelle des événements et la reddition de comptes.
6. **Table `SuggestionsCitoyennes` :**
   * Clé primaire : `Id`.
   * Champs de vote : `NombreVotes`, `EstApprouvee`.
7. **Table `Organisations` (SaaS Multi-locataires) :**
   * Clé primaire : `Id`.
   * Index unique : `CodeSlug` (`UNIQUE INDEX IX_Organisations_CodeSlug`) permettant l'isolation par sous-domaine ou identifiant court (ex: `v3r`, `cegep-tr`, `festivoix`, `plein-air`).
   * Attributs de marque : `Nom`, `CouleurPrimaire`, `LogoUrl`, `PlanAbonnement` ("Gratuit", "MunicipalitePro", "Enterprise").

---
*Fin du Document 1 — Génie Logiciel & Gestion de Projet Scrum.*
