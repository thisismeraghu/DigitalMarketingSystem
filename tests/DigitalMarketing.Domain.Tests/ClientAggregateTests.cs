using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.DomainEvents;
using FluentAssertions;

namespace DigitalMarketing.Domain.Tests;

public class ClientAggregateTests
{
    [Fact]
    public void Create_WithValidInputs_ReturnsActiveClient()
    {
        var client = Client.Create("Acme Hospital", "Healthcare", "contact@acme.com");

        client.Should().NotBeNull();
        client.IsActive.Should().BeTrue();
        client.Name.Should().Be("Acme Hospital");
        client.Industry.Should().Be("Healthcare");
        client.ContactEmail.Should().Be("contact@acme.com");
    }

    [Fact]
    public void Create_WithEmptyEmail_ThrowsGuardException()
    {
        var act = () => Client.Create("Acme", "Healthcare", "");
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsGuardException()
    {
        var act = () => Client.Create("", "Healthcare", "contact@acme.com");
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Create_RaisesClientCreatedEvent()
    {
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");

        client.DomainEvents.Should().ContainSingle(e => e is ClientCreatedEvent);
    }

    [Fact]
    public void UpdatePermissions_UpdatesPermissionsValueObject()
    {
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");

        client.UpdatePermissions(true, true, false, true);

        client.Permissions.CanViewAds.Should().BeTrue();
        client.Permissions.CanViewLeads.Should().BeTrue();
        client.Permissions.CanViewStats.Should().BeFalse();
        client.Permissions.CanExportLeads.Should().BeTrue();
    }

    [Fact]
    public void UpdatePermissions_RaisesPermissionsChangedEvent()
    {
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");
        client.ClearDomainEvents();

        client.UpdatePermissions(true, false, false, false);

        client.DomainEvents.Should().ContainSingle(e => e is PermissionsChangedEvent);
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");

        client.Deactivate();

        client.IsActive.Should().BeFalse();
    }

    [Fact]
    public void DefaultPermissions_AreAllFalse()
    {
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");

        client.Permissions.CanViewAds.Should().BeFalse();
        client.Permissions.CanViewLeads.Should().BeFalse();
        client.Permissions.CanViewStats.Should().BeFalse();
        client.Permissions.CanExportLeads.Should().BeFalse();
    }
}
