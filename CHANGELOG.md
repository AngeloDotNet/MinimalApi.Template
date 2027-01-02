# Changelog

## 2027-01-02

### Tests and CI for the new options

**Why:** some behaviour of the new options was not covered by any test or CI variant.

**What:** generated tests for paging out of range, for the defaults of the optional middleware and, with `--redis`, for the data and output caches (in memory stores, no Redis needed, so the Redis level of the data cache is not exercised). Three CI variants: `jwt-sample`, `redis-docker` and `idempotency-no-sample`. The features table of the root READMEs now lists the security headers and the middleware.

**Check:** the 15 CI variants, generated locally, build with no warnings and their tests pass (LocalDB for the database). Docker, a real Redis and the new CI jobs were not run.

### Middleware switches and option --idempotency

**Why:** give the generated API a complete and ordered pipeline that can be adjusted from configuration.

**What:** security headers, correlation ID (new package `TinyAppEngine.CorrelationId` 1.0.2) and status code pages always on; HSTS (never in Development), HTTPS redirection and compression can be switched off, static files, cookie policy, session, antiforgery and response caching can be switched on in the `Middleware` section of `appsettings.json`. The rate limiter now runs between authentication and authorization, so rejected requests are counted. New option `--idempotency` (`TinyAppEngine.Idempotency` 1.0.5, only with `--auth jwt`; with `--redis` the keys are in Redis, which then needs a password, also in `compose.yaml`). An unknown key in `Middleware` stops the startup.

**Check:** generated variants build with no warnings and their tests pass; with LocalDB all 30 tests of `--idempotency --auth jwt --sample` pass, including the one that sends the same create twice. Redis and Docker were not run.

### Option --repository

**Why:** let a generated project use the AppEngine repository and unit of work without wiring them by hand.

**What:** new template option, off by default, adding `TinyAppEngine.EFCore.Repositories` 3.0.2 and `TinyAppEngine.EFCore.UnitOfWork` 4.0.3 with their registration; `Product` repository with `--sample`. CI covers the new variant.

**Check:** generated variants default, `--sample`, `--repository`, `--repository --sample` and all options build with no warnings and their tests pass (the SQL Server test is skipped locally).

### Kit rules update

**Why:** keep the project rules aligned with the kit template (`core.md` 4.13).

**What:** rule files under `.claude/`, `_template/avvio-progetto.md` and `CLAUDE.md`. Errors and results use only the AppEngine types.

**Check:** the comparison with the template reports only `NuGet.config` as different, kept on purpose.

## 2027-01-01

### Dependabot on develop

- Dependabot opens its pull requests against `develop` instead of `main`.

### Rilascio 2.0.0

The details are in the sections below.

**Added:**

- Options `--auth jwt`, `--sample`, `--rate-limit`, `--otel`, `--redis`, `--sql-logs`, `--docker`, `--sql-version`.
- Test project, health checks, `global.json`, `.editorconfig`, central package management, NuGet audit, user secrets.
- README for the generated project, `ci` workflow, Dependabot, README banner.

**Changed:**

- **Breaking:** current AppEngine packages and libraries, xUnit 4, new sample routes and API project folder.
- Publishing runs on tags equal to the package version, without the `v` prefix.

**Fixed:**

- CORS, time zone errors, package content, generated `.gitignore` and `NuGet.config`, EF Core logging.

**Security:**

- The sample product endpoints require a token with `--auth jwt`.
- Default Swagger credentials removed; vulnerable `Microsoft.Bcl.Cryptography` replaced.

### Readmes in Italian and English (2027-01-01)

- `README.md` is now in Italian and `README.en.md` in English, both in the repository root and in the generated project; documentation added to the wiki.

### Protected product endpoints (2027-01-01)

- With `--auth jwt --sample`, all the product endpoints now require a token: before this change anyone could create, update and delete products.

### AppEngine packages (2026-12-31)

- `TinyAppEngine` 6.0.2, `.EFCore` 5.0.4, `.Validations` 2.0.4; added `.Results.Abstractions` 1.0.2 and `.Logging.Serilog` 2.0.6; `.Tools` is no longer referenced directly.
- Results, errors, OpenAPI, authentication, localization and serialization now come from the `AppEngine.*` libraries instead of `AppEngine.Tools`.
- OpenTelemetry packages (`--otel`) 1.22.0.
- **Breaking:** xUnit 4.0.4 with `xunit.runner.visualstudio` 4.0.2. `global.json` selects Microsoft.Testing.Platform for `dotnet test`, so some arguments, such as the test filter, differ.
- **Breaking:** `CustomFailureReasons` and its 501 mapping were removed: `FailureReason` does not accept custom values.
- The invalid time zone error no longer repeats the value sent by the client.
- **Breaking (`--sample`):** `GET /api/v1/products/paged` and `ProductRepository` were removed. The list `GET /api/v1/products?pageNumber=1&pageSize=20` of `TinyAppEngine.EFCore` is paged and works directly on the `DbContext`; a page size above 100 is answered with 400.

### Rate limiting and health checks (2026-12-31)

- `--rate-limit` uses `TinyAppEngine.Security` instead of hand-written code: limits apply per authenticated user or client address. The settings are now `RateLimiting:AnonymousPermitLimit` (100), `AuthenticatedPermitLimit` (300) and `Window` (one minute).
- Health checks use `TinyAppEngine.HealthChecks` 1.0.4, which replaces `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`. The paths stay `/health/live` and `/health/ready`, and the `HealthChecks` section configures them.
- `--redis` still uses hand-written code: adopting `TinyAppEngine.Caching.Redis` waits for a new release of the AppEngine packages (#19).

### Branding (2026-12-31)

- New package icon (`docs/icon.png`, set as `PackageIcon`) and new README banner.

### Breaking changes

- Sample routes moved from `/test2/test/...` to `/api/v1/test/...`.
- `GET datetime` returns a `DateTimeOffset` (UTC without the `x-time-zone` header) instead of server local time as text.
- CORS allows only the origins in `Cors:AllowedOrigins`.
- OpenAPI and the documentation UI are exposed only when `ApiDocumentation:Enabled` is true.
- The API project folder is now `<Name>.Api`.
- The `--framework` option, which had no effect, was removed.

### Fixed

- Any origin could call the API with credentials.
- An invalid time zone was answered with HTTP 200.
- The generated `.gitignore` was placed in the API folder instead of the solution root.
- `bin`, `obj` and `artifacts` folders could end up in the template package.
- The generated `NuGet.config` did not declare the `nuget.org` source it mapped.
- Vulnerable transitive package `Microsoft.Bcl.Cryptography` 10.0.2.
- EF Core logged to the console bypassing Serilog, and pending model changes were silenced.
- Default Swagger credentials removed from `appsettings.json`.

### Changed

- .NET packages updated to 10.0.16, TinyAppEngine packages to the latest versions of the private feed.
- `Program.cs` split into extension methods; packages referenced by the project that uses them.
- Unused `UseResponseCaching`, `ClientTimeProvider` and references removed.
- Publishing now runs on version tags, after `ci`, instead of on every push to `main`.
- `README.md` rewritten.

### Not verified

- Run against a real SQL Server: LocalDB on the development machine does not start. The CRUD was tested on a temporary SQLite copy, and the migration matches the model.
- `Dockerfile` and `compose.yaml`: Docker is not installed.
- Runtime behaviour of `--redis`, `--sql-logs` and `--otel` with real servers (they build and the tests pass).
- GitHub workflows and Dependabot: they run only after a push.

### Known issues in the AppEngine library (separate repository)

AppEngine is under a massive refactoring. These notes come from its local sources as of 2026-12-13 and may be outdated. The template pins exact `TinyAppEngine` versions: after upgrading them, run every template option again.

- `Result<T>` with a value type answers a failure with the default value instead of problem details.
- `AddVersioningApi` ignores its versioning options (`options => options = apiVersionOptions`).
- `DefaultExceptionHandler` exposes exception type and message in every environment.
- `SwaggerBasicAuthenticationMiddleware` does not protect `/openapi/*.json`.
- `AddHttpJsonOptions` omits `0` and `false` from JSON responses.

### Proposed commits

1. `fix!: restrict CORS, hide API docs outside development, fix packaging and gitignore`
2. `build: update to .NET 10.0.16 with central package management`
3. `refactor!: split startup, rename API folder, rewrite sample endpoints`
4. `feat: add optional template features and tests`
5. `ci: verify every template option, publish on tags`
6. `docs: rewrite README, add banner and changelog`
