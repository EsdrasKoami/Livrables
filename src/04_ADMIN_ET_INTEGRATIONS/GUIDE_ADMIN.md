
---

### `src/04_ADMIN_ET_INTEGRATIONS/GUIDE_DEV.md`
---

---

## 🧪 Comment tester l'espace Admin et l'export CSV en autonomie

Tu peux valider l'ensemble de ton tableau de bord et tes exports avec une liste en mémoire avant la connexion à la base de données réelle :

### 1. Tester le tableau de bord Admin (`AdminDashboard.razor`)
* Remplis une liste de test `List<ParticipantDto>` dans le code du composant[cite: 7, 8] :
```csharp
private List<ParticipantDto> fauxParticipants = new()
{
    new() { Nom = "Tremblay", Prenom = "Jean", Courriel = "jean.tremblay@test.ca", DateInscription = DateTime.Now },
    new() { Nom = "Roy", Prenom = "Sophie", Courriel = "sophie.roy@test.ca", DateInscription = DateTime.Now.AddHours(-2) }
};

# 🛡️ Guide Module Admin & Intégrations — Jeremy Beausoleil

Ce dossier centralise l'espace de gestion administrative de la Ville, l'exportation des données et les tests automatisés.

---

## 1. Structure de ton Dossier
```text
04_ADMIN_ET_INTEGRATIONS/
├── Pages/               # AdminDashboard.razor (Tableau de bord de gestion)[cite: 7]
├── Components/          # ParticipantTable.razor (Liste détaillée des inscrits)[cite: 7]
├── Exports/             # CsvExportService.cs (Génération de fichiers CSV)
└── Services/            # ConsoleEmailService.cs (Simulation d'envoi de confirmation)

tests/
└── 05_TESTS_AUTOMATISES/
    ├── CapacityCalculationTests.cs   # Tests de décrémentation et blocage à 0 place[cite: 2, 7]
    ├── DuplicateValidationTests.cs   # Tests anti-doublons et format courriel[cite: 10]
    └── DeadlineRuleTests.cs          # Tests de fermeture automatique à H-24[cite: 10]


2. Workflow : Comment ajouter une fonctionnalité Admin ou un Test ?
Pour l'espace Admin : Crée ou modifie les pages Razor dans Pages/ en récupérant la liste des activités et des participants via l'API.  
PDF
+ 1

Pour l'export CSV : Développe la logique de transformation des listes de participants en chaîne formatée délimitée par des points-virgules dans Exports/[cite: 7, 8].

Pour les tests unitaires : Ajoute une nouvelle méthode de test décorée par [Fact] dans tests/05_TESTS_AUTOMATISES/ pour valider une règle d'affaires précise (ex. tentative d'inscription à H-20 d'un événement)[cite: 10].

3. Comment tester tes ajouts ?
Exécution des tests unitaires : Ouvre un terminal et tape dotnet test. Tous les tests doivent passer au vert (Passed!).

Test de l'export CSV : Va sur la page AdminDashboard.razor, clique sur le bouton d'exportation d'une activité et vérifie que le fichier .csv téléchargé s'ouvre correctement dans Excel avec les bonnes colonnes (Nom, Prénom, Courriel, Date)[cite: 6, 7].

Vérification console (Email) : Effectue une inscription sur le site et regarde la fenêtre de console d'exécution pour confirmer que le message de simulation d'envoi de courriel apparaît bien[cite: 8, 10].