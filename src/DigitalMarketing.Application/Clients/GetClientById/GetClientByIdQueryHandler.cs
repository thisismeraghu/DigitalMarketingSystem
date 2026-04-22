using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Clients.GetClientById;

public class GetClientByIdQueryHandler : IRequestHandler<GetClientByIdQuery, ClientDto>
{
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;

    public GetClientByIdQueryHandler(IClientRepository clientRepository, IMapper mapper)
    {
        _clientRepository = clientRepository;
        _mapper = mapper;
    }

    public async Task<ClientDto> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(new ClientId(request.ClientId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Client.Client), request.ClientId);

        return _mapper.Map<ClientDto>(client);
    }
}
