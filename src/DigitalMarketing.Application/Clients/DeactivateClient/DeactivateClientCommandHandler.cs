using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Clients.DeactivateClient;

public class DeactivateClientCommandHandler : IRequestHandler<DeactivateClientCommand>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeactivateClientCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(new ClientId(request.ClientId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Client.Client), request.ClientId);

        client.Deactivate();
        _clientRepository.Update(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
