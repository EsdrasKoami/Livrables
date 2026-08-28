# ⚙️ Guide Backend & Base de Données — Esdras Amedjiko

Ce dossier regroupe la persistance des données, la logique métier critique et l'exposition des routes API REST pour le frontend et l'administration[cite: 4, 8].

---

## 1. Structure de ton Dossier
```text
01_BACKEND_ET_DATABASE/
├── Controllers/         # Endpoints REST (ActivitiesController.cs, RegistrationsController.cs)
├── DTOs/                # Objets de transfert de données (ActivityDto.cs, RegisterRequest.cs)
├── Entities/            # Tables de la base (Activite.cs, Citoyen.cs, Inscription.cs)
├── Enums/               # StatutActivite.cs, StatutInscription.cs[cite: 6]
├── Data/                # AppDbContext.cs (Configurations Fluent API et index uniques)[cite: 4, 6]
├── Migrations/          # Historique des migrations générées par EF Core
├── Services/            # Logique métier pure (ActivityService.cs, RegistrationService.cs)
├── BackgroundJobs/      # Tâche de fond Loi 25 (Loi25RetentionWorker.cs)[cite: 4]
└── Seed/                # Données de test initiales (DbInitializer.cs)

2. Workflow : Comment ajouter une nouvelle fonctionnalité Backend ?Modifier ou créer l'entité : Ajoute les champs nécessaires dans Entities/[cite: 6].Mettre à jour la base : Lance une migration EF Core dans le terminal (dotnet ef migrations add NomFeature puis dotnet ef database update).Coder la logique métier : Développe la méthode dans Services/ (ex. calcul de places, vérification des 24h). 
Créer ou ajuster le contrôleur : Expose le endpoint HTTP dans Controllers/ en retournant un code d'état explicite (200 OK, 201 Created, 400 Bad Request, 409 Conflict).
Communiquer avec l'équipe : Partage l'URL de la route (GET /api/... ou POST /api/...) et le format JSON attendu à Keren et Jeremy.

3. Comment tester tes ajouts ?Via Swagger / OpenAPI : Lance l'application avec F5 ou dotnet run et navigue sur https://localhost:7001/swagger pour tester directement tes endpoints avec des données JSON sans passer par le frontend.Via SQLite Explorer : Ouvre le fichier .db généré pour vérifier que les tables s'alimentent correctement et que les contraintes d'unicité bloquent les doublons.  
Via les tests unitaires : Exécute dotnet test pour t'assurer que les calculs de capacité restent étanches.  