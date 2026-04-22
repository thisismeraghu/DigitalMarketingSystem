using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Application.Common.DTOs;

namespace DigitalMarketing.Application.Common.Interfaces;

public interface IPlatformApiClient
{
    Task<string> PublishAdAsync(Ad ad, PlatformType platform, CancellationToken ct = default);
    Task PauseAdAsync(string externalAdId, PlatformType platform, CancellationToken ct = default);
    Task<AdStatsDto> GetAdStatsAsync(string externalAdId, PlatformType platform, CancellationToken ct = default);
}
