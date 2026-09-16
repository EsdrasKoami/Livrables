using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.BackgroundJobs;

public class ReservationCleanupWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ReservationCleanupWorker> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

    public ReservationCleanupWorker(IServiceProvider serviceProvider, ILogger<ReservationCleanupWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReservationCleanupWorker démarré (surveillance des réservations expirées)...");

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
                    foreach (var item in expirees)
                    {
                        item.Statut = StatutInscription.Expiree;
                    }

                    await context.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("{Count} réservations expirées ont été libérées automatiquement.", expirees.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du cycle de nettoyage des réservations expirées.");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }
}
