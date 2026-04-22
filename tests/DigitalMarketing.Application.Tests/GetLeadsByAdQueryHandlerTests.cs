using AutoMapper;
using DigitalMarketing.Application.Common.Mappings;
using DigitalMarketing.Application.Leads.GetLeadsByAd;
using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Common.Enums;
using DigitalMarketing.Domain.Common.Ids;
using DigitalMarketing.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace DigitalMarketing.Application.Tests;

public class GetLeadsByAdQueryHandlerTests
{
    private readonly Mock<ILeadRepository> _leadRepo = new();
    private readonly IMapper _mapper;

    public GetLeadsByAdQueryHandlerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    private GetLeadsByAdQueryHandler CreateHandler() =>
        new(_leadRepo.Object, _mapper);

    [Fact]
    public async Task Handle_ValidAdId_ReturnsPaginatedLeads()
    {
        var adId = AdId.New();
        var leads = new List<Lead>
        {
            Lead.Capture(adId, PlatformType.LinkedIn, "+12345678901", "Alice", "alice@example.com", "{}"),
            Lead.Capture(adId, PlatformType.Instagram, "+19876543210", "Bob",   "bob@example.com",   "{}")
        };

        _leadRepo.Setup(r => r.GetByAdIdAsync(adId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Lead>)leads, 2));

        var handler = CreateHandler();
        var result = await handler.Handle(new GetLeadsByAdQuery(adId, 1, 50), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(50);
    }

    [Fact]
    public async Task Handle_NoLeads_ReturnsEmptyPagedResult()
    {
        var adId = AdId.New();
        _leadRepo.Setup(r => r.GetByAdIdAsync(adId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Lead>)new List<Lead>(), 0));

        var handler = CreateHandler();
        var result = await handler.Handle(new GetLeadsByAdQuery(adId, 1, 50), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.Total.Should().Be(0);
    }
}
