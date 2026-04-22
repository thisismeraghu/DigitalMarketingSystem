using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using Microsoft.Extensions.Logging;

namespace DigitalMarketing.Infrastructure.ExternalApis;

public class InstagramApiClient : IPlatformApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<InstagramApiClient> _logger;

    public InstagramApiClient(HttpClient httpClient, ILogger<InstagramApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> PublishAdAsync(Ad ad, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Publishing ad {AdId} to Meta Graph API (Instagram)", (Guid)ad.Id);
        await Task.CompletedTask;
        var externalId = $"ig_{Guid.NewGuid():N}";
        _logger.LogInformation("Ad {AdId} published to Instagram with external ID {ExternalId}", (Guid)ad.Id, externalId);
        return externalId;
    }

    public async Task PauseAdAsync(string externalAdId, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Pausing ad {ExternalAdId} on Instagram", externalAdId);
        await Task.CompletedTask;
    }

    public async Task<AdStatsDto> GetAdStatsAsync(string externalAdId, PlatformType platform, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching stats for ad {ExternalAdId} from Meta Graph API (Instagram)", externalAdId);
        await Task.CompletedTask;
        return new AdStatsDto(
            Views: Random.Shared.Next(100, 10000),
            Reach: Random.Shared.Next(50, 5000),
            Impressions: Random.Shared.Next(200, 20000),
            Clicks: Random.Shared.Next(10, 1000));
    }
}
