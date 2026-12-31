using MinimalApi.Template.Api.Context;
using MinimalApi.Template.BusinessLayer;

namespace MinimalApi.Template.Api.Endpoints;

public class TestEndpoints : IEndpointRouteHandlerBuilder
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.NewVersionedApi("Test")
            .MapGroup("api/v{version:apiVersion}/test")
            .HasApiVersion(1.0)
            .WithTags("Test Endpoints");

        group.MapGet("/hello", () => TypedResults.Ok(new HelloResponse("Hello, world!")))
            .WithName("GetHello")
            .WithSummary("Provides a simple greeting message.")
            .WithDescription("Returns a greeting message.");

        group.MapGet("/datetime", GetDateTime)
            .Produces<CurrentTime>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithName("GetDateTime")
            .WithSummary("Retrieves the current date and time.")
            .WithDescription("Gets the current date and time, in the time zone of the x-time-zone header when present.");
    }

    private static IResult GetDateTime(EndpointContext<TestEndpoints> context, ClockService clock)
    {
        var timeZoneId = context.TimeZoneService.GetTimeZoneHeaderValue();
        var result = clock.GetCurrentTime(timeZoneId);

        if (!result.Success)
        {
            // CreateResponse turns a failed Result into a problem details response with the matching status code.
            return context.HttpContext.CreateResponse(result);
        }

        return TypedResults.Ok(result.Content);
    }

    private sealed record HelloResponse(string Message);
}
