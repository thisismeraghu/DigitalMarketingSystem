using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.CreateAd;

public class CreateAdCommandHandler : IRequestHandler<CreateAdCommand, Guid>
{
    private readonly IAdRepository _adRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAdCommandHandler(IAdRepository adRepository, IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _adRepository = adRepository;
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAdCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(new ClientId(request.ClientId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Client.Client), request.ClientId);

        var creativeType = Enum.Parse<CreativeType>(request.CreativeType, ignoreCase: true);
        var platforms = request.TargetPlatforms
            .Select(p => Enum.Parse<PlatformType>(p, ignoreCase: true))
            .ToList();

        var ad = Ad.Create(client.Id, request.Title, request.Description, creativeType, request.FileUrl, platforms);
        _adRepository.Add(ad);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ad.Id;
    }
}
