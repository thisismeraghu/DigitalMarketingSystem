using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Platforms.GetAllPlatforms;

public record GetAllPlatformsQuery() : IRequest<IReadOnlyList<PlatformDto>>;
