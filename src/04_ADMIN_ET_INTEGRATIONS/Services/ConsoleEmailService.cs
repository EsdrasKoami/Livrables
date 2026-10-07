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

    public Task EnvoyerConfirmationInscriptionAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("📧 [SIMULATION COURRIEL VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Message      : Bonjour {Prenom} {Nom}, votre inscription à l'activité '{NomActivite}' est bien confirmée.", prenom, nom, nomActivite);
        if (!string.IsNullOrWhiteSpace(lienAnnulation))
        {
            _logger.LogInformation("Annulation   : En cas d'empêchement, vous pouvez libérer votre place via : {LienAnnulation}", lienAnnulation);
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
            _logger.LogInformation("Annulation   : En cas d'empêchement, vous pouvez libérer votre place via : {LienAnnulation}", lienAnnulation);
        }
        _logger.LogInformation("=================================================");

        return Task.CompletedTask;
    }
}
