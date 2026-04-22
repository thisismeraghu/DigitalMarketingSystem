using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.PublishAd;

public class PublishAdCommandHandler : IRequestHandler<PublishAdCommand>
{
    private readonly IAdRepository _adRepository;
    private readonly IPlatformApiClientFactory _platformApiClientFactory;
    private readonly IUnitOfWork _unitOfWork;

    public PublishAdCommandHandler(
        IAdRepository adRepository,
        IPlatformApiClientFactory platformApiClientFactory,
        IUnitOfWork unitOfWork)
    {
        _adRepository = adRepository;
        _platformApiClientFactory = platformApiClientFactory;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PublishAdCommand request, CancellationToken cancellationToken)
    {
        var ad = await _adRepository.GetByIdAsync(new AdId(request.AdId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Ad.Ad), request.AdId);

        foreach (var platform in ad.TargetPlatforms)
        {
            var client = _platformApiClientFactory.Create(platform);
            var externalId = await client.PublishAdAsync(ad, platform, cancellationToken);
            ad.SetExternalId(platform, externalId);
        }

        ad.Publish();
        _adRepository.Update(ad);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
