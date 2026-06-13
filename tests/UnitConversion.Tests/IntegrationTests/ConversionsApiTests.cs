using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversion.Application.DTOs;

namespace UnitConversion.Tests.IntegrationTests;

public sealed class ConversionsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostApiConversions_ReturnsOk()
    {
        var response = await _client.PostAsJsonAsync("/api/conversions", new ConversionRequestDto
        {
            Value = 100,
            FromUnit = "meter",
            ToUnit = "foot"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<ConversionResponseDto>();
        Assert.NotNull(payload);
        Assert.Equal("Length", payload!.Category);
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
