using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdsByClient;

public record GetAdsByClientQuery(Guid ClientId, string? Status = null) : IRequest<IReadOnlyList<AdDto>>;
