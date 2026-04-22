using DigitalMarketing.Domain.Aggregates.Platform;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Platforms.ConnectPlatform;

public class ConnectPlatformCommandHandler : IRequestHandler<ConnectPlatformCommand, Guid>
{
    private readonly IPlatformRepository _platformRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ConnectPlatformCommandHandler(IPlatformRepository platformRepository, IUnitOfWork unitOfWork)
    {
        _platformRepository = platformRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(ConnectPlatformCommand request, CancellationToken cancellationToken)
    {
        var type = Enum.Parse<PlatformType>(request.Type, ignoreCase: true);
        var platform = Platform.Connect(type, request.OAuthToken, request.WebhookSecret);
        _platformRepository.Add(platform);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return platform.Id;
    }
}
