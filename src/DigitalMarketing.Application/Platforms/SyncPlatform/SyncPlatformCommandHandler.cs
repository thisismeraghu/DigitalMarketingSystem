using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Platforms.SyncPlatform;

public class SyncPlatformCommandHandler : IRequestHandler<SyncPlatformCommand>
{
    private readonly IPlatformRepository _platformRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SyncPlatformCommandHandler(IPlatformRepository platformRepository, IUnitOfWork unitOfWork)
    {
        _platformRepository = platformRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(SyncPlatformCommand request, CancellationToken cancellationToken)
    {
        var platform = await _platformRepository.GetByIdAsync(new PlatformId(request.PlatformId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Platform.Platform), request.PlatformId);

        platform.RecordSync();
        _platformRepository.Update(platform);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
