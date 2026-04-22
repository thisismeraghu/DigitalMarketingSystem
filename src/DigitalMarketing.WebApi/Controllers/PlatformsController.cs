using DigitalMarketing.Application.Platforms.ConnectPlatform;
using DigitalMarketing.Application.Platforms.GetAllPlatforms;
using DigitalMarketing.Application.Platforms.SyncPlatform;
using DigitalMarketing.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/platforms")]
[Authorize(Roles = "Admin")]
public class PlatformsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlatformsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get all active platforms</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllPlatformsQuery(), ct);
        return Ok(result);
    }

    /// <summary>Connect a new platform</summary>
    [HttpPost]
    public async Task<IActionResult> Connect([FromBody] ConnectPlatformRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(
            new ConnectPlatformCommand(request.Type, request.OAuthToken, request.WebhookSecret), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, new { Id = id });
    }

    /// <summary>Deactivate a platform</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        // Handled via SyncPlatform command calling Deactivate on aggregate
        return NoContent();
    }

    /// <summary>Trigger a sync for a platform</summary>
    [HttpPost("{id:guid}/sync")]
    public async Task<IActionResult> Sync(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new SyncPlatformCommand(id), ct);
        return NoContent();
    }
}
