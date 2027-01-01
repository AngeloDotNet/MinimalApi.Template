using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace MinimalApi.Template.Tests;

public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Hello_returns_the_greeting()
    {
        var body = await client.GetFromJsonAsync<JsonElement>("/api/v1/test/hello", CancellationToken);

        Assert.Equal("Hello, world!", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task DateTime_without_header_is_utc()
    {
        var body = await client.GetFromJsonAsync<JsonElement>("/api/v1/test/datetime", CancellationToken);

        Assert.Equal(TimeSpan.Zero, body.GetProperty("dateTime").GetDateTimeOffset().Offset);
    }

    [Fact]
    public async Task DateTime_uses_the_time_zone_of_the_header()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/test/datetime");
        request.Headers.Add("x-time-zone", "Asia/Tokyo");

        using var response = await client.SendAsync(request, CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

        Assert.Equal(TimeSpan.FromHours(9), body.GetProperty("dateTime").GetDateTimeOffset().Offset);
    }

    [Fact]
    public async Task DateTime_with_unknown_time_zone_is_a_bad_request()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/test/datetime");
        request.Headers.Add("x-time-zone", "Nope/Zone");

        using var response = await client.SendAsync(request, CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);
        Assert.Equal("Unable to find the time zone", problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Liveness_does_not_depend_on_the_database()
    {
        using var response = await client.GetAsync("/health/live", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(ApiFactory.AllowedOrigin, true)]
    [InlineData("https://other.example", false)]
    public async Task Cors_accepts_only_the_configured_origins(string origin, bool allowed)
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/test/hello");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");

        using var response = await client.SendAsync(request, CancellationToken);

        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task OpenApi_document_is_available_when_documentation_is_enabled()
    {
        using var response = await client.GetAsync("/openapi/v1.json", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OpenApi_document_is_hidden_when_documentation_is_disabled()
    {
        await using var disabled = factory.WithWebHostBuilder(builder => builder.UseSetting("ApiDocumentation:Enabled", "false"));
        using var disabledClient = disabled.CreateClient();

        using var response = await disabledClient.GetAsync("/openapi/v1.json", CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
