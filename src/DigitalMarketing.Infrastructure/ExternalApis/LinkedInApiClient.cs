using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using Microsoft.Extensions.Logging;

namespace DigitalMarketing.Infrastructure.ExternalApis;

public class LinkedInApiClient : IPlatformApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LinkedInApiClient> _logger;

    public LinkedInApiClient(HttpClient httpClient, ILogger<LinkedInApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> PublishAdAsync(Ad ad, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Publishing ad {AdId} to LinkedIn Campaign Manager", (Guid)ad.Id);
        // Mock implementation — in production, POST to LinkedIn Campaign Manager API
        await Task.CompletedTask;
        var externalId = $"li_{Guid.NewGuid():N}";
        _logger.LogInformation("Ad {AdId} published to LinkedIn with external ID {ExternalId}", (Guid)ad.Id, externalId);
        return externalId;
    }

    public async Task PauseAdAsync(string externalAdId, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Pausing ad {ExternalAdId} on LinkedIn", externalAdId);
        await Task.CompletedTask;
        _logger.LogInformation("Ad {ExternalAdId} paused on LinkedIn", externalAdId);
    }

    public async Task<AdStatsDto> GetAdStatsAsync(string externalAdId, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching stats for ad {ExternalAdId} from LinkedIn Insights", externalAdId);
        await Task.CompletedTask;
        return new AdStatsDto(
            Views: Random.Shared.Next(100, 10000),
            Reach: Random.Shared.Next(50, 5000),
            Impressions: Random.Shared.Next(200, 20000),
            Clicks: Random.Shared.Next(10, 1000));
    }
}
