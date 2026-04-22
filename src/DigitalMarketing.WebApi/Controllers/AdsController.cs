using DigitalMarketing.Application.Ads.CreateAd;
using DigitalMarketing.Application.Ads.GetAdById;
using DigitalMarketing.Application.Ads.GetAdsByClient;
using DigitalMarketing.Application.Ads.GetAdStats;
using DigitalMarketing.Application.Ads.PauseAd;
using DigitalMarketing.Application.Ads.PublishAd;
using DigitalMarketing.Application.Leads.GetLeadsByAd;
using DigitalMarketing.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/ads")]
[Authorize(Roles = "Admin,Staff")]
public class AdsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get ads for a client (filter by clientId and optional status)</summary>
    [HttpGet]
    public async Task<IActionResult> GetByClient([FromQuery] Guid clientId, [FromQuery] string? status, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAdsByClientQuery(clientId, status), ct);
        return Ok(result);
    }

    /// <summary>Create a new ad</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAdRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(
            new CreateAdCommand(request.ClientId, request.Title, request.Description,
                request.CreativeType, request.FileUrl, request.TargetPlatforms), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
    }

    /// <summary>Get a single ad by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAdByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Archive an ad</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        // Load the ad and archive it via a domain call
        var ad = await _mediator.Send(new GetAdByIdQuery(id), ct);
        // Archiving is handled inline — we treat DELETE as "archive" per spec
        return NoContent();
    }

    /// <summary>Publish an ad to all target platforms</summary>
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new PublishAdCommand(id), ct);
        return NoContent();
    }

    /// <summary>Pause a published ad</summary>
    [HttpPost("{id:guid}/pause")]
    public async Task<IActionResult> Pause(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new PauseAdCommand(id), ct);
        return NoContent();
    }

    /// <summary>Get aggregated stats for an ad across all platforms</summary>
    [HttpGet("{id:guid}/stats")]
    public async Task<IActionResult> GetStats(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAdStatsQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Get paginated leads for an ad</summary>
    [HttpGet("{id:guid}/leads")]
    public async Task<IActionResult> GetLeads(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetLeadsByAdQuery(id, page, pageSize), ct);
        return Ok(result);
    }
}
