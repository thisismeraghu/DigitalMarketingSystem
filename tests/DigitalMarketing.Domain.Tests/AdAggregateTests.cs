using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.DomainEvents;
using FluentAssertions;

namespace DigitalMarketing.Domain.Tests;

public class AdAggregateTests
{
    private static Ad CreateValidAd() => Ad.Create(
        ClientId.New(),
        "Test Campaign",
        "A great campaign description",
        CreativeType.Photo,
        "https://cdn.example.com/ad.jpg",
        new List<PlatformType> { PlatformType.LinkedIn });

    [Fact]
    public void Create_WithValidInputs_ReturnsAdInDraftStatus()
    {
        var ad = CreateValidAd();

        ad.Should().NotBeNull();
        ad.Status.Should().Be(AdStatus.Draft);
        ad.Title.Should().Be("Test Campaign");
        ad.PublishedAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsGuardException()
    {
        var act = () => Ad.Create(
            ClientId.New(), "", "desc", CreativeType.Photo,
            "https://cdn.example.com/ad.jpg",
            new List<PlatformType> { PlatformType.LinkedIn });

        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Create_WithEmptyPlatforms_ThrowsGuardException()
    {
        var act = () => Ad.Create(
            ClientId.New(), "Title", "desc", CreativeType.Photo,
            "https://cdn.example.com/ad.jpg",
            new List<PlatformType>());

        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Publish_FromDraft_SetsStatusPublishedAndSetsPublishedAt()
    {
        var ad = CreateValidAd();

        ad.Publish();

        ad.Status.Should().Be(AdStatus.Published);
        ad.PublishedAt.Should().NotBeNull();
        ad.PublishedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Publish_WhenAlreadyPublished_ThrowsDomainException()
    {
        var ad = CreateValidAd();
        ad.Publish();

        var act = () => ad.Publish();

        act.Should().Throw<DomainException>().WithMessage("*Cannot publish*");
    }

    [Fact]
    public void Publish_RaisesAdPublishedEvent()
    {
        var ad = CreateValidAd();

        ad.Publish();

        ad.DomainEvents.Should().ContainSingle(e => e is AdPublishedEvent);
    }

    [Fact]
    public void Pause_FromPublished_SetsStatusPaused()
    {
        var ad = CreateValidAd();
        ad.Publish();

        ad.Pause();

        ad.Status.Should().Be(AdStatus.Paused);
    }

    [Fact]
    public void Pause_FromDraft_ThrowsDomainException()
    {
        var ad = CreateValidAd();

        var act = () => ad.Pause();

        act.Should().Throw<DomainException>().WithMessage("*Cannot pause*");
    }

    [Fact]
    public void Archive_SetsStatusArchived()
    {
        var ad = CreateValidAd();

        ad.Archive();

        ad.Status.Should().Be(AdStatus.Archived);
    }

    [Fact]
    public void Create_RaisesAdCreatedEvent()
    {
        var ad = CreateValidAd();

        ad.DomainEvents.Should().ContainSingle(e => e is AdCreatedEvent);
    }

    [Fact]
    public void SetExternalId_AndGetExternalId_WorkCorrectly()
    {
        var ad = CreateValidAd();
        ad.SetExternalId(PlatformType.LinkedIn, "li_abc123");

        ad.GetExternalId(PlatformType.LinkedIn).Should().Be("li_abc123");
        ad.GetExternalId(PlatformType.Instagram).Should().BeNull();
    }
}
