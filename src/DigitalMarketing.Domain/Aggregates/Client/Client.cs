using Ardalis.GuardClauses;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;

namespace DigitalMarketing.Domain.Aggregates.Client;

public class Client : AggregateRoot
{
    public ClientId Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Industry { get; private set; } = null!;
    public string ContactEmail { get; private set; } = null!;
    public string? ContactPhone { get; private set; }
    public string? LogoUrl { get; private set; }
    public bool IsActive { get; private set; }
    public ClientPermission Permissions { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Client() { }

    public static Client Create(string name, string industry, string contactEmail)
    {
        Guard.Against.NullOrWhiteSpace(name, nameof(name));
        Guard.Against.NullOrWhiteSpace(industry, nameof(industry));
        Guard.Against.NullOrWhiteSpace(contactEmail, nameof(contactEmail));

        var client = new Client
        {
            Id = ClientId.New(),
            Name = name,
            Industry = industry,
            ContactEmail = contactEmail,
            IsActive = true,
            Permissions = ClientPermission.Default(),
            CreatedAt = DateTime.UtcNow
        };

        client.AddDomainEvent(new ClientCreatedEvent(client.Id));
        return client;
    }

    public void UpdatePermissions(bool canViewAds, bool canViewLeads, bool canViewStats, bool canExportLeads)
    {
        Permissions = new ClientPermission(canViewAds, canViewLeads, canViewStats, canExportLeads);
        AddDomainEvent(new PermissionsChangedEvent(Id));
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
