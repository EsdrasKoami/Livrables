
---

### `src/03_FRONTEND_CITOYEN/GUIDE_DEV.md`

```markdown
---

## 🧪 Comment tester tes pages immédiatement (Zéro dépendance au Backend)

Tu n'as pas besoin d'attendre que l'API ou la base de données d'Esdras soient prêtes pour coder et tester tes composants Razor[cite: 8]. Tu peux utiliser des **données de test en mémoire (Mock)** directement dans ton fichier `.razor`[cite: 8, 11] :

```csharp
@code {
    private List<ActiviteCardDto> activites = new();

    protected override void OnInitialized()
    {
        // 1. Données de test locales pour tester immédiatement l'affichage
        activites = new List<ActiviteCardDto>
        {
            new() { Id = 1, Titre = "Corvée de nettoyage Parc Pie-XII", Lieu = "Parc Pie-XII", DateHeure = DateTime.Now.AddDays(3), PlacesRestantes = 8 },
            new() { Id = 2, Titre = "Consultation Fleuve Saint-Laurent", Lieu = "Hôtel de Ville", DateHeure = DateTime.Now.AddDays(5), PlacesRestantes = 0 }, // Doit afficher "Complet" et griser le bouton
            new() { Id = 3, Titre = "Atelier Écologique Île Saint-Quentin", Lieu = "Île Saint-Quentin", DateHeure = DateTime.Now.AddDays(10), PlacesRestantes = 1 }
        };

        // 2. Plus tard (quand Esdras aura push l'API), tu remplaceras simplement par :
        // activites = await Http.GetFromJsonAsync<List<ActiviteCardDto>>("api/activities");
    }
}

# 💻 Guide Frontend Blazor — Keren Lilia Bombo

Ce dossier regroupe l'ensemble des pages web citoyennes, les composants d'interface interactifs et les formulaires d'inscription[cite: 2, 3].

---

## 1. Structure de ton Dossier
```text
03_FRONTEND_CITOYEN/
├── Pages/               # Index.razor (Babillard d'accueil), ActivityDetails.razor
├── Components/
│   ├── Cards/           # ActivityCard.razor, PlaceBadge.razor[cite: 3]
│   ├── Modals/          # RegistrationModal.razor (Formulaire d'inscription réactif)
│   └── Shared/          # StatusToast.razor, LoadingSpinner.razor
├── DTOs/                # ActivityCardDto.cs, RegisterCitizenRequest.cs
└── Services/            # ActivityApiClient.cs (Appels vers l'API Backend)

2. Workflow : Comment créer ou modifier un composant / une page ?Créer le fichier Razor :Si c'est une page avec URL, place-la dans Components/Pages/ (ex. @page "/activite/{id}")[cite: 3].Si c'est un bloc visuel réutilisable (carte, bouton, modale), place-le dans Components/Cards/ ou Components/Modals/[cite: 3, 9].Appliquer les classes de style : Utilise les classes Bootstrap ou les classes du thème fournies par Emile dans app.css.Connecter les données : Injecte HttpClient ou ton service d'API pour récupérer les données JSON fournies par Esdras.Gérer l'état réactif : Assure-toi que si PlacesRestantes == 0, le bouton bascule automatiquement en mode grisé/désactivé avec le libellé « Complet ».  3. Comment tester tes ajouts ?Test visuel direct : Lance l'application avec dotnet watch ou F5.
L'application se recharge automatiquement à chaque modification de code Razor.Test du formulaire d'inscription : Remplis le formulaire avec un prénom, un nom et un faux courriel pour vérifier que la validation bloque les saisies erronées.  Test du quota zéro : Sélectionne une activité ayant 0 place restante et vérifie que la modale ou le bouton d'inscription est inaccessible.  
