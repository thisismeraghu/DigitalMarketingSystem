using Ardalis.GuardClauses;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;

namespace DigitalMarketing.Domain.Aggregates.Platform;

public class Platform : AggregateRoot
{
    public PlatformId Id { get; private set; }
    public PlatformType Type { get; private set; }
    public string OAuthToken { get; private set; } = null!;
    public string WebhookSecret { get; private set; } = null!;
    public DateTime? LastSyncAt { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Platform() { }

    public static Platform Connect(PlatformType type, string oAuthToken, string webhookSecret)
    {
        Guard.Against.NullOrWhiteSpace(oAuthToken, nameof(oAuthToken));
        Guard.Against.NullOrWhiteSpace(webhookSecret, nameof(webhookSecret));

        var platform = new Platform
        {
            Id = PlatformId.New(),
            Type = type,
            OAuthToken = oAuthToken,
            WebhookSecret = webhookSecret,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        platform.AddDomainEvent(new PlatformConnectedEvent(platform.Id, type));
        return platform;
    }

    public void UpdateToken(string newToken)
    {
        Guard.Against.NullOrWhiteSpace(newToken, nameof(newToken));
        OAuthToken = newToken;
    }

    public void RecordSync()
    {
        LastSyncAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
