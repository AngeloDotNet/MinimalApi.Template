using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Session;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Template.Api.Extensions;

namespace MinimalApi.Template.Tests;

public class MiddlewareTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hello = "/api/v1/test/hello";

    private static readonly string[] OffByDefault = ["StaticFiles", "CookiePolicy", "Session", "Antiforgery", "ResponseCaching"];

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Responses_carry_security_headers_and_the_correlation_id()
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, Hello);
        request.Headers.Add("X-Correlation-Id", "test-123");

        using var response = await client.SendAsync(request, CancellationToken);

        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("test-123", Assert.Single(response.Headers.GetValues("X-Correlation-Id")));
    }

    [Fact]
    public async Task An_unknown_address_is_answered_with_problem_details()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/nothing", CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.Contains("X-Content-Type-Options"));
    }

    [Theory]
    [InlineData("Development", "true", false)]
    [InlineData("Production", "true", true)]
    [InlineData("Production", "false", false)]
    public async Task Hsts_is_never_sent_in_development_and_can_be_switched_off(string environment, string enabled, bool expected)
    {
        await using var app = With(("Middleware:Hsts", enabled), environment);
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://api.example") });

        using var response = await client.GetAsync(Hello, CancellationToken);

        Assert.Equal(expected, response.Headers.Contains("Strict-Transport-Security"));
    }

    [Theory]
    [InlineData("true", HttpStatusCode.TemporaryRedirect)]
    [InlineData("false", HttpStatusCode.OK)]
    public async Task Https_redirection_can_be_switched_off(string enabled, HttpStatusCode expected)
    {
        await using var app = With(("Middleware:HttpsRedirection", enabled))
            .WithWebHostBuilder(builder => builder.UseSetting("https_port", "443"));
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync(Hello, CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public async Task Compression_can_be_switched_off(string enabled, bool expected)
    {
        await using var app = With(("Middleware:ResponseCompression", enabled));
        using var client = app.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, Hello);
        request.Headers.Add("Accept-Encoding", "gzip");

        using var response = await client.SendAsync(request, CancellationToken);

        Assert.Equal(expected, response.Content.Headers.ContentEncoding.Contains("gzip"));
    }

    [Fact]
    public void With_no_configuration_only_the_safe_middleware_is_on()
    {
        var settings = MiddlewareSettings.Read(new ConfigurationBuilder().Build());

        Assert.True(settings.Hsts);
        Assert.True(settings.HttpsRedirection);
        Assert.True(settings.ResponseCompression);
        Assert.False(settings.StaticFiles);
        Assert.False(settings.CookiePolicy);
        Assert.False(settings.Session);
        Assert.False(settings.Antiforgery);
        Assert.False(settings.ResponseCaching);
    }

    [Fact]
    public void Session_and_antiforgery_are_off_by_default()
    {
        using var scope = factory.Services.CreateScope();

        Assert.Null(scope.ServiceProvider.GetService<ISessionStore>());
        Assert.Null(scope.ServiceProvider.GetService<IAntiforgery>());
    }

    [Fact]
    public async Task The_optional_middleware_can_be_switched_on()
    {
        await using var app = factory.WithWebHostBuilder(builder =>
        {
            foreach (var name in OffByDefault)
            {
                builder.UseSetting($"Middleware:{name}", "true");
            }
        });
        using var client = app.CreateClient();

        using var response = await client.GetAsync(Hello, CancellationToken);
        using var scope = app.Services.CreateScope();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(scope.ServiceProvider.GetService<ISessionStore>());
        Assert.NotNull(scope.ServiceProvider.GetService<IAntiforgery>());
    }

    [Fact]
    public async Task An_unknown_middleware_key_stops_the_startup()
    {
        await using var app = With(("Middleware:Antiforgey", "true"));

        Assert.Throws<InvalidOperationException>(() => app.CreateClient());
    }

    private WebApplicationFactory<Api.Program> With((string Key, string Value) setting, string environment = "Development")
        => factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.UseSetting(setting.Key, setting.Value);
#if (UseJwt)
            // Outside Development there is no key in the configuration files.
            builder.UseSetting("JwtSettings:JwtBearer:SecurityKey", new string('k', 64));
#endif
        });
}
