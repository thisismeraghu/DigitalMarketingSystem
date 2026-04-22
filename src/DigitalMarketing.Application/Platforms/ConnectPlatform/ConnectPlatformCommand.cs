using MediatR;

namespace DigitalMarketing.Application.Platforms.ConnectPlatform;

public record ConnectPlatformCommand(string Type, string OAuthToken, string WebhookSecret) : IRequest<Guid>;
