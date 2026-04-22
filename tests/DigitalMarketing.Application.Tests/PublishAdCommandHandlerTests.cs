using DigitalMarketing.Application.Ads.PublishAd;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace DigitalMarketing.Application.Tests;

public class PublishAdCommandHandlerTests
{
    private readonly Mock<IAdRepository> _adRepo = new();
    private readonly Mock<IPlatformApiClientFactory> _factory = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private PublishAdCommandHandler CreateHandler() =>
        new(_adRepo.Object, _factory.Object, _uow.Object);

    [Fact]
    public async Task Handle_DraftAd_PublishesToAllTargetPlatforms()
    {
        var ad = Ad.Create(
            ClientId.New(), "Test", "Desc", CreativeType.Photo,
            "https://cdn.example.com/ad.jpg",
            new List<PlatformType> { PlatformType.LinkedIn, PlatformType.Instagram });

        _adRepo.Setup(r => r.GetByIdAsync(It.IsAny<AdId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ad);

        var mockClient = new Mock<IPlatformApiClient>();
        mockClient.Setup(c => c.PublishAdAsync(It.IsAny<Ad>(), It.IsAny<PlatformType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("ext_id_123");
        _factory.Setup(f => f.Create(It.IsAny<PlatformType>())).Returns(mockClient.Object);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = CreateHandler();
        await handler.Handle(new PublishAdCommand(ad.Id), CancellationToken.None);

        ad.Status.Should().Be(AdStatus.Published);
        mockClient.Verify(c => c.PublishAdAsync(ad, It.IsAny<PlatformType>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_AlreadyPublishedAd_ThrowsDomainException()
    {
        var ad = Ad.Create(
            ClientId.New(), "Test", "Desc", CreativeType.Photo,
            "https://cdn.example.com/ad.jpg",
            new List<PlatformType> { PlatformType.LinkedIn });
        ad.SetExternalId(PlatformType.LinkedIn, "li_123");
        ad.Publish();

        _adRepo.Setup(r => r.GetByIdAsync(It.IsAny<AdId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ad);

        var mockClient = new Mock<IPlatformApiClient>();
        mockClient.Setup(c => c.PublishAdAsync(It.IsAny<Ad>(), It.IsAny<PlatformType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("ext_id_456");
        _factory.Setup(f => f.Create(It.IsAny<PlatformType>())).Returns(mockClient.Object);

        var handler = CreateHandler();
        var act = () => handler.Handle(new PublishAdCommand(ad.Id), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*Cannot publish*");
    }

    [Fact]
    public async Task Handle_AdNotFound_ThrowsNotFoundException()
    {
        _adRepo.Setup(r => r.GetByIdAsync(It.IsAny<AdId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ad?)null);

        var handler = CreateHandler();
        var act = () => handler.Handle(new PublishAdCommand(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
