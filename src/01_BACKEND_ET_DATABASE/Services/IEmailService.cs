namespace EngagementCitoyen.Backend.Services;

/// <summary>
/// Contrat de service pour l'envoi asynchrone des confirmations par courriel
/// Conforme aux spécifications de l'équipe (IntegrationContrat.md)
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envoie une confirmation d'inscription de façon asynchrone.
    /// Ne doit pas modifier la base de données ni lever d'exception bloquante.
    /// </summary>
    /// <param name="courriel">Courriel du citoyen</param>
    /// <param name="prenom">Prénom du citoyen</param>
    /// <param name="nom">Nom du citoyen</param>
    /// <param name="nomActivite">Nom de l'activité municipale</param>
    /// <param name="lienAnnulation">Lien sécurisé pour libérer la place en cas d'empêchement</param>
    Task EnvoyerConfirmationInscriptionAsync(string courriel, string prenom, string nom, string nomActivite, string? lienAnnulation = null);

    /// <summary>
    /// Envoie une confirmation d'inscription avec le nombre de places réservées.
    /// </summary>
    Task EnvoyerConfirmationInscriptionAsync(string courriel, string prenom, string nom, string nomActivite, string? lienAnnulation, int nombrePlaces) =>
        EnvoyerConfirmationInscriptionAsync(courriel, prenom, nom, nomActivite, lienAnnulation);

    /// <summary>
    /// Envoie une notification lorsqu'un citoyen est promu de la liste d'attente à une inscription confirmée.
    /// </summary>
    Task EnvoyerNotificationPromotionListeAttenteAsync(string courriel, string prenom, string nom, string nomActivite, string? lienAnnulation = null);

    /// <summary>
    /// Envoie un courriel officiel de confirmation d'inscription sur la liste d'attente avec son rang FIFO et consignes.
    /// </summary>
    Task EnvoyerConfirmationListeAttenteAsync(string courriel, string prenom, string nom, string nomActivite, int position, string? lienAnnulation = null) => Task.CompletedTask;

    /// <summary>
    /// Envoie un courriel de validation pour confirmer l'adresse courriel et finaliser la réservation temporaire de 20 minutes.
    /// </summary>
    Task EnvoyerValidationCourrielAsync(string courriel, string prenom, string nom, string nomActivite, string lienValidation, int minutesExpiration = 20) => Task.CompletedTask;

    /// <summary>
    /// Envoie un courriel de validation pour confirmer l'adresse courriel avec le nombre de places réservées.
    /// </summary>
    Task EnvoyerValidationCourrielAsync(string courriel, string prenom, string nom, string nomActivite, string lienValidation, int minutesExpiration, int nombrePlaces) =>
        EnvoyerValidationCourrielAsync(courriel, prenom, nom, nomActivite, lienValidation, minutesExpiration);
}
