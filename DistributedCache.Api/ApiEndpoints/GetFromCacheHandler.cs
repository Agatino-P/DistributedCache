using ZiggyCreatures.Caching.Fusion;

namespace DistributedCache.Api.ApiEndpoints;

public static class GetFromCacheHandler
{
    public static void MapGetFromCacheHandler(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/cache/{key}", GetOrSet())
            .WithName("GetFromCache")
            .WithOpenApi();

        Func<string, IFusionCache, CancellationToken, Task<string>> GetOrSet()
        {
            return async (string key, IFusionCache cache, CancellationToken ct) =>
                await cache.GetOrSetAsync<string>(key, _ => 
                        Task.FromResult($"{Environment.MachineName}-{key}"),
                    token: ct
                );
        }
    }
}