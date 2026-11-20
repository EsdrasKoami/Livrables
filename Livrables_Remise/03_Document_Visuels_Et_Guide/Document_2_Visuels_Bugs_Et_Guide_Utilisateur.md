# DOSSIER DES VISUELS, ÉTAT DES FONCTIONNALITÉS & GUIDE UTILISATEUR
## PORTAIL SAAS D'ENGAGEMENT CITOYEN — VILLE DE TROIS-RIVIÈRES

---

### PAGE DE PRÉSENTATION OFFICIELLE

* **Nom du Cours :** Génie Logiciel / Projet d'Intégration I (A2026)
* **Établissement :** Cégep de Trois-Rivières — Département d'informatique
* **Destinataire :** Monsieur l'Enseignant / Évaluateur du cours
* **Titre du Document :** Dossier de Présentation des Interfaces, Traitements et Guide Utilisateur
* **Date de Remise :** Novembre 2026
* **Version du Document :** 1.0 — Remise Finale

#### Identification de l'Équipe

| Nom et Prénom | Identifiant GitHub | Adresse Courriel | Rôle |
| :--- | :--- | :--- | :--- |
| **Esdras Amedjiko** | `@EsdrasKoami` | `esdras.amedjiko@gmail.com` | Lead Développeur Backend & Architecture |
| **Jérémy Beausoleil** | `@Retsnow` | `jeremysoleil5@gmail.com` | Scrum Master & Responsable QA |
| **Émile** | `@Emile2329015` | `emile.collaborateur@v3r.net` | Développeur Fullstack |
| **Lilia Keren** | `@liliakeren08` | `kerenbombo08@gmail.com` | Responsable UI/UX & Accessibilité |

---

##  TABLE DES MATIÈRES

1. **Première Page Obligatoire : Bilan des Fonctions Incomplètes et Bugs Restants**
   * 1.1. Liste des éléments et traitements incomplets (Scope V2)
   * 1.2. Liste des bugs connus et comportements limites sous surveillance
2. **Ordre de Démonstration et Catalogue des Visuels**
   * *Visuel 1 : Babillard Public des Activités Trifluviennes (`Home.razor`)*
   * *Visuel 2 : Filtrage Multicritère et Tri par Proximité Géographique*
   * *Visuel 3 : Fiche Détaillée d'une Activité Municipale (`DetailsActivite.razor`)*
   * *Visuel 4 : Formulaire d'Inscription et Compte à Rebours du Hold de 10 min (`InscriptionPage.razor`)*
   * *Visuel 5 : Confirmation d'Inscription et Téléchargement iCalendar (.ics)*
   * *Visuel 6 : Écran d'Annulation Autonome par Jeton Sécurisé (`DesinscriptionPage.razor`)*
   * *Visuel 7 : Inscription en File d'Attente Automatique (FIFO)*
   * *Visuel 8 : Boîte à Idées et Vote Citoyen Participatif*
   * *Visuel 9 : Portail d'Authentification des Employés Municipaux (`ConnexionAdmin.razor`)*
   * *Visuel 10 : Tableau de Bord Administratif & Statistiques de Fréquentation (`AdminDashboard.razor`)*
   * *Visuel 11 : Console de Gestion des Activités (Création & Édition) (`AdminActivites.razor`)*
   * *Visuel 12 : Feuille d'Émargement des Participants et Export CSV Excel (`ParticipantTable.razor`)*
   * *Visuel 13 : Portail Personnel du Participant — Mon Espace Citoyen (`MesInscriptionsPage.razor`)*
3. **Guide Utilisateur Complet (Aide en Mode Texte)**
   * 3.1. Guide du Citoyen Trifluvien
   * 3.2. Guide de l'Administrateur et Gestionnaire Municipal

---

## 1. PREMIÈRE PAGE OBLIGATOIRE : BILAN DES FONCTIONS INCOMPLÈTES ET BUGS RESTANTS

Conformément aux exigences méthodologiques de génie logiciel et dans un souci de transparence technique professionnelle, voici l'état des lieux exact des fonctions non finalisées et des comportements limites identifiés à l'issue du Sprint 4.

### 1.1. Liste des Éléments (Fonctions, Traitements) Incomplets

1. **Passerelle de Paiement en Ligne (Moneris / Stripe) :**
   * *État actuel :* Le projet gère à 100% les activités municipales gratuites (qui constituent la totalité des activités actuelles du mandat de la Ville).
   * *Incomplet :* Le modèle de données supporte un champ tarifaire, mais la passerelle bancaire avec encaissement direct par carte de crédit n'est pas connectée.
2. **Canal de Notification par SMS (Twilio / Messagerie Mobile) :**
   * *État actuel :* Les confirmations et annulations sont acheminées par courriel SMTP résilient et par génération de fichiers `.ics`.
   * *Incomplet :* L'envoi automatique de rappels par SMS la veille de l'événement n'est pas déployé (réservé à la phase SaaS payante multi-villes).
3. **Cartographie Vectorielle Interactive Enrichie (Leaflet / Mapbox) :**
   * *État actuel :* Le calcul mathématique de distance par formule géodésique de Haversine fonctionne avec précision et filtre les activités en Mauricie.
   * *Incomplet :* L'affichage visuel dynamique sous forme de carte géographique interactive avec punaises cliquables est simulé par coordonnées et liens externes, sans composant cartographique intégré pleine page.
4. **Capsules Vidéo d'Aide :**
   * *État actuel :* Le guide utilisateur complet est rédigé en mode texte structuré avec captures et instructions pas-à-pas à la fin du présent document.
   * *Incomplet :* Les capsules vidéo de démonstration commentées feront l'objet du livrable de soutenance finale.

### 1.2. Liste des Bugs Restants et Cas Limites Identifiés

1. **Désactivation de JavaScript côté Client et Compte à Rebours Visuel :**
   * *Symptôme :* Si un citoyen utilise un navigateur avec JavaScript entièrement désactivé, le compte à rebours visuel (10:00 -> 00:00) du "Hold" sur la page d'inscription reste figé.
   * *Impact :* Mineur. Côté serveur, la réservation temporaire expire tout de même rigoureusement après 10 minutes grâce au service d'arrière-plan `TacheNettoyageReservations`.
2. **Reconnaissance Native du fichier `.ics` sur Certains Anciens Webmails :**
   * *Symptôme :* Sur certaines anciennes versions d'Outlook Web, le fichier iCalendar téléchargé nécessite d'être glissé manuellement dans l'agenda au lieu d'un ajout automatique en un clic.
   * *Impact :* Négligeable. Le fichier RFC 5545 est parfaitement valide sur Google Agenda, Apple Calendar et iOS/Android.
3. **Rafraîchissement Automatique du Statut de la File d'Attente sans Rechargement :**
   * *Symptôme :* Si un citoyen est sur la page d'une activité complète et qu'une place se libère, il doit rafraîchir la page ou naviguer pour voir le bouton "S'inscrire" redevenir vert s'il n'était pas inscrit dans la file.
   * *Impact :* Faible. SignalR ou WebSocket en direct pourra être intégré en V2.

---

## 2. ORDRE DE DÉMONSTRATION ET CATALOGUE DES VISUELS

*(Note pour l'impression finale : Chaque visuel ci-dessous est mis en page selon la règle d'une seule interface par feuille, recto seulement).*

---

### VISUEL 1 : BABILLARD PUBLIC DES ACTIVITÉS TRIFLUVIENNES (`Home.razor`)

* **Ordre de Démonstration :** Écran #1 — Point d'entrée citoyen
* **Rôle de l'interface :** Accueil des résidents de Trois-Rivières, affichage du catalogue d'activités sous forme de cartes élégantes avec images, date, heure, lieu et indicateur du nombre de places disponibles en temps réel.
* **Données représentatives affichées :**
  - "Soirée estivale en musique au bord du fleuve" — Parc portuaire, 15 places disponibles.
  - "FestiVoix — Bénévolat culturel 2026" — Scène principale, complet (file d'attente active).
  - "Initiation au kayak sur la rivière Saint-Maurice" — Club nautique, 4 places restantes.
* **Composants clés :** Bannière d'accessibilité (contrôle de taille de police A- / A+), barre de recherche textuelle, indicateurs de jauge avec code couleur (Vert = Places disponibles, Orange = Moins de 5 places, Rouge = Complet).

---

### VISUEL 2 : FILTRAGE MULTICRITÈRE ET TRI PAR PROXIMITÉ GÉOGRAPHIQUE

* **Ordre de Démonstration :** Écran #2 — Recherche ciblée
* **Rôle de l'interface :** Permet d'affiner les résultats par secteur (Trois-Rivières-Ouest, Centre-Ville, Cap-de-la-Madeleine, Sainte-Marthe-du-Cap, Pointe-du-Lac) et de trier selon la distance kilométrique de l'usager grâce à la formule de Haversine.
* **Données représentatives :**
  - Sélection du quartier : "Centre-Ville".
  - Rayon de proximité : "Moins de 5 km".
  - Tri sélectionné : "Par date croissante".

---

### VISUEL 3 : FICHE DÉTAILLÉE D'UNE ACTIVITÉ MUNICIPALE (`DetailsActivite.razor`)

* **Ordre de Démonstration :** Écran #3 — Détails de l'événement
* **Rôle de l'interface :** Fournit la description complète de l'activité, les consignes d'accès, le matériel requis (ex: vêtements de sport, bouteille d'eau), les coordonnées géographiques et le bouton d'action principale ("Réserver ma place").
* **Données représentatives :**
  - Activité : "Atelier de taille d'arbres fruitiers urbains".
  - Organisateur : Service des parcs et espaces verts de Trois-Rivières.
  - Matériel requis : "Gants de jardinage et sécateur personnel si possible".
  - Statut : Bouton "S'inscrire (10 places restantes)".

---

### VISUEL 4 : FORMULAIRE D'INSCRIPTION AVEC "HOLD" DE 10 MINUTES (`InscriptionPage.razor`)

* **Ordre de Démonstration :** Écran #4 — Processus d'inscription sécurisé, familial et adapté
* **Rôle de l'interface :** Saisie des coordonnées du citoyen avec réservation exclusive temporaire. Le badge clignotant affiche un compte à rebours garantissant que la place ne peut pas être réservée par quelqu'un d'autre pendant la saisie. Intègre également la sélection du nombre de places (1 à 4 billets pour inscription familiale ou de groupe) et un champ pour signaler d'éventuels besoins particuliers ou contraintes d'accessibilité (PMR, allergies).
* **Données représentatives :**
  - Nom : Tremblay
  - Prénom : Jean
  - Courriel : `jean.tremblay@gmail.com`
  - Nombre de places : 2 places (duo)
  - Besoins particuliers / accessibilité : "Accès fauteuil roulant (PMR)"
  - Case à cocher obligatoire : "J'accepte que mes renseignements soient utilisés exclusivement pour la gestion de cette activité conformément à la Loi 25".
  - Compteur visible : "Votre place est réservée pendant 09:42".

---

### VISUEL 5 : CONFIRMATION D'INSCRIPTION & TÉLÉCHARGEMENT `.ICS`

* **Ordre de Démonstration :** Écran #5 — Succès de la transaction
* **Rôle de l'interface :** Reçu officiel d'inscription avec numéro de dossier, rappel des consignes sanitaires et bouton d'action "Ajouter à mon calendrier (.ics)".
* **Données représentatives :**
  - Message : "Félicitations Jean ! Votre place est confirmée."
  - Numéro de confirmation : `TR-2026-8841`
  - Bouton interactif : Génère et télécharge instantanément le fichier `activite-3.ics` au standard RFC 5545.

---

### VISUEL 6 : ÉCRAN D'ANNULATION AUTONOME PAR JETON UNIQUE (`DesinscriptionPage.razor`)

* **Ordre de Démonstration :** Écran #6 — Libération citoyenne de place
* **Rôle de l'interface :** Permet à un citoyen d'annuler sa participation sans devoir appeler l'hôtel de ville ni créer de compte, au moyen de son lien sécurisé unique.
* **Données représentatives :**
  - Jeton : `a4f810e2-76b9-4a9c-bf3d-92d5c1926e84`
  - Message de confirmation : "Votre inscription à l'activité a bien été annulée. Votre place a immédiatement été remise à la disposition de la communauté trifluvienne."

---

### VISUEL 7 : INSCRIPTION EN FILE D'ATTENTE AUTOMATIQUE (FIFO)

* **Ordre de Démonstration :** Écran #7 — Gestion de la surcapacité
* **Rôle de l'interface :** Affichée lorsqu'une activité affiche complet. Permet de rejoindre la file d'attente avec indication transparente de la position.
* **Données représentatives :**
  - Activité : "Atelier de poterie parent-enfant (Complet)".
  - Bouton : "Rejoindre la file d'attente (Position actuelle : #2)".
  - Traitement backend : Dès qu'une annulation survient sur le Visuel 6, le système promeut automatiquement Jean à la position #1 en participant confirmé et émet sa confirmation.

---

### VISUEL 8 : BOÎTE À IDÉES ET VOTE CITOYEN PARTICIPATIF

* **Ordre de Démonstration :** Écran #8 — Démocratie participative locale
* **Rôle de l'interface :** Permet aux résidents de soumettre des idées d'ateliers municipaux et d'appuyer les propositions d'autres citoyens par un vote populaire.
* **Données représentatives :**
  - Idée en tête : "Grand nettoyage citoyen des berges du Saint-Maurice" — 52 votes.
  - Idée #2 : "Atelier communautaire de réparation de vélos" — 34 votes.
  - Bouton interactif : "Voter pour cette idée (+1)".

---

### VISUEL 9 : PORTAIL D'AUTHENTIFICATION DE LA VILLE (`ConnexionAdmin.razor`)

* **Ordre de Démonstration :** Écran #9 — Accès sécurisé employés municipaux
* **Rôle de l'interface :** Formulaire de connexion pour les gestionnaires avec protection contre les attaques de force brute et mot de passe chiffré PBKDF2.
* **Données représentatives :**
  - Identifiant de test : `admin@v3r.net`
  - Mot de passe : `Admin123!`
  - Rôle attribué : "Administrateur Municipal".

---

### VISUEL 10 : TABLEAU DE BORD ADMINISTRATIF (`AdminDashboard.razor`)

* **Ordre de Démonstration :** Écran #10 — Vue d'ensemble stratégique
* **Rôle de l'interface :** KPI municipaux en temps réel : nombre total d'activités actives, cumul des inscriptions, taux moyen de remplissage des salles (91%) et alertes d'activités fermant à H-24.
* **Données représentatives :**
  - 17 activités enregistrées
  - 184 citoyens inscrits au total
  - Jauge globale : 88.5% de fréquentation.

---

### VISUEL 11 : CONSOLE DE GESTION CRUD DES ACTIVITÉS (`AdminActivites.razor`)

* **Ordre de Démonstration :** Écran #11 — Opérations de gestion
* **Rôle de l'interface :** Tableau de données complet avec actions : "Ajouter une activité", "Modifier", "Fermer les inscriptions", "Supprimer".
* **Données représentatives :**
  - Modal d'édition d'une activité avec champs de saisie pour coordonnées GPS, jauge maximale et matériel requis.

---

### VISUEL 12 : ÉMARGEMENT TERRAIN EN TEMPS RÉEL ET EXPORT CSV EXCEL (`ParticipantTable.razor`)

* **Ordre de Démonstration :** Écran #12 — Pointage sur le terrain et rapport d'émargement
* **Rôle de l'interface :** Console d'émargement interactive et feuille de présence officielle. Permet aux animateurs municipaux et coordonnateurs de pointer en temps réel chaque participant en un seul clic (`Présent`, `Absent`, `Retard`), de visualiser le nombre de billets réservés par groupe/famille (1 à 4 places), de consulter les besoins particuliers signalés (PMR, allergies) et d'exporter la liste conforme Loi 25 en format CSV pour Excel.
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

### VISUEL 13 : PORTAIL PERSONNEL DU PARTICIPANT (`MesInscriptionsPage.razor`)

* **Ordre de Démonstration :** Écran #13 — Espace citoyen unifié & multi-locataires
* **Rôle de l'interface :** Espace personnel permettant à n'importe quel résident de saisir son adresse courriel pour accéder en un coup d'œil à l'ensemble de ses billets, de ses réservations actives, de son rang en file d'attente (FIFO) et de son historique multi-locataires (Ville de Trois-Rivières, FestiVoix, Cégep, Club Plein Air).
* **Données représentatives affichées :**
  - Profil citoyen : "Jean Tremblay (jean.tremblay@v3r.net)"
  - Inscription active : "Soirée estivale en musique au bord du fleuve" — Ville de Trois-Rivières (Boutons : "Agenda (.ics)", "Annuler")
  - Inscription en attente : "FestiVoix — Bénévolat culturel 2026" — Position #1 sur la liste d'attente
  - Historique : "Fête du patrimoine trifluvien" — Complétée
  - Actions immédiates : Téléchargement iCalendar ou annulation de réservation sans mot de passe complexe.

---

## 3. GUIDE UTILISATEUR COMPLET (AIDE EN MODE TEXTE)

### 3.1. Guide du Citoyen Trifluvien

#### Étape 1 : Rechercher une activité
1. Rendez-vous sur la page d'accueil de la plateforme.
2. Utilisez la barre de recherche pour taper un mot-clé (ex: *kayak, musique, enfants, vélo*).
3. Sélectionnez votre secteur ou quartier dans le menu déroulant.
4. Cliquez sur la carte de l'activité pour consulter son descriptif détaillé.

#### Étape 2 : Réserver une place
1. Sur la fiche de l'activité, cliquez sur le bouton vert **"S'inscrire"**.
2. Dès l'ouverture de la page d'inscription, une place vous est temporairement réservée pendant **10 minutes** (indiqué par le compte à rebours).
3. Saisissez votre **Prénom**, votre **Nom** et votre **Adresse courriel**.
4. Cochez la case de consentement Loi 25.
5. Cliquez sur **"Confirmer mon inscription"**.

#### Étape 3 : Conserver et utiliser votre billet
1. La page de confirmation s'affiche avec votre numéro d'inscription.
2. Cliquez sur le bouton **"Ajouter à mon calendrier (.ics)"** pour enregistrer l'événement directement dans l'application calendrier de votre téléphone ou ordinateur.
3. Vous recevez simultanément un courriel récapitulatif contenant les coordonnées de l'activité ainsi que votre lien d'annulation personnalisé.

#### Étape 4 : Annuler une inscription en cas d'imprévu
1. Ouvrez votre courriel de confirmation ou cliquez sur le lien d'annulation.
2. Sur la page d'annulation, cliquez sur **"Confirmer l'annulation"**.
3. Votre place est instantanément libérée pour un autre résident ou attribuée au premier citoyen en attente.

#### Étape 5 : Proposer une idée ou voter
1. Accédez à l'onglet **"Démocratie Participative / Idées"**.
2. Parcourez les propositions de vos concitoyens et cliquez sur **"Voter (+1)"** pour soutenir un projet.
3. Pour soumettre une nouvelle idée, remplissez le formulaire avec un titre, une brève description et votre quartier.

---

### 3.2. Guide de l'Administrateur et Gestionnaire Municipal

#### Étape 1 : Connexion à l'espace d'administration
1. Cliquez sur le lien **"Connexion Administration"** en bas de page.
2. Saisissez votre identifiant municipal (ex: `admin@v3r.net`) et votre mot de passe (`Admin123!`).
3. Après validation, vous êtes redirigé vers le tableau de bord de supervision.

#### Étape 2 : Créer ou modifier une activité
1. Dans le menu de gauche, sélectionnez **"Gestion des Activités"**.
2. Cliquez sur le bouton **"+ Nouvelle Activité"**.
3. Renseignez le titre, la description, la date de début, l'heure, le lieu physique, le quartier et la capacité maximale de la salle.
4. Cliquez sur **"Enregistrer"** : l'activité est immédiatement visible sur le babillard public.

#### Étape 3 : Exporter la liste des participants pour les animateurs
1. Dans la liste des activités, cliquez sur l'icône **"Voir les participants"** de l'événement désiré.
2. La liste complète des inscrits confirmés et des personnes en attente s'affiche.
3. Cliquez sur le bouton **" Exporter en CSV (Excel)"**.
4. Le fichier généré intègre le format standard UTF-8 BOM, s'ouvrant immédiatement et proprement dans Microsoft Excel avec toutes les colonnes d'émargement prêtes pour impression papier.

---
*Fin du Document 2 — Visuels, Bugs et Guide Utilisateur.*
