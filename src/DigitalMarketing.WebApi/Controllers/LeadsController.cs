using System.Text;
using DigitalMarketing.Application.Leads.DeleteLead;
using DigitalMarketing.Application.Leads.GetLeadsByAd;
using DigitalMarketing.Application.Leads.GetLeadsByClient;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/leads")]
[Authorize]
public class LeadsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeadsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get leads for a client with optional date range filter</summary>
    [HttpGet]
    public async Task<IActionResult> GetByClient(
        [FromQuery] Guid clientId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GetLeadsByClientQuery(clientId, from, to), ct);
        return Ok(result);
    }

    /// <summary>Get leads for a specific ad (paginated)</summary>
    [HttpGet("by-ad/{adId:guid}")]
    public async Task<IActionResult> GetByAd(Guid adId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetLeadsByAdQuery(adId, page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>Delete a lead (GDPR right to erasure)</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteLeadCommand(id), ct);
        return NoContent();
    }

    /// <summary>Export leads as CSV</summary>
    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] Guid clientId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var leads = await _mediator.Send(new GetLeadsByClientQuery(clientId, from, to), ct);

        var csv = new StringBuilder();
        csv.AppendLine("Id,AdId,Platform,PhoneNumber,Name,Email,CapturedAt");

        foreach (var lead in leads)
        {
            csv.AppendLine($"{lead.Id},{lead.AdId},{lead.Platform}," +
                           $"\"{lead.PhoneNumber}\",\"{lead.Name ?? ""}\",\"{lead.Email ?? ""}\"," +
                           $"{lead.CapturedAt:yyyy-MM-ddTHH:mm:ssZ}");
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", $"leads_{clientId}_{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
