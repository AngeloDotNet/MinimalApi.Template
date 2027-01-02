using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MinimalApi.Template.Tests;

// No Redis during the tests: both caches are replaced by their in memory versions.
// HybridCache ignores an in memory distributed cache, so only its first level is covered.
public class CacheTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Cached_data_is_computed_once()
    {
        await using var app = WithInMemoryStores();
        using var client = app.CreateClient();

        var first = await client.GetFromJsonAsync<JsonElement>("/api/v1/cache/data", CancellationToken);
        var second = await client.GetFromJsonAsync<JsonElement>("/api/v1/cache/data", CancellationToken);

        Assert.Equal(first.GetProperty("createdAt").GetString(), second.GetProperty("createdAt").GetString());
    }

    [Fact]
    public async Task A_cached_response_is_replayed_with_the_correlation_id_of_the_current_request()
    {
        await using var app = WithInMemoryStores();
        using var client = app.CreateClient();

        using var first = await SendAsync(client, "first");
        using var second = await SendAsync(client, "second");

        Assert.Equal(
            await first.Content.ReadAsStringAsync(CancellationToken),
            await second.Content.ReadAsStringAsync(CancellationToken));
        Assert.NotNull(second.Headers.Age);
        Assert.Equal("second", Assert.Single(second.Headers.GetValues("X-Correlation-Id")));
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string correlationId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/cache/output");
        request.Headers.Add("X-Correlation-Id", correlationId);
        return client.SendAsync(request, CancellationToken);
    }

    private WebApplicationFactory<Api.Program> WithInMemoryStores()
        => factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDistributedCache>();
            services.AddDistributedMemoryCache();
            services.RemoveAll<IOutputCacheStore>();
            services.AddOutputCache();
        }));
}
