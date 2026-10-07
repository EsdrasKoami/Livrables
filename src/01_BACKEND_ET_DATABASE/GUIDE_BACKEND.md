# ⚙️ Guide Backend & Base de Données — Esdras Amedjiko

Ce dossier regroupe la persistance des données, la logique métier critique et l'exposition des routes API REST pour le frontend et l'administration[cite: 4, 8].


> 📌 **Plan d'Action & Suivi des tâches :** Consultez la [Feuille de Route Backend](../../Documentation/FEUILLE_DE_ROUTE_BACKEND.md) pour suivre l'avancement et cocher les fonctionnalités au fur et à mesure.

---

## 1. Structure du Dossier Backend
```text
01_BACKEND_ET_DATABASE/
├── Controllers/         # Contrôleurs API (ActivitesController.cs, InscriptionsController.cs, LogsAuditController.cs)
├── DTOs/                # Objets de transfert (ActiviteDto.cs, DemandeInscriptionDto.cs, ConfirmationInscriptionDto.cs, ReservationTemporaireDto.cs, ReponseInscriptionDto.cs)
├── Entities/            # Tables Ville de Trois-Rivières (Activite.cs, Citoyen.cs, Inscription.cs, Utilisateur.cs, LogAudit.cs)
├── Enums/               # Énumérations métier (StatutActivite.cs, StatutInscription.cs)
├── Data/                # Contexte EF Core (AppDbContext.cs avec contraintes, relations et index)
├── Migrations/          # Migrations EF Core de la base SQLite
├── BackgroundJobs/      # Tâches d'arrière-plan (TacheRetentionLoi25.cs, TacheNettoyageReservations.cs)
└── Seed/                # Données initiales trifluviennes (InitialiseurDb.cs)
```

## 2. Dictionnaire de données conforme Ville de Trois-Rivières
1. **Activité** : `Id`, `Titre` (max 100), `Description`, `DateHeure` (DateTime), `Lieu` (max 255), `CapaciteMax` (Int), `Statut` (Ouverte, Complète, Annulée, Passée), `ImageRef` (URL).
2. **Citoyen** : `Id`, `Nom`, `Prenom`, `Courriel` (unique), `Telephone`, `DateCreation`.
3. **Inscription** : `Id`, `ID_Activite` (FK Activité), `ID_Citoyen` (FK Citoyen), `DateInscription`, `Statut` (Confirmée, Annulée + EnAttente/Expirée).
4. **Utilisateur (Admin)** : `Id`, `Identifiant` (unique), `MotDePasseHash`, `Role` (Gestionnaire).
5. **Logs Audit** : `Id`, `Action`, `EntiteConcernee`, `EntiteId`, `Details`, `DateAction`, `Auteur`.

## 3. Règles d'Affaires Implémentées
- **Gel de place 10 min** (Ticketmaster style) : Réservation temporaire avec jeton sécurisé `JetonReservation` (`ReservationToken`) et libération automatique par `TacheNettoyageReservations`.
- **Fermeture des inscriptions** : Fermeture automatique des inscriptions 24 heures avant le début de l'activité.
- **Rétention Loi 25** : Anonymisation automatique des données d'inscription (Nom, Courriel, etc.) 30 jours après la tenue de l'activité via `TacheRetentionLoi25`.
- **Traçabilité Section 5** : Journalisation automatique dans `LogsAudit` lors de la création ou de l'annulation d'une activité.  