namespace EngagementCitoyen.Backend.Enums;

public enum StatutInscription
{
    EnAttente = 0,   // Place gelée pendant le remplissage du formulaire
    Confirmee = 1,   // Inscription finalisée
    Annulee = 2,     // Annulation citoyenne ou admin
    Expiree = 3,     // Gel de 10 minutes dépassé
    ListeAttente = 4 // Inscription en file d'attente quand l'activité est complète
}
