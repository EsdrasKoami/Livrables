IEmailService

Responsabilité :
- Envoyer une confirmation d'inscription.

Entrées nécessaires :
- Courriel
- Nom et prenom
- Nom d'activité

Contenu attendu :
- Message de confirmation contenant le prénom, le nom et le nom de l'activité.

Sortie :
- Aucune valeur directe
- Retourne une Task pour permettre l'appel asynchrone

Asynchrone :
- Oui

Ne doit pas faire :
- Ne doit pas faire :
- Ne doit pas inscrire le citoyen à l'activité.
- Ne doit pas vérifier si l'activité est complète.
- Ne doit pas vérifier les doublons d'inscription.
- Ne doit pas modifier les données dans la base de données.
- Ne doit pas décider si l'inscription est valide ou non.
- Ne doit pas gérer l'interface utilisateur.



ICsvService

Responsabilité :
- Convertir une liste de participants au format CSV.
- Générer le contenu d'un fichier .csv contenant la liste des personnes inscrites à une activité.

Entrées nécessaires :
- Nom et prenom des participants

Contenu attendu :
- Prénom
- Nom
- Une ligne par participant

Sortie :
- Contenu pouvant être exporté sous forme de fichier .csv

Asynchrone :
- Non

Ne doit pas faire :
- Créer ou récupérer lui-même la liste des participants.
- Aller chercher les participants dans la base de données.
- Inclure des renseignements non nécessaires comme le courriel ou la date d'inscription.
- Modifier les inscriptions.
- Gérer le téléchargement dans l'interface utilisateur.