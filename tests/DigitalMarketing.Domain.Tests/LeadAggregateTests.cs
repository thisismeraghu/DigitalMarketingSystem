using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;
using FluentAssertions;

namespace DigitalMarketing.Domain.Tests;

public class LeadAggregateTests
{
    [Fact]
    public void Capture_WithValidInputs_CreatesLeadWithCorrectProperties()
    {
        var adId = AdId.New();
        var lead = Lead.Capture(adId, PlatformType.LinkedIn, "+12345678901", "John Doe", "john@example.com", "{\"raw\":true}");

        lead.Should().NotBeNull();
        lead.AdId.Should().Be(adId);
        lead.Platform.Should().Be(PlatformType.LinkedIn);
        lead.PhoneNumber.Should().Be("+12345678901");
        lead.Name.Should().Be("John Doe");
        lead.Email.Should().Be("john@example.com");
        lead.CapturedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Capture_WithEmptyPhoneNumber_ThrowsGuardException()
    {
        var act = () => Lead.Capture(AdId.New(), PlatformType.LinkedIn, "", null, null, "{\"raw\":true}");
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Capture_WithEmptyRawPayload_ThrowsGuardException()
    {
        var act = () => Lead.Capture(AdId.New(), PlatformType.LinkedIn, "+12345678901", null, null, "");
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Capture_RaisesLeadCapturedEvent()
    {
        var lead = Lead.Capture(AdId.New(), PlatformType.WhatsApp, "+12345678901", null, null, "{}");

        lead.DomainEvents.Should().ContainSingle(e => e is LeadCapturedEvent);
        var evt = (LeadCapturedEvent)lead.DomainEvents[0];
        evt.Platform.Should().Be(PlatformType.WhatsApp);
    }
}
