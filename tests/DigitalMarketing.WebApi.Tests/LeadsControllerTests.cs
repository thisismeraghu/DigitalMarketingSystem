using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace DigitalMarketing.WebApi.Tests;

public class LeadsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LeadsControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GET_api_leads_WithValidAuth_ReturnsLeadsList()
    {
        var token = await AuthHelper.GetAdminTokenAsync(_client);
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/leads?clientId=" + Guid.NewGuid());
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_api_leads_WithoutAuth_Returns401()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("/api/leads?clientId=" + Guid.NewGuid());
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DELETE_api_leads_id_Returns404_WhenNotFound()
    {
        var token = await AuthHelper.GetAdminTokenAsync(_client);
        _client.SetBearerToken(token);

        var response = await _client.DeleteAsync("/api/leads/" + Guid.NewGuid());
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private record IdResponse(Guid Id);
}
