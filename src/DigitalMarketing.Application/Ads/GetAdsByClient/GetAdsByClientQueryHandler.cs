using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdsByClient;

public class GetAdsByClientQueryHandler : IRequestHandler<GetAdsByClientQuery, IReadOnlyList<AdDto>>
{
    private readonly IAdRepository _adRepository;
    private readonly IMapper _mapper;

    public GetAdsByClientQueryHandler(IAdRepository adRepository, IMapper mapper)
    {
        _adRepository = adRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AdDto>> Handle(GetAdsByClientQuery request, CancellationToken cancellationToken)
    {
        AdStatus? status = null;
        if (!string.IsNullOrWhiteSpace(request.Status))
            status = Enum.Parse<AdStatus>(request.Status, ignoreCase: true);

        var ads = await _adRepository.GetByClientIdAsync(new ClientId(request.ClientId), status, cancellationToken);
        return _mapper.Map<IReadOnlyList<AdDto>>(ads);
    }
}
