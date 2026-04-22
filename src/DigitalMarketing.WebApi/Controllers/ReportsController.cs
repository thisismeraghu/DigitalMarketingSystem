using DigitalMarketing.Application.Ads.GetAdsByClient;
using DigitalMarketing.Application.Leads.GetLeadsByClient;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Aggregate ad performance summary per client</summary>
    [HttpGet("ads")]
    public async Task<IActionResult> AdPerformance([FromQuery] Guid clientId, CancellationToken ct)
    {
        var ads = await _mediator.Send(new GetAdsByClientQuery(clientId), ct);
        var report = ads.Select(a => new
        {
            a.Id,
            a.Title,
            a.Status,
            a.CreativeType,
            Platforms = a.TargetPlatforms,
            a.PublishedAt,
            a.CreatedAt
        });
        return Ok(report);
    }

    /// <summary>Lead count per ad grouped by date</summary>
    [HttpGet("leads")]
    public async Task<IActionResult> LeadsByDate(
        [FromQuery] Guid clientId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var leads = await _mediator.Send(new GetLeadsByClientQuery(clientId, from, to), ct);
        var grouped = leads
            .GroupBy(l => l.CapturedAt.Date)
            .Select(g => new
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Count = g.Count(),
                ByPlatform = g.GroupBy(l => l.Platform)
                              .ToDictionary(p => p.Key, p => p.Count())
            })
            .OrderBy(x => x.Date);
        return Ok(grouped);
    }
}
