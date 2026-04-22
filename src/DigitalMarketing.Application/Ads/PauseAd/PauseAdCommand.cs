using MediatR;

namespace DigitalMarketing.Application.Ads.PauseAd;

public record PauseAdCommand(Guid AdId) : IRequest;
