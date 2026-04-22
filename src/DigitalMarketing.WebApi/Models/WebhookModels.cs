namespace DigitalMarketing.WebApi.Models;

public record LinkedInWebhookPayload(
    string AdExternalId,
    string PhoneNumber,
    string? Name,
    string? Email);

public record WhatsAppWebhookPayload(
    string AdExternalId,
    string PhoneNumber,
    string? Name,
    string? Email);

public record InstagramWebhookPayload(
    string AdExternalId,
    string PhoneNumber,
    string? Name,
    string? Email);
