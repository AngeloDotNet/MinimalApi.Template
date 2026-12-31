using AppEngine.EFCore.DependencyInjection;
using AppEngine.OpenApi.Options;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MinimalApi.Template.DataAccessLayer;
using Scalar.AspNetCore;
using Serilog;

namespace MinimalApi.Template.Api.Extensions;

internal static class PipelineExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app, AppSettings appSettings)
    {
        // Convenient for local containers. In production prefer applying migrations during deployment.
        if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            app.ApplyMigrations<ApplicationDbContext>();
        }

        app.UseForwardedHeaders();
        app.UseSerilogRequestLogging(options => options.IncludeQueryInRequestPath = true);
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseResponseCompression();

        if (app.Configuration.GetValue<bool>("ApiDocumentation:Enabled"))
        {
            app.MapApiDocumentation(appSettings);
        }

        app.UseRouting();
        app.UseCors();
        app.UseRequestLocalization();
#if (UseJwt)
        app.UseAuthentication();
        app.UseAuthorization();
#endif
#if (UseRateLimit)
        app.UseRateLimiter();
#endif
#if (UseRedis)
        app.UseOutputCache();
#endif

        // "live" only says that the process responds; "ready" also checks the dependencies.
        var live = app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        var ready = app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
#if (UseRateLimit)
        live.DisableRateLimiting();
        ready.DisableRateLimiting();
#endif

        // Discovers every IEndpointRouteHandlerBuilder of this assembly.
        app.MapEndpoints();

        return app;
    }

    private static void MapApiDocumentation(this WebApplication app, AppSettings appSettings)
    {
        var tool = appSettings.ApiDocumentationTool;
        var swaggerSettings = app.Configuration.GetSection(nameof(SwaggerSettings)).Get<SwaggerSettings>() ?? new();
        var scalarSettings = new ScalarSettings
        {
            Title = $"{app.Environment.ApplicationName} API Reference",
            Theme = ScalarTheme.BluePlanet
        };

        // One OpenAPI document for each API version.
        app.MapOpenApi().WithDocumentPerVersion();
        AppEngine.OpenApi.DependencyInjection.ServiceCollectionExtensions.MapDocumentationTool(appSettings, tool, swaggerSettings, scalarSettings, app);
    }
}
