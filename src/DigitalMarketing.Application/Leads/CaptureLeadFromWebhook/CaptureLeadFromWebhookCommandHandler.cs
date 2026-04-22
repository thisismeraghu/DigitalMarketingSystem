using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Interfaces;
using MediatR;

namespace DigitalMarketing.Application.Leads.CaptureLeadFromWebhook;

public class CaptureLeadFromWebhookCommandHandler : IRequestHandler<CaptureLeadFromWebhookCommand, Guid>
{
    private readonly IAdRepository _adRepository;
    private readonly ILeadRepository _leadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CaptureLeadFromWebhookCommandHandler(
        IAdRepository adRepository,
        ILeadRepository leadRepository,
        IUnitOfWork unitOfWork)
    {
        _adRepository = adRepository;
        _leadRepository = leadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CaptureLeadFromWebhookCommand request, CancellationToken cancellationToken)
    {
        var platformType = Enum.Parse<PlatformType>(request.Platform, ignoreCase: true);

        var ad = await _adRepository.GetByExternalIdAsync(request.AdExternalId, platformType, cancellationToken)
            ?? throw new NotFoundException("Ad", $"ExternalId:{request.AdExternalId}");

        var lead = Lead.Capture(ad.Id, platformType, request.PhoneNumber, request.Name, request.Email, request.RawPayload);
        _leadRepository.Add(lead);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return lead.Id;
    }
}
