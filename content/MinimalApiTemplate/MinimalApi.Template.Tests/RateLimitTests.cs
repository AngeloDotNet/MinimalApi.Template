using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace MinimalApi.Template.Tests;

public class RateLimitTests
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Requests_over_the_limit_are_rejected_but_health_checks_are_not()
    {
        await using var factory = new ApiFactory().WithWebHostBuilder(builder => builder.UseSetting("RateLimiting:AnonymousPermitLimit", "1"));
        using var client = factory.CreateClient();

        using var first = await client.GetAsync("/api/v1/test/hello", CancellationToken);
        using var second = await client.GetAsync("/api/v1/test/hello", CancellationToken);
        using var health = await client.GetAsync("/health/live", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }
}
