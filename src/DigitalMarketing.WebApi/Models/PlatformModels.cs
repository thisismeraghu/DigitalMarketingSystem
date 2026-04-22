namespace DigitalMarketing.WebApi.Models;

public record ConnectPlatformRequest(string Type, string OAuthToken, string WebhookSecret);
