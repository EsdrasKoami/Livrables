
---

### `src/02_DESIGN_ET_ACCESSIBILITE/GUIDE_DEV.md`

```markdown
# 🎨 Guide Design & Accessibilité (WCAG) — Emile Raphaël Ntefack

Ce dossier centralise la charte graphique de la Ville de Trois-Rivières, les normes d'accessibilité légale et les scénarios de validation utilisateur.

---

## 1. Structure de ton Dossier
```text
02_DESIGN_ET_ACCESSIBILITE/
├── Figma/               # Liens vers les maquettes Desktop/Mobile et exports d'écrans[cite: 2, 4]
├── Styles/              # theme-v3r.css, wcag-rules.css (Variables de contrastes AA)
├── Assets/              # Logo officiel de Trois-Rivières, icônes SVG conformes
├── QualityAssurance/    # Scenarios_Tests_Acceptation.md (Grille de validation fonctionnelle)
└── Documentation/       # Guide_Accessibilite_JAWS_NVDA.md et Journal_IA.md[cite: 2, 4]


2. Workflow : Comment intégrer une amélioration graphique ou UX ?Prototyper sur Figma : Ajuste l'interface en Mobile-First puis Desktop en respectant la charte Ville TR.  Définir la règle de style : Ajoute les classes CSS dans wwwroot/app.css ou dans Styles/ en utilisant des unités relatives (rem, %) pour préserver le responsive.Fournir les directives d'accessibilité : Indique à Keren ou Jeremy quelles balises sémantiques utiliser (<button>, <main>, <label>) et quels attributs ARIA associer (aria-live="polite", aria-disabled="true").  Documenter l'IA : Si tu as utilisé une IA pour calculer des contrastes ou générer du CSS, consigne le prompt et le résultat dans le Journal d'IA.  3. Comment tester tes ajouts ?Test de navigation au clavier : Charge l'application, range la souris, et navigue uniquement avec Tab, Shift+Tab, Entrée et Échap. Tous les boutons et champs doivent afficher un contour de focus bien visible[cite: 4, 10].Audit automatique des contrastes : Ouvre l'outil d'inspection du navigateur (F12) ➔ onglet Lighthouse ou extension Axe DevTools ➔ Lance un scan pour valider le score d'accessibilité WCAG AA (minimum 4.5:1)[cite: 4, 10].
Test de daltonisme : Vérifie que chaque statut (ex. Complet) possède un texte écrit et une icône distincte, et pas seulement une couleur rouge ou grise.  