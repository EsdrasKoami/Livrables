using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.BackgroundJobs;

/// <summary>
/// Tâche d'arrière-plan pour la conformité à la Loi 25 (Règle des 30 jours)
/// Exigence : Anonymisation des données d'inscription 30 jours après la tenue de l'activité.
/// </summary>
public class TacheRetentionLoi25 : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TacheRetentionLoi25> _logger;

    // Intervalle de vérification : toutes les heures
    private static readonly TimeSpan IntervalleVerification = TimeSpan.FromHours(1);

    public TacheRetentionLoi25(IServiceProvider serviceProvider, ILogger<TacheRetentionLoi25> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TacheRetentionLoi25 démarrée (Règle des 30 jours - Loi 25).");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TraiterAnonymisationAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du traitement de rétention Loi 25.");
            }

            await Task.Delay(IntervalleVerification, stoppingToken);
        }
    }

    private async Task TraiterAnonymisationAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // RÈGLE OFFICIELLE LOI 25 : 30 jours après la tenue de l'activité
        var seuilExpiration = DateTime.UtcNow.AddDays(-30);

        // Cibler les citoyens :
        // 1. Qui ne sont pas déjà anonymisés
        // 2. Dont TOUTES les inscriptions confirmées concernent des activités terminées depuis plus de 30 jours
        var citoyensAAnonymiser = await context.Citoyens
            .Include(c => c.Inscriptions)
                .ThenInclude(i => i.Activite)
            .Where(c => c.Nom != "ANONYMISÉ_LOI25" &&
                        c.DateCreation <= seuilExpiration &&
                        !c.Inscriptions.Any(i => i.Statut == StatutInscription.Confirmee &&
                                                 i.Activite.DateFin > seuilExpiration))
            .ToListAsync(stoppingToken);

        if (!citoyensAAnonymiser.Any())
        {
            return;
        }

        foreach (var citoyen in citoyensAAnonymiser)
        {
            // Anonymisation irréversible des champs sensibles selon la Loi 25
            citoyen.Nom = "ANONYMISÉ_LOI25";
            citoyen.Prenom = "LOI25";
            citoyen.Courriel = $"anonyme_{citoyen.Id}@rgpd-loi25.local";
            citoyen.Telephone = "000-000-0000";
        }

        await context.SaveChangesAsync(stoppingToken);
        _logger.LogWarning("Conformité Loi 25 : {Count} profils citoyens anonymisés après 30 jours.", citoyensAAnonymiser.Count);
    }
}

public class Loi25RetentionWorker : TacheRetentionLoi25
{
    public Loi25RetentionWorker(IServiceProvider serviceProvider, ILogger<TacheRetentionLoi25> logger)
        : base(serviceProvider, logger)
    {
    }
}
