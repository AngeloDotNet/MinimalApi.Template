using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
#if (UseSample)
using System.Security.Claims;
using AppEngine.Auth.Interfaces;
using Microsoft.Extensions.DependencyInjection;
#endif

namespace MinimalApi.Template.Tests;

public class IdempotencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
#if (UseSample)
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    // Invalid bodies are rejected by validation, so no database is needed.
#if (UseRedis)
    [Fact]
    public async Task Without_redis_a_request_with_a_key_is_not_executed()
    {
        using var client = await CreateAuthenticatedClientAsync();

        using var response = await PostAsync(client, -1);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
#else
    [Fact]
    public async Task A_key_reused_with_another_body_is_rejected()
    {
        using var client = await CreateAuthenticatedClientAsync();

        using var first = await PostAsync(client, -1);
        using var second = await PostAsync(client, -2);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Contains("IDEMPOTENCY", await second.Content.ReadAsStringAsync(CancellationToken));
    }
#endif

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var token = await scope.ServiceProvider.GetRequiredService<IJwtBearerService>().CreateTokenAsync("tester", [new Claim(ClaimTypes.NameIdentifier, "1")]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, int price)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/products")
        {
            Content = JsonContent.Create(new { name = "", price })
        };
        request.Headers.Add("Idempotency-Key", "test-key");

        return await client.SendAsync(request, CancellationToken);
    }
#else
    [Fact]
    public async Task The_application_starts_with_idempotency()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/live", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
#endif
}
