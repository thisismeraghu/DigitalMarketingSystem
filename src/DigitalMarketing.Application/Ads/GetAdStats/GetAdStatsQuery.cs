using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdStats;

public record GetAdStatsQuery(Guid AdId) : IRequest<AdStatsDto>;
