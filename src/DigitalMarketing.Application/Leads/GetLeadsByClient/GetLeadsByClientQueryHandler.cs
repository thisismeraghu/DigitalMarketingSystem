using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Leads.GetLeadsByClient;

public class GetLeadsByClientQueryHandler : IRequestHandler<GetLeadsByClientQuery, IReadOnlyList<LeadDto>>
{
    private readonly ILeadRepository _leadRepository;
    private readonly IMapper _mapper;

    public GetLeadsByClientQueryHandler(ILeadRepository leadRepository, IMapper mapper)
    {
        _leadRepository = leadRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<LeadDto>> Handle(GetLeadsByClientQuery request, CancellationToken cancellationToken)
    {
        var leads = await _leadRepository.GetByClientIdAsync(
            new ClientId(request.ClientId), request.From, request.To, cancellationToken);

        return _mapper.Map<IReadOnlyList<LeadDto>>(leads);
    }
}
