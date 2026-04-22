using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DigitalMarketing.Infrastructure.BackgroundJobs;

public class AdStatsSyncJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AdStatsSyncJob> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

    public AdStatsSyncJob(IServiceProvider serviceProvider, ILogger<AdStatsSyncJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AdStatsSyncJob started. Syncing every {Interval} minutes", Interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SyncStatsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while syncing ad stats");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task SyncStatsAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var adRepository = scope.ServiceProvider.GetRequiredService<IAdRepository>();
        var platformApiClientFactory = scope.ServiceProvider.GetRequiredService<IPlatformApiClientFactory>();

        var publishedAds = await adRepository.GetByClientIdAsync(default, AdStatus.Published, ct);

        foreach (var ad in publishedAds)
        {
            foreach (var platform in ad.TargetPlatforms)
            {
                var externalId = ad.GetExternalId(platform);
                if (externalId is null) continue;

                try
                {
                    var client = platformApiClientFactory.Create(platform);
                    var stats = await client.GetAdStatsAsync(externalId, platform, ct);
                    _logger.LogInformation(
                        "Ad {AdId} ({Platform}): Views={Views}, Reach={Reach}, Impressions={Impressions}, Clicks={Clicks}",
                        (Guid)ad.Id, platform, stats.Views, stats.Reach, stats.Impressions, stats.Clicks);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to sync stats for ad {AdId} on {Platform}", (Guid)ad.Id, platform);
                }
            }
        }
    }
}
