using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdStats;

public class GetAdStatsQueryHandler : IRequestHandler<GetAdStatsQuery, AdStatsDto>
{
    private readonly IAdRepository _adRepository;
    private readonly IPlatformApiClientFactory _platformApiClientFactory;

    public GetAdStatsQueryHandler(IAdRepository adRepository, IPlatformApiClientFactory platformApiClientFactory)
    {
        _adRepository = adRepository;
        _platformApiClientFactory = platformApiClientFactory;
    }

    public async Task<AdStatsDto> Handle(GetAdStatsQuery request, CancellationToken cancellationToken)
    {
        var ad = await _adRepository.GetByIdAsync(new AdId(request.AdId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Ad.Ad), request.AdId);

        long totalViews = 0, totalReach = 0, totalImpressions = 0, totalClicks = 0;

        foreach (var platform in ad.TargetPlatforms)
        {
            var externalId = ad.GetExternalId(platform);
            if (externalId is null) continue;

            var client = _platformApiClientFactory.Create(platform);
            var stats = await client.GetAdStatsAsync(externalId, platform, cancellationToken);
            totalViews += stats.Views;
            totalReach += stats.Reach;
            totalImpressions += stats.Impressions;
            totalClicks += stats.Clicks;
        }

        return new AdStatsDto(totalViews, totalReach, totalImpressions, totalClicks);
    }
}
