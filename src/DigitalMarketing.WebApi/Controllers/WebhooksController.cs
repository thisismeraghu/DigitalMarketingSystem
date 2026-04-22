using System.Text.Json;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Application.Leads.CaptureLeadFromWebhook;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.WebApi.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/webhooks")]
[AllowAnonymous]
public class WebhooksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebhookSignatureValidator _signatureValidator;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(
        IMediator mediator,
        IWebhookSignatureValidator signatureValidator,
        ILogger<WebhooksController> logger)
    {
        _mediator = mediator;
        _signatureValidator = signatureValidator;
        _logger = logger;
    }

    /// <summary>LinkedIn webhook — receives lead gen form submissions</summary>
    [HttpPost("linkedin")]
    public async Task<IActionResult> LinkedIn(CancellationToken ct)
    {
        var (rawBody, payload) = await ReadBody<LinkedInWebhookPayload>();
        var signature = Request.Headers["X-LinkedIn-Signature"].FirstOrDefault() ?? "";

        if (!_signatureValidator.Validate(rawBody, signature, PlatformType.LinkedIn))
        {
            _logger.LogWarning("Invalid LinkedIn webhook signature");
            return Unauthorized();
        }

        await DispatchCaptureLead(payload.AdExternalId, "LinkedIn", payload.PhoneNumber, payload.Name, payload.Email, rawBody, ct);
        return Ok();
    }

    /// <summary>WhatsApp webhook — receives Meta lead ads</summary>
    [HttpPost("whatsapp")]
    public async Task<IActionResult> WhatsApp(CancellationToken ct)
    {
        var (rawBody, payload) = await ReadBody<WhatsAppWebhookPayload>();
        var signature = Request.Headers["X-Hub-Signature-256"].FirstOrDefault() ?? "";

        if (!_signatureValidator.Validate(rawBody, signature, PlatformType.WhatsApp))
        {
            _logger.LogWarning("Invalid WhatsApp webhook signature");
            return Unauthorized();
        }

        await DispatchCaptureLead(payload.AdExternalId, "WhatsApp", payload.PhoneNumber, payload.Name, payload.Email, rawBody, ct);
        return Ok();
    }

    /// <summary>Instagram webhook — receives Meta lead ads via Graph API</summary>
    [HttpPost("instagram")]
    public async Task<IActionResult> Instagram(CancellationToken ct)
    {
        var (rawBody, payload) = await ReadBody<InstagramWebhookPayload>();
        var signature = Request.Headers["X-Hub-Signature-256"].FirstOrDefault() ?? "";

        if (!_signatureValidator.Validate(rawBody, signature, PlatformType.Instagram))
        {
            _logger.LogWarning("Invalid Instagram webhook signature");
            return Unauthorized();
        }

        await DispatchCaptureLead(payload.AdExternalId, "Instagram", payload.PhoneNumber, payload.Name, payload.Email, rawBody, ct);
        return Ok();
    }

    private async Task<(string RawBody, T Payload)> ReadBody<T>()
    {
        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, leaveOpen: true);
        var rawBody = await reader.ReadToEndAsync();
        Request.Body.Position = 0;
        var payload = JsonSerializer.Deserialize<T>(rawBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Failed to deserialize webhook payload.");
        return (rawBody, payload);
    }

    private async Task DispatchCaptureLead(
        string adExternalId, string platform, string phoneNumber,
        string? name, string? email, string rawBody, CancellationToken ct)
    {
        try
        {
            var leadId = await _mediator.Send(
                new CaptureLeadFromWebhookCommand(adExternalId, platform, phoneNumber, name, email, rawBody), ct);
            _logger.LogInformation("Lead {LeadId} captured from {Platform} for ad {AdExternalId}", leadId, platform, adExternalId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to capture lead from {Platform}", platform);
        }
    }
}
