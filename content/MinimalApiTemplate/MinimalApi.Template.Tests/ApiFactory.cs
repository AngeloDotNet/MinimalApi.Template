using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MinimalApi.Template.Api;

namespace MinimalApi.Template.Tests;

/// <summary>
/// Runs the API in memory. The default connection string points to nothing: tests that need a database set their own.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string AllowedOrigin = "https://allowed.example";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Cors:AllowedOrigins:0", AllowedOrigin);
        builder.UseSetting("ConnectionStrings:SqlConnection", "Data Source=localhost,1;Initial Catalog=tests;Integrated Security=True;Connect Timeout=1;TrustServerCertificate=True");
#if (UseIdempotency && UseRedis)
        // No Redis during the tests: a port where nothing listens.
        builder.UseSetting("Redis:Port", "1");
        builder.UseSetting("Redis:Password", "only-for-tests");
#endif
#if (UseSqlLogs)
        // No log database during the tests: keep the console sink only.
        builder.UseSetting("ConnectionStrings:LogsConnection", "Data Source=localhost,1;Initial Catalog=tests;Integrated Security=True;Connect Timeout=1;TrustServerCertificate=True");
        builder.UseSetting("Serilog:WriteTo:0:Args:sinkOptionsSection:autoCreateSqlTable", "false");
#endif
    }
}
