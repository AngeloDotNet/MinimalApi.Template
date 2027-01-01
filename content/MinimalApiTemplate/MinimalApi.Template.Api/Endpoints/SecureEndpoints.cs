using System.Security.Claims;

namespace MinimalApi.Template.Api.Endpoints;

public class SecureEndpoints : IEndpointRouteHandlerBuilder
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.NewVersionedApi("Secure")
            .MapGroup("api/v{version:apiVersion}/secure")
            .HasApiVersion(1.0)
            .WithTags("Secure Endpoints")
            .RequireAuthorization();

        group.MapGet("/me", (ClaimsPrincipal user) => TypedResults.Ok(new UserResponse(user.Identity?.Name)))
            .WithName("GetCurrentUser")
            .WithSummary("Returns the name of the authenticated user.");
    }

    private sealed record UserResponse(string? UserName);
}
