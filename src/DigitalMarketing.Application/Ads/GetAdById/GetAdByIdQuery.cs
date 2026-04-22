using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdById;

public record GetAdByIdQuery(Guid AdId) : IRequest<AdDto>;
