using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Ads.GetAdById;

public class GetAdByIdQueryHandler : IRequestHandler<GetAdByIdQuery, AdDto>
{
    private readonly IAdRepository _adRepository;
    private readonly IMapper _mapper;

    public GetAdByIdQueryHandler(IAdRepository adRepository, IMapper mapper)
    {
        _adRepository = adRepository;
        _mapper = mapper;
    }

    public async Task<AdDto> Handle(GetAdByIdQuery request, CancellationToken cancellationToken)
    {
        var ad = await _adRepository.GetByIdAsync(new AdId(request.AdId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Ad.Ad), request.AdId);

        return _mapper.Map<AdDto>(ad);
    }
}
