using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Clients.UpdateClientPermissions;

public class UpdateClientPermissionsCommandHandler : IRequestHandler<UpdateClientPermissionsCommand>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClientPermissionsCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateClientPermissionsCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(new ClientId(request.ClientId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Client.Client), request.ClientId);

        client.UpdatePermissions(request.CanViewAds, request.CanViewLeads, request.CanViewStats, request.CanExportLeads);
        _clientRepository.Update(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
