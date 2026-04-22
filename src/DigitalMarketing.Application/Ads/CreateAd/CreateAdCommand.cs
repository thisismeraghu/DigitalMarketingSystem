using MediatR;

namespace DigitalMarketing.Application.Ads.CreateAd;

public record CreateAdCommand(
    Guid ClientId,
    string Title,
    string Description,
    string CreativeType,
    string FileUrl,
    List<string> TargetPlatforms) : IRequest<Guid>;
