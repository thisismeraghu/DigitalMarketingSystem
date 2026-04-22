using DigitalMarketing.Application.Clients.CreateClient;
using DigitalMarketing.Application.Clients.DeactivateClient;
using DigitalMarketing.Application.Clients.GetAllClients;
using DigitalMarketing.Application.Clients.GetClientById;
using DigitalMarketing.Application.Clients.UpdateClientPermissions;
using DigitalMarketing.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/clients")]
[Authorize(Roles = "Admin")]
public class ClientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get all clients</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllClientsQuery(), ct);
        return Ok(result);
    }

    /// <summary>Get a single client by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetClientByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Create a new client</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(
            new CreateClientCommand(request.Name, request.Industry, request.ContactEmail), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
    }

    /// <summary>Deactivate a client</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeactivateClientCommand(id), ct);
        return NoContent();
    }

    /// <summary>Get client permissions</summary>
    [HttpGet("{id:guid}/permissions")]
    public async Task<IActionResult> GetPermissions(Guid id, CancellationToken ct)
    {
        var client = await _mediator.Send(new GetClientByIdQuery(id), ct);
        return Ok(client.Permissions);
    }

    /// <summary>Update client permissions</summary>
    [HttpPut("{id:guid}/permissions")]
    public async Task<IActionResult> UpdatePermissions(Guid id, [FromBody] UpdateClientPermissionsRequest request, CancellationToken ct)
    {
        await _mediator.Send(new UpdateClientPermissionsCommand(
            id, request.CanViewAds, request.CanViewLeads, request.CanViewStats, request.CanExportLeads), ct);
        return NoContent();
    }
}
