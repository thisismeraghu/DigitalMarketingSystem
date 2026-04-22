using DigitalMarketing.Application.Ads.CreateAd;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Common;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace DigitalMarketing.Application.Tests;

public class CreateAdCommandHandlerTests
{
    private readonly Mock<IAdRepository> _adRepo = new();
    private readonly Mock<IClientRepository> _clientRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private CreateAdCommandHandler CreateHandler() =>
        new(_adRepo.Object, _clientRepo.Object, _uow.Object);

    [Fact]
    public async Task Handle_ValidCommand_CreatesAdAndReturnsId()
    {
        var clientId = ClientId.New();
        var client = Client.Create("Acme", "Healthcare", "contact@acme.com");

        _clientRepo.Setup(r => r.GetByIdAsync(It.IsAny<ClientId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CreateAdCommand(
            clientId, "Campaign", "Description", "Photo",
            "https://cdn.example.com/ad.jpg",
            new List<string> { "LinkedIn" });

        var handler = CreateHandler();
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _adRepo.Verify(r => r.Add(It.IsAny<Ad>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidClientId_ThrowsNotFoundException()
    {
        _clientRepo.Setup(r => r.GetByIdAsync(It.IsAny<ClientId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var command = new CreateAdCommand(
            Guid.NewGuid(), "Campaign", "Description", "Photo",
            "https://cdn.example.com/ad.jpg",
            new List<string> { "LinkedIn" });

        var handler = CreateHandler();
        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
