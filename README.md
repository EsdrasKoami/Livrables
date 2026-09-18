Markdown
# 🏛️ Portail d'Engagement Citoyen — Ville de Trois-Rivières

Simulation d'équipe agile (Projet pilote Cégep de Trois-Rivières & Direction des technologies de l'information de la Ville de Trois-Rivières).

Ce projet implémente un babillard municipal interactif permettant la consultation d'activités communautaires et l'inscription directe sans compte utilisateur, avec mise à jour dynamique des places et conformité légale (Loi 25 / WCAG 2.1 AA).

---

## 👥 Composition de l'Équipe & Rôles

* **Architecture Backend & DB** : ESDRAS AMEDJIKO
* **Frontend Blazor & Logique Réactive** :KEREN LILIA BOMBO
* **Design UI/UX & Accessibilité (WCAG)** : EMILE RAPHAEL NTEFACK
* **Module Admin, Tests & QA** : JEREMY BEAUSOLEIL

---

## 🛠️ Stack Technologique Imposée

* **Framework & Langage** : .NET 8 / C# / Blazor
* **ORM & Persistance** : Entity Framework Core 8 / SQLite (ou SQL Server)
* **Design System & Accessibilité** : HTML5 sémantique, CSS accessible (WCAG 2.1 niveau AA), compatible lecteurs d'écran (NVDA / JAWS)
* **Gestion de Version & Agile** : GitHub Projects (Kanban) / Git

---

## 🚀 Installation et Démarrage Local

### Prérequis
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code / Rider]

### Démarrage ultra-rapide (Double-clic)

* **Sous Windows** : Double-cliquez simplement sur le fichier **`lancer.bat`** à la racine du projet.
  > Le script compile le projet, lance le serveur ASP.NET Core et ouvre automatiquement votre navigateur sur **http://localhost:5229**.
* **Sous Linux / macOS / Git Bash** :
  ```bash
  chmod +x lancer.sh && ./lancer.sh
  ```

---

### Procédure de lancement (Ligne de commande manuelle)

1. **Ouvrir un terminal** à la racine du projet (`Projet-V3R`) :
   ```bash
   cd c:\Lab\ProjetV3R\Projet-V3R
   ```

2. **Lancer le projet :**
   ```bash
   dotnet run --project src/03_FRONTEND_CITOYEN/EngagementCitoyen.web/EngagementCitoyen.web
   ```
   *(La base de données SQLite `EngagementCitoyen.db` et les données de test sont automatiquement créées et alimentées au premier démarrage)*

3. **Ou se placer directement dans le dossier de l'application :**
   ```bash
   cd src/03_FRONTEND_CITOYEN/EngagementCitoyen.web/EngagementCitoyen.web
   dotnet run
   ```

4. **Accéder à l'application dans votre navigateur :**
   * **Portail citoyen Blazor :** [http://localhost:5229](http://localhost:5229)
   * **Documentation Swagger API :** [http://localhost:5229/swagger](http://localhost:5229/swagger)

---

### Lancement avec Visual Studio 2022
1. Ouvrir le fichier solution `EngagementCitoyen.sln` dans Visual Studio.
2. Définir le projet `EngagementCitoyen.web` comme **Projet de démarrage** (Clic droit > *Définir comme projet de démarrage*).
3. Appuyer sur **F5** (ou `Ctrl + F5`) pour exécuter.

---

## 🧪 Tests & Qualité (Module 4)
La suite de tests unitaires et d'intégration (xUnit / Moq) pour les règles d'affaires de capacité, les validations de courriel et le délai de 24 h est prise en charge dans le cadre du module QA / Admin (Jérémy Beausoleil).
```bash
# Commande type pour lancer les tests une fois le projet de test configuré :
dotnet test
```

🤖 Journal d'Utilisation de l'Intelligence Artificielle (Gouvernance & Transparence)
Conformément aux exigences du cadre pédagogique, l'utilisation des outils d'IA générative (ChatGPT, Claude, GitHub Copilot) a servi d'accélérateur technique. L'intégralité du code produit a été validée, comprise et testée par les membres de l'équipe.

Entrée 1 : Architecture EF Core et Décrémentation Sécurisée
Outil utilisé : Claude 3.5 Sonnet / Copilot

Contexte / Problème : Définir la structure des entités (Activite, Citoyen, Inscription) et garantir qu'aucune réservation concurrente ne dépasse la CapaciteMax lors de l'attribution de la dernière place.

Prompt initial :

"Génère un modèle EF Core C# .NET 8 avec une relation 1-N entre Activité et Inscription. Je veux une propriété calculée pour les places restantes et une méthode de service qui vérifie la capacité et bloque si PlacesRestantes <= 0."

Validation & Ajustements humains :

Refactorisation pour isoler la propriété calculée PlacesRestantes dans le domaine métier.

Ajout d'une transaction explicite dans RegistrationService pour éviter les conditions de course (race conditions) lors de la soumission simultanée de deux formulaires pour la dernière place.

Entrée 2 : Accessibilité du Formulaire Blazor (WCAG AA & ARIA)
Outil utilisé : ChatGPT (GPT-4o)

Contexte / Problème : Rendre le compteur de places dynamiques et le message d'état "Complet" compréhensibles par les technologies d'assistance (lecteurs d'écran JAWS / NVDA).

Prompt initial :

"Comment structurer un composant Blazor d'inscription pour qu'un lecteur d'écran comme JAWS lise automatiquement la mise à jour des places sans rechargement de page selon WCAG 2.1 AA ?"

Validation & Ajustements humains :

Ajout de l'attribut aria-live="polite" sur le bloc du compteur pour notifier l'utilisateur de manière non intrusive.

Remplacement des balises génériques par un <button> natif avec aria-disabled="true" lorsque PlacesRestantes == 0.

Validation manuelle avec le lecteur d'écran gratuit NVDA et un audit d'accessibilité via l'extension Axe DevTools.

Entrée 3 : Traitement de la Rétention des Données (Loi 25)
Outil utilisé : GitHub Copilot

Contexte / Problème : Automatiser la purge des données nominatives (Nom, Prénom, Courriel) 30 jours après la fin de l'activité.

Prompt initial :

"Écris un BackgroundService .NET 8 (IHostedService) qui s'exécute quotidiennement pour anonymiser les enregistrements Citoyen liés à des activités terminées depuis plus de 30 jours."

Validation & Ajustements humains :

Vérification du cycle de vie du DbContext injecté via IServiceScopeFactory pour éviter les fuites de mémoire.

Remplacement de la suppression brute par une anonymisation des données (Nom = "Anonyme", Courriel = "anonyme@purge.local") afin de préserver l'intégrité référentielle des statistiques globales.

🔒 Conformité et Sécurité
Loi 25 (Protection des données personnelles) : Anonymisation planifiée post-événement.

Sécurité applicative : Paramétrage strict EF Core contre les injections SQL, encodage automatique Razor contre les failles XSS, protection CSRF active sur les requêtes Blazor.

Accessibilité : Respect des ratios de contraste (minimum 4.5:1), navigation intégrale au clavier (Tab, Enter, Escape).


---

### 💡 Directives d'utilisation pour ton équipe :
1. Dépose ce fichier tel quel à la racine du projet sous le nom `README.md`.
2. Chaque membre qui utilise un assistant d'IA (Copilot, Claude, ChatGPT) pour débloquer undébloquer un bug ou générer un service doit ajouter une entrée sous la section `## 🤖 Journal d'Utilisation de l'Intelligence Artificielle` avec son prompt et ce qu'il a corrigé manuellement.
