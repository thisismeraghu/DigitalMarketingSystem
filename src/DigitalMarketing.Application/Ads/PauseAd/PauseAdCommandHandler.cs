using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.PauseAd;

public class PauseAdCommandHandler : IRequestHandler<PauseAdCommand>
{
    private readonly IAdRepository _adRepository;
    private readonly IPlatformApiClientFactory _platformApiClientFactory;
    private readonly IUnitOfWork _unitOfWork;

    public PauseAdCommandHandler(
        IAdRepository adRepository,
        IPlatformApiClientFactory platformApiClientFactory,
        IUnitOfWork unitOfWork)
    {
        _adRepository = adRepository;
        _platformApiClientFactory = platformApiClientFactory;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PauseAdCommand request, CancellationToken cancellationToken)
    {
        var ad = await _adRepository.GetByIdAsync(new AdId(request.AdId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Ad.Ad), request.AdId);

        foreach (var platform in ad.TargetPlatforms)
        {
            var externalId = ad.GetExternalId(platform);
            if (externalId is not null)
            {
                var client = _platformApiClientFactory.Create(platform);
                await client.PauseAdAsync(externalId, platform, cancellationToken);
            }
        }

        ad.Pause();
        _adRepository.Update(ad);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
