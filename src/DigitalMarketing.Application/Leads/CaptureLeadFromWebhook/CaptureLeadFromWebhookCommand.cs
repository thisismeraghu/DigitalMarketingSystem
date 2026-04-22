using MediatR;

namespace DigitalMarketing.Application.Leads.CaptureLeadFromWebhook;

public record CaptureLeadFromWebhookCommand(
    string AdExternalId,
    string Platform,
    string PhoneNumber,
    string? Name,
    string? Email,
    string RawPayload) : IRequest<Guid>;
