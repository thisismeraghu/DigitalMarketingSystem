using Ardalis.GuardClauses;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;

namespace DigitalMarketing.Domain.Aggregates.Ad;

public class Ad : AggregateRoot
{
    public AdId Id { get; private set; }
    public ClientId ClientId { get; private set; }
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public CreativeType CreativeType { get; private set; }
    public string FileUrl { get; private set; } = null!;
    public IReadOnlyList<PlatformType> TargetPlatforms => _platforms.AsReadOnly();
    public AdStatus Status { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public DateTime? ScheduledAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private List<PlatformType> _platforms = new();
    private Dictionary<PlatformType, string> _externalIds = new();

    // EF Core needs access to these for JSON column mapping
    internal List<PlatformType> Platforms { get => _platforms; set => _platforms = value; }
    internal Dictionary<PlatformType, string> ExternalIds { get => _externalIds; set => _externalIds = value; }

    private Ad() { }

    public static Ad Create(ClientId clientId, string title, string description, CreativeType creativeType, string fileUrl, List<PlatformType> platforms)
    {
        Guard.Against.NullOrWhiteSpace(title, nameof(title));
        Guard.Against.NullOrWhiteSpace(description, nameof(description));
        Guard.Against.NullOrWhiteSpace(fileUrl, nameof(fileUrl));
        Guard.Against.NullOrEmpty(platforms, nameof(platforms));

        var ad = new Ad
        {
            Id = AdId.New(),
            ClientId = clientId,
            Title = title,
            Description = description,
            CreativeType = creativeType,
            FileUrl = fileUrl,
            _platforms = new List<PlatformType>(platforms),
            Status = AdStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        ad.AddDomainEvent(new AdCreatedEvent(ad.Id, clientId));
        return ad;
    }

    public void Publish()
    {
        if (Status != AdStatus.Draft && Status != AdStatus.Paused)
            throw new DomainException($"Cannot publish ad in status {Status}. Must be Draft or Paused.");

        Status = AdStatus.Published;
        PublishedAt = DateTime.UtcNow;
        AddDomainEvent(new AdPublishedEvent(Id, ClientId, TargetPlatforms));
    }

    public void Pause()
    {
        if (Status != AdStatus.Published)
            throw new DomainException($"Cannot pause ad in status {Status}. Must be Published.");

        Status = AdStatus.Paused;
        AddDomainEvent(new AdPausedEvent(Id));
    }

    public void Archive()
    {
        Status = AdStatus.Archived;
    }

    public void SetExternalId(PlatformType platform, string externalId)
    {
        _externalIds[platform] = externalId;
    }

    public string? GetExternalId(PlatformType platform)
    {
        return _externalIds.TryGetValue(platform, out var id) ? id : null;
    }
}
