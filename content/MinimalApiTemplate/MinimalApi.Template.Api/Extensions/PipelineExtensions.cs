using AppEngine.CorrelationId;
using AppEngine.EFCore.DependencyInjection;
using AppEngine.HealthChecks;
#if (UseIdempotency)
using AppEngine.Idempotency;
#endif
using AppEngine.OpenApi.Options;
using AppEngine.Security;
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

        var middleware = app.Services.GetRequiredService<MiddlewareSettings>();

        // The order matters: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/
        app.UseForwardedHeaders();
        app.UseEngineCorrelationId();
        app.UseSecurityHeaders();
        app.UseSerilogRequestLogging(options =>
        {
            options.IncludeQueryInRequestPath = true;
            options.EnrichDiagnosticContext = (diagnosticContext, context) =>
                diagnosticContext.Set("CorrelationId", context.GetCorrelationId());
        });
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        // Never in Development: the browser would force HTTPS on localhost for the following days.
        if (middleware.Hsts && !app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        if (middleware.HttpsRedirection)
        {
            app.UseHttpsRedirection();
        }

        if (middleware.ResponseCompression)
        {
            app.UseResponseCompression();
        }

        if (middleware.StaticFiles)
        {
            app.UseStaticFiles();
        }

        if (middleware.CookiePolicy)
        {
            app.UseCookiePolicy();
        }

        if (app.Configuration.GetValue<bool>("ApiDocumentation:Enabled"))
        {
            app.MapApiDocumentation(appSettings);
        }

        app.UseRouting();
        app.UseCors();
        app.UseRequestLocalization();
#if (UseJwt)
        app.UseAuthentication();
#endif
#if (UseRateLimit)
        // After authentication, to count by user, and before authorization, to count rejected requests too.
        app.UseRateLimiter();
#endif
#if (UseJwt)
        app.UseAuthorization();
#endif
#if (UseIdempotency)
        // After authorization: a saved response is replayed without running the endpoint again.
        app.UseEngineIdempotency();
#endif

        if (middleware.Session)
        {
            app.UseSession();
        }

        if (middleware.Antiforgery)
        {
            app.UseAntiforgery();
        }

        if (middleware.ResponseCaching)
        {
            app.UseResponseCaching();
        }
#if (UseRedis)

        app.UseOutputCache();
#endif

        // "live" only says that the process responds; "ready" also checks the dependencies.
#if (UseRateLimit)
        app.MapEngineHealthChecks().DisableRateLimiting();
#else
        app.MapEngineHealthChecks();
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
