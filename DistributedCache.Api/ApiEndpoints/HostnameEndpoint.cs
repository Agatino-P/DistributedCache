namespace DistributedCache.Api.ApiEndpoints;

public static class HostnameEndpoint
{
    public static void MapHostnameEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/hostname", () => 
                new { 
                    Message = "PoC Distributed Cache API", 
                    Container = Environment.MachineName,
                    Timestamp = DateTime.UtcNow
                })
            .WithName("GetContainerInfo")
            .WithOpenApi();
    }
}