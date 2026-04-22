using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Leads.GetLeadsByClient;

public record GetLeadsByClientQuery(Guid ClientId, DateTime? From = null, DateTime? To = null) : IRequest<IReadOnlyList<LeadDto>>;
