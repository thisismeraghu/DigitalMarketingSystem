using MediatR;

namespace DigitalMarketing.Application.Ads.PublishAd;

public record PublishAdCommand(Guid AdId) : IRequest;
