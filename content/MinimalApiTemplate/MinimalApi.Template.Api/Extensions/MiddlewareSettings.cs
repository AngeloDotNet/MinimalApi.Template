namespace MinimalApi.Template.Api.Extensions;

/// <summary>
/// Switches of the optional middleware, read from the "Middleware" section of the configuration.
/// A missing key keeps the default below, an unknown key stops the startup.
/// </summary>
internal sealed class MiddlewareSettings
{
    public bool Hsts { get; set; } = true;

    public bool HttpsRedirection { get; set; } = true;

    public bool ResponseCompression { get; set; } = true;

    public bool StaticFiles { get; set; }

    public bool CookiePolicy { get; set; }

    public bool Session { get; set; }

    public bool Antiforgery { get; set; }

    public bool ResponseCaching { get; set; }

    public static MiddlewareSettings Read(IConfiguration configuration)
        => configuration.GetSection("Middleware").Get<MiddlewareSettings>(options => options.ErrorOnUnknownConfiguration = true) ?? new();
}
