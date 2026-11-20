# 📦 GUIDE DES LIVRABLES DE REMISE — LÉA & SOUTENANCE
## PROJET D'INTÉGRATION I (A2026) — PORTAIL SAAS ENGAGEMENT CITOYEN TR

Ce répertoire regroupe l'ensemble des livrables exigés par le professeur pour la remise Léa et l'évaluation finale.

---

### 📂 Organisation des Dossiers

```
Livrables_Remise/
├── 01_Bases_De_Donnees/
│   ├── EngagementCitoyen_vide.db              # Base de données propre (schéma complet + 3 comptes admin)
│   ├── EngagementCitoyen_donnees_realistes.db # Base riche avec activités, inscriptions, Loi 25 et votes
│   ├── basculer_db.bat                        # Script Windows pour basculer en 1 clic
│   └── basculer_db.ps1                        # Script PowerShell de bascule
│
├── 02_Document_Genie_Logiciel/
│   ├── Document_1_Genie_Logiciel_Et_Gestion_Scrum.docx # Version Word prête à imprimer et brocher
│   └── Document_1_Genie_Logiciel_Et_Gestion_Scrum.md   # Source Markdown complète
│
└── 03_Document_Visuels_Et_Guide/
    ├── Document_2_Visuels_Bugs_Et_Guide_Utilisateur.docx # Version Word prête à imprimer
    └── Document_2_Visuels_Bugs_Et_Guide_Utilisateur.md   # Source Markdown complète
```

---

### 📋 Grille de Correspondance avec les Exigences du Professeur

| Exigence du Professeur | Fichier / Emplacement | Statut |
| :--- | :--- | :---: |
| **Application fonctionnelle bien identifiée** | Solution .NET 8 / Blazor dans `/src` | ✅ Prêt |
| **Base de données vide** | `01_Bases_De_Donnees/EngagementCitoyen_vide.db` | ✅ Prêt |
| **Base de données avec données réalistes** | `01_Bases_De_Donnees/EngagementCitoyen_donnees_realistes.db` | ✅ Prêt |
| **Définition de Done (Fini-Fini)** | Document 1, Section 2 | ✅ Prêt |
| **Product Backlog classé par priorité** | Document 1, Section 3 (18 User Stories, MoSCoW) | ✅ Prêt |
| **Sprints planifiés et réalisés (S0 à S4)** | Document 1, Section 4 | ✅ Prêt |
| **Burndown chart et vélocité** | Document 1, Section 5 | ✅ Prêt |
| **Répartition des tâches, heures et cumul** | Document 1, Section 6.1 et 6.2 (Total 351 h) | ✅ Prêt |
| **Rôles de chaque étudiant par date** | Document 1, Section 6.3 | ✅ Prêt |
| **Résumé des rétrospectives de sprint** | Document 1, Section 6.4 | ✅ Prêt |
| **Outil de gestion des Stories** | Document 1, Section 7 (GitHub Projects) | ✅ Prêt |
| **Problèmes rencontrés et solutions** | Document 1, Section 8 (Hold 10 min, Loi 25, SMTP) | ✅ Prêt |
| **Schéma de la base de données** | Document 1, Section 9 (Diagramme ERD + Dictionnaire) | ✅ Prêt |
| **Page 1 : Incomplets et Bugs restants** | Document 2, Section 1 | ✅ Prêt |
| **Visuels des interfaces ordonnés pour démo** | Document 2, Section 2 (12 Visuels majeurs) | ✅ Prêt |
| **Guide utilisateur (Aide en mode texte)** | Document 2, Section 3 (Citoyen & Administrateur) | ✅ Prêt |
| **Page de présentation officielle & Coéquipiers** | En première page des Documents 1 et 2 | ✅ Prêt |
| **Qualité du français (10%)** | Rédaction soignée, zéro faute, niveau professionnel | ✅ Prêt |
| **138 Tests automatisés au vert** | Suite xUnit (`dotnet test`) | ✅ Prêt |

---

### ⚡ Utilisation Rapide

1. **Pour tester l'application avec la base de données réaliste :**
   Exécuter `01_Bases_De_Donnees/basculer_db.bat` et choisir l'option `2`.
2. **Pour tester l'application avec la base vide :**
   Exécuter `01_Bases_De_Donnees/basculer_db.bat` et choisir l'option `1`.
3. **Comptes de test pré-configurés pour l'enseignant :**
   * Administrateur : `admin@v3r.net` / `Admin123!`
   * Gestionnaire : `gestionnaire@v3r.net` / `Admin123!`
   * Modérateur : `moderateur@v3r.net` / `Admin123!`
