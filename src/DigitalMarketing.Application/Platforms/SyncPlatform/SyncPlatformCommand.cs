using MediatR;

namespace DigitalMarketing.Application.Platforms.SyncPlatform;

public record SyncPlatformCommand(Guid PlatformId) : IRequest;
