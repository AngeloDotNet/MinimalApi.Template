using Microsoft.Extensions.Caching.Hybrid;

namespace MinimalApi.Template.Api.Endpoints;

public class CacheEndpoints : IEndpointRouteHandlerBuilder
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.NewVersionedApi("Cache")
            .MapGroup("api/v{version:apiVersion}/cache")
            .HasApiVersion(1.0)
            .WithTags("Cache Endpoints");

        // Data cache: in memory first, then Redis.
        group.MapGet("/data", async (HybridCache cache, TimeProvider timeProvider, CancellationToken cancellationToken) =>
            {
                var createdAt = await cache.GetOrCreateAsync("sample:created-at",
                    _ => ValueTask.FromResult(timeProvider.GetUtcNow()),
                    new HybridCacheEntryOptions { Expiration = TimeSpan.FromSeconds(30) },
                    cancellationToken: cancellationToken);

                return TypedResults.Ok(new CachedResponse(createdAt));
            })
            .WithName("GetCachedData");

        // Output cache: the whole response is stored in Redis.
        group.MapGet("/output", (TimeProvider timeProvider) => TypedResults.Ok(new CachedResponse(timeProvider.GetUtcNow())))
            .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)))
            .WithName("GetCachedOutput");
    }

    private sealed record CachedResponse(DateTimeOffset CreatedAt);
}
