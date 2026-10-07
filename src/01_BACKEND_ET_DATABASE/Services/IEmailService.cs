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
}
