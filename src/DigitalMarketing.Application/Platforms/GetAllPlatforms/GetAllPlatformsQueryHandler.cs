using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Platforms.GetAllPlatforms;

public class GetAllPlatformsQueryHandler : IRequestHandler<GetAllPlatformsQuery, IReadOnlyList<PlatformDto>>
{
    private readonly IPlatformRepository _platformRepository;
    private readonly IMapper _mapper;

    public GetAllPlatformsQueryHandler(IPlatformRepository platformRepository, IMapper mapper)
    {
        _platformRepository = platformRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PlatformDto>> Handle(GetAllPlatformsQuery request, CancellationToken cancellationToken)
    {
        var platforms = await _platformRepository.GetAllActiveAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<PlatformDto>>(platforms);
    }
}
