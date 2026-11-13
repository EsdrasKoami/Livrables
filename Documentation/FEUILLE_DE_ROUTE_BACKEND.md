# 📋 Feuille de Route & Plan d'Action Backend — Esdras Amedjiko
**Portail d'Engagement Citoyen — Ville de Trois-Rivières**  
*Ce document sert de tableau de bord de suivi technique des fonctionnalités de base, des exigences de robustesse municipale (Loi 25, résilience) et des fonctionnalités bonus.*

---

## 🏆 1. Acquis Déjà Réalisés & Validés (80 Tests au Vert)

- [x] **Architecture des entités EF Core** (`Activite`, `Citoyen`, `Inscription`, `LogAudit`, `Utilisateur`).
- [x] **Contrôleurs API REST & Swagger** (`ActivitesController`, `InscriptionsController`, `LogsAuditController`).
- [x] **Système de "Hold" temporaire de 10 minutes** (style Ticketmaster) avec génération de jeton de réservation `ReservationToken`.
- [x] **Tâche d'arrière-plan de libération automatique** des places réservées expirées (`TacheNettoyageReservations`).
- [x] **Fermeture automatique des inscriptions 24 heures avant l'activité** (H-24).
- [x] **Calcul géodésique de Haversine** pour le filtrage et tri par proximité en Mauricie.
- [x] **Tâche d'arrière-plan de conformité Loi 25** (`TacheRetentionLoi25` : anonymisation automatique à J+30).
- [x] **Validation de sécurité stricte** contre les injections SQL, XSS, espaces blancs et formats de courriels invalides.
- [x] **Correction du pipeline CI GitHub Actions** pour exécuter systématiquement les 80 tests unitaires.

---

## 🎯 2. Chantiers Prioritaires & Résilience Municipale

> *Issus de l'analyse des risques et des écueils municipaux (`Projet_tel_que_documente_par_la_ville_et_ecueils_possibles.docx`).*

### A. Annulation Autonome du Citoyen par Jeton Sécurisé
*Objectif : Permettre à un citoyen sans compte d'annuler son inscription s'il a un empêchement, afin de libérer immédiatement la place pour la communauté.*
- [x] **Modèle :** Propriété `JetonAnnulation` (`Guid` / chaîne unique non devinable) sur l'entité `Inscription` avec index unique EF Core.
- [x] **Génération :** Jeton généré dès la confirmation de l'inscription (inclus dans la réponse DTO `ReponseInscriptionDto`).
- [x] **API Endpoint :** Création de `POST /api/inscriptions/annuler/{jetonAnnulation}` (et alias `POST /api/registrations/cancel/{cancellationCode}`).
- [x] **Logique métier :**
  - Vérifie que l'activité n'est pas déjà passée (rejet 400 si passée).
  - Détecte si déjà annulée (conflit 409).
  - Passe le statut de l'inscription à `Annulee`.
  - Consigne un log d'audit non nominatif conforme Loi 25 (`LogAudit`).
  - Libère immédiatement la place dans le compteur des places disponibles.
- [x] **Tests unitaires :** Suite de 8 tests unitaires validant l'annulation réussie, la libération de la place, la gestion des jetons invalides, l'activité passée et la conformité Loi 25 du journal d'audit.

---

### B. Découplage de la Confirmation Courriel & Résilience (Écueil 8.2)
*Objectif : Garantir que l'indisponibilité du serveur SMTP n'annule jamais la réservation du citoyen en base de données.*
- [x] **Contrat :** Création de l'interface `IEmailService` dans `src/01_BACKEND_ET_DATABASE/Services/IEmailService.cs` selon `IntegrationContrat.md` :
  ```csharp
  Task EnvoyerConfirmationInscriptionAsync(string courriel, string prenom, string nom, string nomActivite, string? lienAnnulation = null);
  ```
- [x] **Implémentation par défaut :** Création de `ConsoleEmailService` dans `src/04_ADMIN_ET_INTEGRATIONS/Services/` pour simuler l'envoi propre en console et enregistrement dans `Program.cs`.
- [x] **Isolation transactionnelle :**
  - L'inscription en base SQLite est validée et commitée en premier (intégrité transactionnelle garantie).
  - L'appel au service de messagerie est encapsulé dans un bloc résilient (`try/catch`).
  - En cas d'échec du service courriel (panne SMTP/réseau), un log d'avertissement est émis sans faire échouer la requête API HTTP 200/201.
  - Transmission automatique du lien d'annulation directe avec le `JetonAnnulation`.
- [x] **Tests unitaires :** 4 tests unitaires validant l'appel au service avec transmission des bons paramètres, la génération du lien d'annulation et la garantie de persistance en cas de panne totale du serveur courriel (92 tests au vert).

---

### C. Export Universel de Calendrier `.ics` (iCalendar) (Top 3 des Idées Bonus)
*Objectif : Permettre au citoyen d'ajouter son activité municipale dans Google Agenda, Outlook ou Apple Calendar en un clic, avec 0 donnée personnelle collectée.*
- [x] **API Endpoint :** Création de `GET /api/activites/{id}/calendrier.ics` (et alias `GET /api/activities/{id}/calendar.ics`).
- [x] **Génération du flux iCalendar :**
  - Format RFC 5545 (`BEGIN:VCALENDAR ... BEGIN:VEVENT ... END:VCALENDAR`).
  - Données conformes : `SUMMARY` (Titre), `DESCRIPTION`, `LOCATION` (Lieu + Trois-Rivières, QC), `DTSTART`, `DTEND` en UTC, `ORGANIZER` ("Ville de Trois-Rivières").
  - Type MIME retourné : `text/calendar; charset=utf-8` avec en-tête `Content-Disposition: attachment; filename=activite-{id}.ics`.
  - Bouton de téléchargement direct intégré dans le frontend sur la confirmation d'inscription (`InscriptionPage.razor`).
- [x] **Tests unitaires :** Tests unitaires validant la conformité du standard RFC 5545, le mime-type et la gestion d'erreur 404 (94 tests au vert).

---

### D. Liste d'Attente Automatique (Top 2 des Idées Bonus)
*Objectif : Quand une activité affiche complet, permettre l'inscription en liste d'attente et promouvoir automatiquement le premier citoyen dès qu'une place se libère.*
- [x] **Énumération :** Ajouter `ListeAttente` dans `StatutInscription`.
- [x] **Inscription en file d'attente :**
  - Endpoint `POST /api/inscriptions/activites/{id}/file-attente` (et alias `/waitlist`).
  - Enregistrer la demande avec horodatage strict pour respecter l'ordre FIFO (premier arrivé, premier servi).
- [x] **Promotion automatique :**
  - Lors d'une annulation d'inscription ou expiration de hold, récupération automatique du premier citoyen en attente (`ServiceListeAttente`).
  - Promotion automatique en `Confirmee` et envoi résilient du courriel de confirmation avec jeton d'annulation.
- [x] **Tests unitaires :** Suite de 4 tests unitaires validant l'attribution des positions FIFO, la promotion automatique lors d'une annulation et le rejet des doublons (98 tests au vert).

---

### E. Boîte à Idées & Vote Citoyen pour Futures Activités (Top 4 des Idées Bonus)
*Objectif : Favoriser la démocratie participative locale en permettant aux citoyens de soumettre des idées d'ateliers et de voter pour leurs préférées.*
- [x] **Modèle :** Entité `SuggestionCitoyenne` (`Id`, `Titre`, `Description`, `Categorie`, `Quartier`, `NombreVotes`, `DateCreation`, `EstApprouvee`) enregistrée dans `AppDbContext`.
- [x] **Contrôleur API :** Contrôleur `SuggestionsController` (`/api/suggestions`) :
  - `GET /api/suggestions` : Liste des suggestions approuvées triées par nombre de votes décroissant (avec filtres optionnels).
  - `POST /api/suggestions` : Soumission d'une nouvelle suggestion (avec nettoyage anti-XSS et traçabilité Loi 25).
  - `POST /api/suggestions/{id}/voter` (et `/vote`) : Incrémentation du compteur de vote (+1).
- [x] **Tests unitaires :** Suite de 5 tests unitaires validant le tri par popularité, le filtrage des attaques XSS et l'incrémentation des votes (103 tests au vert).

---

## 🤝 3. Intégrations & Soutien aux Coéquipiers

- [x] **Export CSV (Module 4 - Jeremy) :**
  - Implémenter l'interface ICsvService dans src/04_ADMIN_ET_INTEGRATIONS/Services/CsvService.cs.
  - Exporter uniquement Nom;Prenom (pseudonymisé conforme Loi 25, encodage UTF-8 BOM pour Excel et respect RFC 4180).
  - 5 tests unitaires automatisés validant la conformité et la sécurité des données.
- [x] **Liaison Connexion Admin (Module 3 & 4) :**
  - Validation des identifiants et rôles via ServiceAuthentificationAdmin avec PasswordHasher<Utilisateur>.
  - Interface Blazor fluide (ConnexionAdmin.razor), session sécurisée (SessionAdminService) et dashboard interactif (AdminDashboard.razor).
- [x] **Nettoyage du dossier fantôme 	ests/ :**
  - Dossier obsolète .NET 9 supprimé ; suite de tests unifiée dans src/05_TESTS/EngagementCitoyen.Tests/ avec cible native ARM64.

---

## 📌 Journal d'Exécution & Suivi

| Date | Tâche traitée | Statut | Responsable |
| :--- | :--- | :---: | :--- |
| *2026-10-07* | Correction pipeline CI GitHub Actions (`ci.yml`) | ✅ Fait | Esdras |
| *2026-10-07* | Rédaction de la feuille de route backend | ✅ Fait | Esdras |
| *2026-10-07* | Annulation autonome citoyenne par jeton sécurisé | ✅ Fait (88 tests) | Esdras |
| *2026-10-07* | Découplage `IEmailService` & résilience municipale | ✅ Fait (92 tests) | Esdras |
| *2026-10-07* | Export universel calendrier `.ics` (RFC 5545) | ✅ Fait (94 tests) | Esdras |
| *2026-10-07* | Liste d'attente automatique (Waitlist FIFO & Promotion) | ✅ Fait (98 tests) | Esdras |
| *2026-10-07* | Boîte à idées & Vote citoyen (Démocratie participative) | ✅ Fait (103 tests) | Esdras |


| *2026-10-29* | Implémentation ICsvService (Loi 25, UTF-8 BOM Excel, RFC 4180) | ✅ Fait (103 tests) | Esdras |
| *2026-10-29* | Intégration IEmailService, duplicate check et annulation citoyenne | ✅ Fait (106 tests) | Esdras |
| *2026-10-29* | Modernisation Mobile UX & Dashboard Admin avec export 1-clic | ✅ Fait | Esdras |
| *2026-10-29* | Validation intégrale de la grille d'acceptation EC-1 à EC-4 | ✅ Fait (100%) | Esdras |
