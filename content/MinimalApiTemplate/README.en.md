# MinimalApi.Template

[Italiano](README.md) · **English**

ASP.NET Core Minimal API on .NET 10, created with the `dotnet new minimalapi` template. [Template documentation](http://wiki.aepserver.it/minimalapi-template/intro) (in Italian).

## Projects

| Project | Responsibility |
|---|---|
| `MinimalApi.Template.Api` | Host, endpoints, configuration |
| `MinimalApi.Template.BusinessLayer` | Business logic and validators, independent of HTTP |
| `MinimalApi.Template.DataAccessLayer` | DbContext, entities, migrations |
| `MinimalApi.Template.Tests` | Integration tests |

## Getting started

Store the connection string outside the repository, then run the API:

```shell
dotnet user-secrets set "ConnectionStrings:SqlConnection" "<connection string>" --project MinimalApi.Template.Api
dotnet run --project MinimalApi.Template.Api
```

The API listens on `https://localhost:5001`.

## Configuration

Settings live in `appsettings.json`. Override them with user secrets (Development) or environment variables, using `__` as the section separator.

| Key | Purpose |
|---|---|
| `ConnectionStrings:SqlConnection` | Application database (required) |
| `AppSettings:ApiVersions` | Published API versions |
| `AppSettings:ApiDocumentationTool` | `None`, `SwaggerUI` or `Scalar` |
| `ApiDocumentation:Enabled` | Exposes OpenAPI and the documentation UI. On in Development only |
| `Cors:AllowedOrigins` | Browser origins allowed to call the API. Empty means none |
| `ForwardedHeaders:KnownProxies`, `KnownNetworks` | Reverse proxies whose forwarded headers are trusted |
| `Database:ApplyMigrationsOnStartup` | Applies pending migrations when the API starts |
| `HealthChecks` | Paths of the `/health/live` and `/health/ready` endpoints, database check timeout, optional API key for readiness |
<!--#if (UseJwt) -->
| `JwtSettings:JwtBearer:SecurityKey` | Signing key, at least 32 characters (required outside Development) |
<!--#endif -->
<!--#if (UseRateLimit) -->
| `RateLimiting:AnonymousPermitLimit`, `AuthenticatedPermitLimit`, `Window` | Requests allowed in each window per client address, or per authenticated user |
<!--#endif -->
<!--#if (UseRedis) -->
| `ConnectionStrings:Redis` | Redis server used for caching |
<!--#endif -->
<!--#if (UseSqlLogs) -->
| `ConnectionStrings:LogsConnection` | Log database. The database must exist, the table is created automatically |
<!--#endif -->
<!--#if (UseOtel) -->
| `OTEL_EXPORTER_OTLP_ENDPOINT` | OTLP collector. Telemetry is exported only when set |
<!--#endif -->

## Adding endpoints

Implement `IEndpointRouteHandlerBuilder` in the `Api` project: it is discovered at startup. See `Endpoints/TestEndpoints.cs`. Return failures as `Result` and convert them with `result.ToApiResponse(HttpContext)`.

> [!NOTE]
> Use a reference type as the content of `Result<T>`. With a value type, a failed result is answered with the default value instead of the problem details.
<!--#if (UseJwt) -->

## Authentication

Endpoints marked with `RequireAuthorization()` expect a JWT Bearer token, see `Endpoints/SecureEndpoints.cs`. Issue tokens from your login endpoint with `IJwtBearerService.CreateTokenAsync`.
<!--#if (UseSample) -->

All the product endpoints, reads included, require a token.
<!--#endif -->

`appsettings.Development.json` contains a key generated for local development only. Never use it in another environment.
<!--#endif -->
<!--#if (UseRedis) -->

## Caching

`Endpoints/CacheEndpoints.cs` shows the two caches: `GET /api/v1/cache/data` uses `HybridCache` (memory, then Redis), `GET /api/v1/cache/output` stores the whole response with output caching. Both expire after 30 seconds.
<!--#endif -->

<!--#if (UseRepository) -->
## Repository and unit of work

`IUnitOfWork` is registered for `ApplicationDbContext`. The repository never saves: after your changes call `SaveChangesAsync` on the unit of work.

The template uses `NoTracking`: pass an entity read without tracking to the repository `Update` before saving, otherwise the change is lost without any error. For a transaction use `ExecuteInTransactionAsync`, reading and changing inside the operation: `BeginTransactionAsync` does not work with `EnableRetryOnFailure`, which the template enables.
<!--#if (UseSample) -->

`IRepository<Product, int>` is registered with the `name` (default) and `price` sort orders. It checks neither permissions nor record ownership: add them in the endpoints that use it. The `Product` endpoints stay on the `DbContext`.
<!--#endif -->

For another entity, register it in `Extensions/PersistenceExtensions.cs` with `AddPersistence`.

<!--#endif -->
## Database migrations

```shell
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> -p MinimalApi.Template.DataAccessLayer -s MinimalApi.Template.Api
dotnet ef database update -p MinimalApi.Template.DataAccessLayer -s MinimalApi.Template.Api
```

## Tests

```shell
dotnet test
```
<!--#if (UseSample) -->

The CRUD test needs a SQL Server and is skipped otherwise. It creates a temporary database and deletes it:

```shell
# PowerShell
$env:TEST_SQL_CONNECTION = "Data Source=localhost;Integrated Security=True;TrustServerCertificate=True"
dotnet test
```
<!--#endif -->
<!--#if (UseDocker) -->

## Containers

Create a `.env` file (ignored by Git) with a strong password, then start the stack:

```shell
echo "SA_PASSWORD=<strong password>" > .env
docker compose up --build
```

The API is available at `http://localhost:8080`. The compose file is meant for local development.
<!--#endif -->

## Package sources

`TinyAppEngine` packages come from a private HTTP feed declared in `NuGet.config`. The build machine must be able to reach it.
