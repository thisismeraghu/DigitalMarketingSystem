using Ardalis.GuardClauses;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;

namespace DigitalMarketing.Domain.Aggregates.Lead;

public class Lead : AggregateRoot
{
    public LeadId Id { get; private set; }
    public AdId AdId { get; private set; }
    public PlatformType Platform { get; private set; }
    public string PhoneNumber { get; private set; } = null!;
    public string? Name { get; private set; }
    public string? Email { get; private set; }
    public string RawPayload { get; private set; } = null!;
    public DateTime CapturedAt { get; private set; }

    private Lead() { }

    public static Lead Capture(AdId adId, PlatformType platform, string phoneNumber, string? name, string? email, string rawPayload)
    {
        Guard.Against.NullOrWhiteSpace(phoneNumber, nameof(phoneNumber));
        Guard.Against.NullOrWhiteSpace(rawPayload, nameof(rawPayload));

        var lead = new Lead
        {
            Id = LeadId.New(),
            AdId = adId,
            Platform = platform,
            PhoneNumber = phoneNumber,
            Name = name,
            Email = email,
            RawPayload = rawPayload,
            CapturedAt = DateTime.UtcNow
        };

        lead.AddDomainEvent(new LeadCapturedEvent(lead.Id, adId, platform));
        return lead;
    }
}
