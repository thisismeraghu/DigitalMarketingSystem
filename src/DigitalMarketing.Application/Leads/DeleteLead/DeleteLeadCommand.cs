using MediatR;

namespace DigitalMarketing.Application.Leads.DeleteLead;

public record DeleteLeadCommand(Guid LeadId) : IRequest;
