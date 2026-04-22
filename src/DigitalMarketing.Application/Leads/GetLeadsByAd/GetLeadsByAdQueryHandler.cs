using AutoMapper;
using DigitalMarketing.Application.Common;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Leads.GetLeadsByAd;

public class GetLeadsByAdQueryHandler : IRequestHandler<GetLeadsByAdQuery, PagedResult<LeadDto>>
{
    private readonly ILeadRepository _leadRepository;
    private readonly IMapper _mapper;

    public GetLeadsByAdQueryHandler(ILeadRepository leadRepository, IMapper mapper)
    {
        _leadRepository = leadRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<LeadDto>> Handle(GetLeadsByAdQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _leadRepository.GetByAdIdAsync(
            new AdId(request.AdId), request.Page, request.PageSize, cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<LeadDto>>(items);
        return new PagedResult<LeadDto>(dtos, total, request.Page, request.PageSize);
    }
}
