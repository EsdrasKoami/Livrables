using EngagementCitoyen.Backend.Services;
using Microsoft.Extensions.Logging;

namespace EngagementCitoyen.Admin.Services;

/// <summary>
/// Implémentation du service courriel pour l'environnement de développement et de tests
/// Conforme au rôle de Module 4 (Jeremy Beausoleil) et IntegrationContrat.md
/// </summary>
public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
    {
        _logger = logger;
    }

    public Task EnvoyerValidationCourrielAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string lienValidation,
        int minutesExpiration = 20)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("✉️ [VÉRIFICATION COURRIEL - VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Réservation  : Place réservée temporairement pendant {Minutes} minutes.", minutesExpiration);
        _logger.LogInformation("Lien validation : {LienValidation}", lienValidation);
        _logger.LogInformation("Message      : Veuillez cliquer sur le lien ci-dessus dans les {Minutes} minutes pour confirmer votre inscription.", minutesExpiration);
        _logger.LogInformation("=================================================");

        return Task.CompletedTask;
    }

    public Task EnvoyerConfirmationInscriptionAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("📧 [CONFIRMATION INSCRIPTION VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Message      : Bonjour {Prenom} {Nom}, votre inscription à l'activité '{NomActivite}' est bien CONFIRMÉE !", prenom, nom, nomActivite);
        if (!string.IsNullOrWhiteSpace(lienAnnulation))
        {
            _logger.LogInformation("Désinscription: En cas d'empêchement, vous pouvez vous désinscrire et libérer votre place via : {LienAnnulation}", lienAnnulation);
        }
        _logger.LogInformation("=================================================");

        return Task.CompletedTask;
    }

    public Task EnvoyerNotificationPromotionListeAttenteAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("🎉 [PROMOTION DEPUIS LA LISTE D'ATTENTE - V3R]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Message      : Bonne nouvelle {Prenom} {Nom} ! Une place s'est libérée et votre inscription à '{NomActivite}' est maintenant CONFIRMÉE !", prenom, nom, nomActivite);
        if (!string.IsNullOrWhiteSpace(lienAnnulation))
        {
            _logger.LogInformation("Désinscription: En cas d'empêchement, vous pouvez vous désinscrire et libérer votre place via : {LienAnnulation}", lienAnnulation);
        }
        _logger.LogInformation("=================================================");

        return Task.CompletedTask;
    }

    public Task EnvoyerConfirmationListeAttenteAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        int position,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("⏳ [CONFIRMATION LISTE D'ATTENTE - VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Position FIFO: Rang #{Position} sur la liste d'attente", position);
        _logger.LogInformation("Message      : Bonjour {Prenom} {Nom}, vous êtes officiellement sur la liste d'attente en position #{Position}. Vous serez automatiquement promu(e) et avisé(e) par courriel dès qu'une place se libère.", prenom, nom, position);
        if (!string.IsNullOrWhiteSpace(lienAnnulation))
        {
            _logger.LogInformation("Désinscription: Pour vous retirer de la file : {LienAnnulation}", lienAnnulation);
        }
        _logger.LogInformation("=================================================");

        return Task.CompletedTask;
    }
}
