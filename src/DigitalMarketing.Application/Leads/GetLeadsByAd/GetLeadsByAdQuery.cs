using DigitalMarketing.Application.Common;
using DigitalMarketing.Application.Common.DTOs;
using MediatR;

namespace DigitalMarketing.Application.Leads.GetLeadsByAd;

public record GetLeadsByAdQuery(Guid AdId, int Page = 1, int PageSize = 50) : IRequest<PagedResult<LeadDto>>;
