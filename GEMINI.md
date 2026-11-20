# DIRECTIVES PERMANENTES DU PROJET — ENGAGEMENT CITOYEN V3R

Ce document définit les règles absolues et permanentes pour le développement et la maintenance de ce projet. Ces règles s'appliquent à tous les agents et à toutes les sessions de travail.

---

## 1. RÈGLE STRICTE SUR GIT ET LES LIVRABLES

* **NE JAMAIS COMMITTER NI PUSHER :**
  * Les livrables de remise académique ou de soutenance (`Livrables_Remise/`, `Livrables_Remise_Projet_V3R.zip`).
  * Les documents bureautiques (`.docx`, `.xlsx`, `.pdf`, `.odt`, `.pptx`).
  * Les bases de données SQLite binaires (`.db`, `.db-shm`, `.db-wal`, `.sqlite`).
  * Les dossiers de documentation externe et de vérification (`Dossier_Verification/`, `ressources/`, `Documentation/*.xlsx`).
  * Les exécutables ou binaires compilés (`cloudflared.exe`, `bin/`, `obj/`).
  * Les scripts temporaires ou de test rapide (`scratch/`, `replace*.ps1`).

* **CONTENU AUTORISÉ DANS LE DÉPÔT GIT :**
  * Le code source des projets C# / .NET 8 / Blazor (`src/`).
  * Les tests automatisés xUnit (`src/05_TESTS/`).
  * La solution `.sln` et les fichiers de configuration de compilation (`.csproj`).
  * Les scripts de démarrage et de packaging officiels (`scripts/`, `lancer.bat`, `lancer.sh`).
  * Les workflows GitHub Actions (`.github/`).
  * La documentation technique en Markdown (`README.md`, `IntegrationContrat.md`, `GEMINI.md`).

* **GESTION DES LIVRABLES POUR LÉA :**
  * Les documents Word et les bases SQLite générées doivent être stockés **localement uniquement** dans `Livrables_Remise/` et archivés avec `scripts/preparer_remise_lea.ps1` pour le téléversement direct sur Léa. Ils sont exclus du versionnement via `.gitignore`.

---

## 2. RÈGLE VISUELLE ET CHARTE GRAPHIQUE

* **ZÉRO ÉMOJI / ÉMOTICÔNE IA :**
  * Ne jamais insérer d'émojis glyphs dans le code, les interfaces Razor, les feuilles de style ou la documentation.
  * Toujours utiliser des icônes vectorielles SVG institutionnelles ou Bootstrap Icons (`<i class="bi bi-..."></i>`).
  * Maintenir un design professionnel, institutionnel et accessible (normes WCAG 2.1 AA).

---

## 3. QUALITÉ DU FRANÇAIS ET CONFORMITÉ LÉGALE

* Tous les textes visibles par les utilisateurs, les messages d'erreur et les journaux doivent être rédigés en français soigné, professionnel et exempt de fautes (pondération de 10% dans la grille d'évaluation académique).
* Respect strict de la **Loi 25 québécoise** sur la protection des données personnelles (consentement explicite, anonymisation à 30 jours, exports CSV restreints à Prénom/Nom sans courriels, journalisation audit pseudonymisée).
