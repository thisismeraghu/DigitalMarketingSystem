using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Leads.DeleteLead;

public class DeleteLeadCommandHandler : IRequestHandler<DeleteLeadCommand>
{
    private readonly ILeadRepository _leadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteLeadCommandHandler(ILeadRepository leadRepository, IUnitOfWork unitOfWork)
    {
        _leadRepository = leadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await _leadRepository.GetByIdAsync(new LeadId(request.LeadId), cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Aggregates.Lead.Lead), request.LeadId);

        _leadRepository.Remove(lead);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
