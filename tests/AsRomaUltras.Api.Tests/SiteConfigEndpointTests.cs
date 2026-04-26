using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AsRomaUltras.Api.Tests;

public sealed class SiteConfigEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SiteConfigEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetSiteConfig_ReturnsSuccess()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync("/api/site-config");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetGroupDetailPage_ReturnsSeededChildPage()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync("/api/pages/cucs");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"slug\":\"cucs\"", content);
    }
}
