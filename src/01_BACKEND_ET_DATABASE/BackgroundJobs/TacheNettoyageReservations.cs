using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.BackgroundJobs;

/// <summary>
/// Tâche d'arrière-plan de libération des réservations temporaires (20 minutes)
/// </summary>
public class TacheNettoyageReservations : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TacheNettoyageReservations> _logger;
    private readonly TimeSpan _intervalleVerification = TimeSpan.FromMinutes(1);

    public TacheNettoyageReservations(IServiceProvider serviceProvider, ILogger<TacheNettoyageReservations> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TacheNettoyageReservations démarrée (surveillance des réservations expirées)...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var maintenant = DateTime.UtcNow;

                var expirees = await context.Inscriptions
                    .Where(i => i.Statut == StatutInscription.EnAttente && i.DateExpiration <= maintenant)
                    .ToListAsync(stoppingToken);

                if (expirees.Any())
                {
                    var activiteIds = expirees.Select(i => i.ActiviteId).Distinct().ToList();

                    foreach (var item in expirees)
                    {
                        item.Statut = StatutInscription.Expiree;
                    }

                    await context.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("{Count} réservations temporaires expirées ont été libérées automatiquement.", expirees.Count);

                    var emailService = scope.ServiceProvider.GetService<EngagementCitoyen.Backend.Services.IEmailService>();
                    foreach (var actId in activiteIds)
                    {
                        await EngagementCitoyen.Backend.Services.ServiceListeAttente.PromouvoirProchainEnAttenteAsync(
                            context, actId, emailService, _logger);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du cycle de nettoyage des réservations expirées.");
            }

            await Task.Delay(_intervalleVerification, stoppingToken);
        }
    }
}

public class ReservationCleanupWorker : TacheNettoyageReservations
{
    public ReservationCleanupWorker(IServiceProvider serviceProvider, ILogger<TacheNettoyageReservations> logger)
        : base(serviceProvider, logger)
    {
    }
}
