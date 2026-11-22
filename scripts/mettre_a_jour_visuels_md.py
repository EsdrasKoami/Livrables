import os

md_path = r"Livrables_Remise\03_Document_Visuels_Et_Guide\Document_2_Visuels_Bugs_Et_Guide_Utilisateur.md"

with open(md_path, 'r', encoding='utf-8') as f:
    text = f.read()

# Remplacement de Visuel 11 à 17 pour intégrer les captures réelles et les ajouts officiels
start_marker = "### VISUEL 11 : CONSOLE DE GESTION"
end_marker = "## 3. GUIDE UTILISATEUR COMPLET (AIDE EN MODE TEXTE)"

new_section = """### VISUEL 11 : GESTION DES ACTIVITÉS MUNICIPALES ET RÉCURRENCES HEBDOMADAIRES (AJOUT NO 11 - 8 HEURES)

* **Ordre de Démonstration :** Écran #11 — Administration des activités et récurrences (Ajout No 11)
* **Rôle de l'interface :** Console de gestion complète permettant d'ajouter, modifier, supprimer ou cloner des activités municipales. Intègre le module de récurrence (créneaux hebdomadaires, bi-hebdomadaires), la gestion des jauges et des tarifs.
* **Données représentatives :**
  - Catalogue municipal : Liste triable par date, lieu et statut.
  - Formulaire modal : Saisie des coordonnées GPS, règles de récurrence et jauges maximales.

![Console de gestion des activités municipales et récurrences hebdomadaires](captures/10_admin_gestion_activites_recurrences.png)

---

### VISUEL 12 : ÉMARGEMENT TERRAIN EN TEMPS RÉEL ET EXPORT CSV EXCEL (`ParticipantTable.razor`)

* **Ordre de Démonstration :** Écran #12 — Pointage sur le terrain et rapport d'émargement
* **Rôle de l'interface :** Console d'émargement interactive et feuille de présence officielle. Permet aux animateurs municipaux et coordonnateurs de pointer en temps réel chaque participant en un seul clic (`Présent`, `Absent`, `Retard`), de visualiser le nombre de billets réservés par groupe/famille (1 à 6 places), de consulter les besoins particuliers signalés (PMR, allergies) et d'exporter la liste conforme Loi 25 en format CSV pour Excel.
* **Données représentatives affichées :**
  - Compteurs en temps réel : "3 Inscription(s) | 2 Présents | 1 Retard"
  - Ligne 1 : Jean Tremblay | `jean.tremblay@gmail.com` | Badge "2 places" | "Fauteuil roulant (PMR)" | Bouton actif vert : **Présent**
  - Ligne 2 : Sophie Roy | `sophie.roy@v3r.ca` | Badge "1 place" | "Aucun" | Bouton actif vert : **Présent**
  - Ligne 3 : Marc Gagnon | `marc.gagnon@v3r.ca` | Badge "3 places" | "2 enfants en bas âge" | Bouton actif ambre : **Retard**
* **Rapport exporté conforme Loi 25 :** Fichier `participants_soiree_musique.csv` ouvert dans Microsoft Excel :
  ```csv
  Prénom,Nom
  Jean,Tremblay
  Sophie,Roy
  Marc,Gagnon
  ```

---

### VISUEL 13 : PORTAIL PERSONNEL DU PARTICIPANT — MON ESPACE CITOYEN (AJOUT NO 28 - 8 HEURES)

* **Ordre de Démonstration :** Écran #13 — Espace citoyen unifié & multi-locataires (Ajout No 28)
* **Rôle de l'interface :** Espace personnel permettant à n'importe quel résident de saisir son adresse courriel pour accéder en un coup d'œil à l'ensemble de ses billets, de ses réservations actives, de son rang garanti en file d'attente (FIFO) et de son historique d'activités.
* **Données représentatives affichées :**
  - Profil citoyen : "Jean Tremblay (jean.tremblay@v3r.net)"
  - Inscription active : "Soirée estivale en musique au bord du fleuve" — Ville de Trois-Rivières (Boutons : "Billet", "Agenda (.ics)", "Rappel", "Annuler")
  - Inscription en attente : "Atelier de poterie mauricienne" — Position Rang #1 garanti
  - Historique : "Découverte des étoiles et astronomie" — Expirée avec bouton d'évaluation
  - Actions immédiates : Téléchargement iCalendar, consultation du billet officiel ou annulation de réservation.

![Portail personnel Mon Espace Citoyen avec inscriptions actives et file d'attente](captures/01_espace_citoyen_file_attente_fifo.png)

---

### VISUEL 14 : BILLET NUMÉRIQUE SÉCURISÉ & CODE QR OFFICIEL (AJOUT NO 29 - 6 HEURES)

* **Ordre de Démonstration :** Écran #14 — Billetterie numérique et preuve d'accès officielle (Ajout No 29)
* **Rôle de l'interface :** Fenêtre modale de présentation du billet officiel de la Ville de Trois-Rivières. Comporte le logo officiel V3R, le titre de l'activité, la date, l'heure, le lieu, le nombre de places réservées (1 à 6 places), le code d'accès PASS vérifiable et le QR code vectoriel SVG sécurisé généré sans exposer de renseignements personnels au code (Loi 25).
* **Actions offertes :**
  - Téléchargement du billet au format image PNG haute fidélité (`telechargerBilletImage`).
  - Impression physique ou export PDF officiel via feuille de style optimisée `@media print` (`imprimerBillet`).
  - Export de l'événement vers les agendas Apple, Google et Outlook (`.ics`).

![Billet numérique officiel sécurisé avec Code QR SVG dynamique et code PASS](captures/02_billet_numerique_securise_qr.png)

---

### VISUEL 15 : GUICHET DE CONTRÔLE D'ACCÈS ET SCANNER TERRAIN (AJOUT NO 30 - 8 HEURES)

* **Ordre de Démonstration :** Écran #15 — Guichet d'accueil et émargement numérique terrain (Ajout No 30)
* **Rôle de l'interface :** Console de pointage en direct pour les animateurs et agents d'accueil sur le site de l'activité. Permet de rechercher n'importe quel participant par nom complet, prénom, code PASS ou courriel avec suggestion instantanée.
* **Composants d'action :**
  - Recherche instantanée et filtrage par statut : *Tous*, *Non pointés*, *Présents*, *Retards*, *Absents*.
  - Boutons de pointage immédiat : **Pointer Présent** (vert), **Retard** (orange) ou **Absent** (rouge).
  - Mise à jour atomique de l'état en base de données et calcul instantané du taux d'assiduité.

![Guichet terrain de contrôle d'accès avec recherche instantanée et pointage 1-clic](captures/06_admin_guichet_scanner_emargement.png)

---

### VISUEL 16 : SONDAGES, ÉVALUATIONS POSTACTIVITÉ ET SATISFACTION CITOYENNE (AJOUT NO 39 - 6 HEURES)

* **Ordre de Démonstration :** Écran #16 — Rétroaction citoyenne et baromètre de satisfaction (Ajout No 39)
* **Rôle de l'interface :** Double interface d'évaluation postactivité :
  1. **Vue citoyenne :** Modale de notation avec système de 1 à 5 étoiles, critères d'accueil et organisation, qualité du lieu, accessibilité universelle et boîte de remarques anonymes Loi 25.
  2. **Vue gestionnaire :** Onglet d'analyse statistique affichant la note moyenne globale sur 5 étoiles (4.9/5), la répartition par niveau d'étoiles et le registre des retours anonymisés.

![Modale citoyenne d'évaluation postactivité et critères de satisfaction](captures/04_sondage_evaluation_citoyenne.png)

![Statistiques administratives de satisfaction citoyenne et avis anonymisés Loi 25](captures/07_admin_statistiques_sondages.png)

---

### VISUEL 17 : TABLEAU DE BORD DÉCISIONNEL, MULTI-ONGLETS ET MODE SOMBRE PERSISTANT (AJOUTS NO 55 & DARK THEME)

* **Ordre de Démonstration :** Écran #17 — Ergonomie décisionnelle et Mode Sombre certifié WCAG (Ajout No 55)
* **Rôle de l'interface :** Console d'administration organisée en barre d'onglets élégante (*Tableau de bord*, *Guichet & Scanner*, *Gestion des Activités*, *Listes d'attente*, *Sondages & Retours*).
* **Indicateurs et ergonomie :**
  - 8 indicateurs clés en temps réel (Inscrits, Présents, Retards, Absents, Taux d'assiduité, Places disponibles, En attente, Satisfaction).
  - Jauge globale d'occupation des activités (92.5%) et graphique des activités les plus populaires.
  - Mode Sombre persistant (Dark Theme) avec palette ardoise (`#0b1120`, `#1e293b`) certifiée WCAG 2.1 AA et typographies officielles de la Ville de Trois-Rivières (**Alumni Sans** et **Poppins**).

![Tableau de bord décisionnel de participation citoyenne en Mode Sombre persistant](captures/05_admin_dashboard_dark_theme.png)

---

### VISUEL 18 : ASSISTANT VIRTUEL CITOYEN V3R / CLAVARDAGE INTELLIGENT (AJOUT NO 74 - 6 HEURES)

* **Ordre de Démonstration :** Écran #18 — Centre d'aide contextuel et clavardage interactif (Ajout No 74)
* **Rôle de l'interface :** Assistant virtuel citoyen accessible en permanence sur l'ensemble de la plateforme municipale.
* **Fonctionnalités avancées :**
  - Moteur vectoriel de recherche en langage naturel pour orienter les citoyens vers les activités selon leurs goûts, dates et quartiers.
  - Suggestions rapides de requêtes en 1 clic.
  - Prise en charge du bilinguisme (Français / Anglais) et indicateur de statut « En ligne ».

![Assistant virtuel citoyen V3R et centre d'aide contextuel interactif](captures/09_assistant_virtuel_citoyen_v3r.png)

---

"""

idx_start = text.find(start_marker)
idx_end = text.find(end_marker)

if idx_start != -1 and idx_end != -1:
    updated_text = text[:idx_start] + new_section + text[idx_end:]
    with open(md_path, 'w', encoding='utf-8') as f:
        f.write(updated_text)
    print("Mise a jour reussie du fichier Document_2_Visuels_Bugs_Et_Guide_Utilisateur.md")
else:
    print(f"Erreur de recherche des balises : start={idx_start}, end={idx_end}")
