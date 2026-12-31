using AppEngine.Tools.TimeZoneService.Interfaces;

namespace MinimalApi.Template.Api.Context;

/// <summary>
/// Groups the services commonly needed by the endpoints of <typeparamref name="TEndpoints"/>.
/// </summary>
public class EndpointContext<TEndpoints>(ILogger<TEndpoints> logger, ITimeZoneService timeZoneService, IHttpContextAccessor accessor)
    where TEndpoints : IEndpointRouteHandlerBuilder
{
    public ILogger<TEndpoints> Logger { get; } = logger;
    public ITimeZoneService TimeZoneService { get; } = timeZoneService;
    public HttpContext HttpContext { get; } = accessor.HttpContext!;
}
