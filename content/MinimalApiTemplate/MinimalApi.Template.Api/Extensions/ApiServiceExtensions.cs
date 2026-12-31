#if (UseRateLimit)
using System.Threading.RateLimiting;
#endif
#if (UseJwt)
using AppEngine.Auth;
#endif
using AppEngine.Errors;
using AppEngine.Localization;
using AppEngine.OpenApi.Extensions;
using AppEngine.OpenApi.Options;
using AppEngine.Serialization;
using AppEngine.Tools.DependencyInjection;
#if (UseJwt)
using AppEngine.Tools.Options;
#endif
using AppEngine.Validations.Validation;
using FluentValidation;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi;
using MinimalApi.Template.Api.Context;
using MinimalApi.Template.BusinessLayer;
using ResultErrorFormat = AppEngine.Results.ErrorResponseFormat;
using ValidationErrorFormat = AppEngine.Validations.Validation.ErrorResponseFormat;

namespace MinimalApi.Template.Api.Extensions;

internal static class ApiServiceExtensions
{
    public static AppSettings AddApiServices(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var appSettings = services.ConfigureAndGet<AppSettings>(builder.Configuration, nameof(AppSettings)) ?? new();
        services.ConfigureAndGet<SwaggerSettings>(builder.Configuration, nameof(SwaggerSettings));

        services.AddSingleton(TimeProvider.System);
        services.AddClientTimeZone();
        services.AddSingleton<ClockService>();
        services.AddScoped(typeof(EndpointContext<>));

        services.AddApiResults(options => options.ErrorResponseFormat = ResultErrorFormat.List);

        services.AddHttpJsonOptions();
        services.AddRequestLocalization(appSettings.SupportedCultures.Distinct().ToArray());
        services.AddResponseCompression();

        // Disable FluentValidation's built-in localization to use custom error messages.
        ValidatorOptions.Global.LanguageManager.Enabled = false;
        services.AddValidatorsFromAssemblyContaining<Program>();
        services.AddValidatorsFromAssemblyContaining<ClockService>();
        services.ConfigureValidation(options => options.ErrorResponseFormat = ValidationErrorFormat.List);

        // Headers shared by all the endpoints in the OpenAPI document. Add here the others, for example "x-tenant".
        services.AddOpenApiOperationParameters(options => options.Parameters.Add(new()
        {
            Name = TimeZoneService.HeaderKey,
            In = ParameterLocation.Header,
            Required = false,
            Schema = OpenApiSchemaHelper.CreateStringSchema()
        }));

        var openApiSettings = new OpenApiOptionSettings
        {
            AddAcceptLanguageHeader = true,
            AddOperationParameters = true
        };
#if (UseJwt)
        openApiSettings.AddSimpleAuthentication = true;
#endif

#if (UseJwt)
        services.AddVersioningApi(appSettings.ApiVersions, builder.Configuration, openApiSettings, [], new KeyCloakSettings());
#else
        AppEngine.OpenApi.DependencyInjection.ServiceCollectionExtensions.AddVersioningApi(services, appSettings.ApiVersions, builder.Configuration, openApiSettings, []);
#endif
        services.AddDefaultProblemDetails();
        services.AddDefaultExceptionHandler();

        AddCorsFromConfiguration(builder);
        AddForwardedHeadersFromConfiguration(builder);
#if (UseJwt)

        services.AddSimpleAuthentication(builder.Configuration, "JwtSettings");
#endif
#if (UseRateLimit)

        AddRateLimiting(builder);
#endif
#if (UseRedis)

        AddRedisCaching(builder);
#endif

        return appSettings;
    }

    // Only the origins listed in "Cors:AllowedOrigins" can call the API from a browser.
    private static void AddCorsFromConfiguration(WebApplicationBuilder builder)
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
        {
            if (allowedOrigins.Length > 0)
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .WithMethods("GET", "POST", "PUT", "DELETE")
                    .AllowCredentials()
                    .WithExposedHeaders(HeaderNames.ContentDisposition);
            }
        }));
    }

    // Behind a reverse proxy that is not on the loopback address, list it in "ForwardedHeaders:KnownProxies"
    // or its network (CIDR notation) in "ForwardedHeaders:KnownNetworks".
    private static void AddForwardedHeadersFromConfiguration(WebApplicationBuilder builder)
    {
        var proxies = builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [];
        var networks = builder.Configuration.GetSection("ForwardedHeaders:KnownNetworks").Get<string[]>() ?? [];

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            foreach (var proxy in proxies)
            {
                options.KnownProxies.Add(System.Net.IPAddress.Parse(proxy));
            }

            foreach (var network in networks)
            {
                options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
            }
        });
    }
#if (UseRateLimit)

    private static void AddRateLimiting(WebApplicationBuilder builder)
    {
        var permitLimit = builder.Configuration.GetValue("RateLimiting:PermitLimit", 100);
        var window = TimeSpan.FromSeconds(builder.Configuration.GetValue("RateLimiting:WindowSeconds", 60));

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = permitLimit, Window = window }));
        });
    }
#endif
#if (UseRedis)

    private static void AddRedisCaching(WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");

        builder.Services.AddStackExchangeRedisCache(options => options.Configuration = connectionString);
        builder.Services.AddStackExchangeRedisOutputCache(options => options.Configuration = connectionString);
        builder.Services.AddOutputCache();
        builder.Services.AddHybridCache();
    }
#endif
}
