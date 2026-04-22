using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace DigitalMarketing.WebApi.Tests;

public class AdsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public AdsControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GET_api_ads_WithoutAuth_Returns401()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("/api/ads?clientId=" + Guid.NewGuid());
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_api_ads_Returns200WithAdsList()
    {
        var token = await AuthHelper.GetAdminTokenAsync(_client);
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/ads?clientId=" + Guid.NewGuid());
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task POST_api_ads_WithValidRequest_Returns201Created()
    {
        var token = await AuthHelper.GetAdminTokenAsync(_client);
        _client.SetBearerToken(token);

        var clientResp = await _client.PostAsJsonAsync("/api/clients", new
        {
            Name = "Ad Test Client 2",
            Industry = "Music",
            ContactEmail = "music2@client.com"
        });
        clientResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var clientBody = await clientResp.Content.ReadFromJsonAsync<IdResponse>(JsonOpts);

        var adResp = await _client.PostAsJsonAsync("/api/ads", new
        {
            ClientId = clientBody!.Id,
            Title = "Summer Campaign",
            Description = "A great summer ad",
            CreativeType = "Photo",
            FileUrl = "https://cdn.example.com/summer.jpg",
            TargetPlatforms = new[] { "LinkedIn", "Instagram" }
        });

        adResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task POST_api_ads_id_publish_Returns204()
    {
        var token = await AuthHelper.GetAdminTokenAsync(_client);
        _client.SetBearerToken(token);

        var clientResp = await _client.PostAsJsonAsync("/api/clients", new
        {
            Name = "Publish Test Client 2",
            Industry = "Retail",
            ContactEmail = "retail2@client.com"
        });
        clientResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var clientBody = await clientResp.Content.ReadFromJsonAsync<IdResponse>(JsonOpts);
        clientBody!.Id.Should().NotBeEmpty("Client creation must succeed before ad creation");

        var adResp = await _client.PostAsJsonAsync("/api/ads", new
        {
            ClientId = clientBody.Id,
            Title = "Publish Me",
            Description = "Description",
            CreativeType = "Video",
            FileUrl = "https://cdn.example.com/video.mp4",
            TargetPlatforms = new[] { "WhatsApp" }
        });
        adResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var adBody = await adResp.Content.ReadFromJsonAsync<IdResponse>(JsonOpts);
        adBody!.Id.Should().NotBeEmpty("Ad creation must succeed before publish");

        var publishResp = await _client.PostAsync($"/api/ads/{adBody.Id}/publish", null);
        publishResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private record IdResponse(Guid Id);
}
