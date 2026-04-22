using DigitalMarketing.Application.Leads.CaptureLeadFromWebhook;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace DigitalMarketing.Application.Tests;

public class CaptureLeadFromWebhookHandlerTests
{
    private readonly Mock<IAdRepository> _adRepo = new();
    private readonly Mock<ILeadRepository> _leadRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private CaptureLeadFromWebhookCommandHandler CreateHandler() =>
        new(_adRepo.Object, _leadRepo.Object, _uow.Object);

    private static Ad BuildPublishedAd()
    {
        var ad = Ad.Create(
            ClientId.New(), "Test Ad", "Desc", CreativeType.Photo,
            "https://cdn.example.com/ad.jpg",
            new List<PlatformType> { PlatformType.LinkedIn });
        ad.SetExternalId(PlatformType.LinkedIn, "li_ext123");
        ad.Publish();
        return ad;
    }

    [Fact]
    public async Task Handle_ValidPayload_CreatesLeadLinkedToAd()
    {
        var ad = BuildPublishedAd();
        _adRepo.Setup(r => r.GetByExternalIdAsync("li_ext123", PlatformType.LinkedIn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ad);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CaptureLeadFromWebhookCommand("li_ext123", "LinkedIn", "+12345678901", "Jane", "jane@example.com", "{}");

        var handler = CreateHandler();
        var leadId = await handler.Handle(command, CancellationToken.None);

        leadId.Should().NotBeEmpty();
        _leadRepo.Verify(r => r.Add(It.IsAny<Lead>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AdNotFound_ThrowsNotFoundException()
    {
        _adRepo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<PlatformType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ad?)null);

        var command = new CaptureLeadFromWebhookCommand("nonexistent", "LinkedIn", "+12345678901", null, null, "{}");
        var handler = CreateHandler();

        var act = () => handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
