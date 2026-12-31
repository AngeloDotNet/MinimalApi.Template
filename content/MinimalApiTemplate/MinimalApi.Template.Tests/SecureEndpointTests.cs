using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AppEngine.Tools.SimpleAuthentication.JwtBearer.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MinimalApi.Template.Tests;

public class SecureEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Anonymous_requests_are_rejected()
    {
        using var response = await client.GetAsync("/api/v1/secure/me", CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_valid_token_is_accepted()
    {
        using var scope = factory.Services.CreateScope();
        var token = await scope.ServiceProvider.GetRequiredService<IJwtBearerService>().CreateTokenAsync("tester");

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/secure/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.SendAsync(request, CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

        Assert.Equal("tester", body.GetProperty("userName").GetString());
    }
}
