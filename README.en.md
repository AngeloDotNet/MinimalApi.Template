![MinimalApi.Template - a layered .NET 10 Minimal API starter](https://raw.githubusercontent.com/AngeloDotNet/MinimalApi.Template/main/docs/banner.png)

# MinimalApi.Template

[![ci](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml/badge.svg)](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![MIT license](https://img.shields.io/badge/license-MIT-green)

[Italiano](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/README.md) · **English**

A `dotnet new` template that creates a layered ASP.NET Core Minimal API on .NET 10, with persistence, logging, API versioning, OpenAPI documentation and tests already wired up. Optional features are added only when you ask for them.

[Features](#features) · [Installation](#installation) · [Quick start](#quick-start) · [Options](#template-options) · [Packages](#packages) · [Documentation](#documentation) · [Security](#security) · [License](#license)

---

## Features

Every generated project includes:

| Area | What you get |
|---|---|
| Architecture | API, business layer, data access layer and test projects |
| Persistence | Entity Framework Core 10 with SQL Server, retry on failure, typed database exceptions |
| API | Minimal APIs discovered automatically, URL segment versioning, problem details for errors |
| Documentation | OpenAPI with Swagger UI or Scalar, enabled in Development only by default |
| Validation | FluentValidation endpoint filters |
| Observability | Serilog structured logging, liveness and readiness health checks |
| Security | Security headers, HSTS and HTTPS redirection, CORS restricted to configured origins, forwarded headers limited to known proxies |
| Middleware | Ordered pipeline with compression and correlation ID; session, antiforgery and others are switched on from configuration |
| Quality | xUnit integration tests, `.editorconfig`, central package management, NuGet audit |

---

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server 2019 or later, to run the generated API against a database
- Access to the BaGet feed `nuget.aepserver.it`, which hosts the template and the `TinyAppEngine` packages
- Docker, only for the `--docker` option

---

## Installation

1. Add the package source.

   ```shell
   dotnet nuget add source http://nuget.aepserver.it/v3/index.json --name Baget --allow-insecure-connections
   ```

2. Install the template.

   ```shell
   dotnet new install MinimalApi.Template
   ```

> [!WARNING]
> The feed is served over HTTP, so packages are not protected in transit. Use it only on networks you trust.

To update, run `dotnet new update`. To remove the template, run `dotnet new uninstall MinimalApi.Template`.

---

## Quick start

```shell
dotnet new minimalapi -n Shop
cd Shop

dotnet user-secrets set "ConnectionStrings:SqlConnection" "<your connection string>" --project Shop.Api
dotnet run --project Shop.Api
```

The API listens on `https://localhost:5001`. In Development the documentation UI is served at the root address.

| Endpoint | Description |
|---|---|
| `GET /api/v1/test/hello` | Greeting message |
| `GET /api/v1/test/datetime` | Current time, in the time zone of the optional `x-time-zone` header |
| `GET /health/live` | The process is running |
| `GET /health/ready` | The dependencies are reachable |
| `GET /openapi/v1.json` | OpenAPI document |

---

## Template options

```shell
dotnet new minimalapi -n Shop --auth jwt --sample --otel --sql-version 2025
```

| Option | Values | Default | Adds |
|---|---|---|---|
| `--auth` | `none`, `jwt` | `none` | JWT Bearer authentication and a protected sample endpoint |
| `--sample` | flag | off | A `Product` CRUD with migration, validation, paging, auditing and soft delete. With `--auth jwt` all its endpoints require a token |
| `--rate-limit` | flag | off | Rate limiting per authenticated user or client address |
| `--otel` | flag | off | OpenTelemetry traces and metrics, exported through OTLP |
| `--redis` | flag | off | `HybridCache` and output caching backed by Redis, with sample endpoints |
| `--sql-logs` | flag | off | A Serilog sink writing to SQL Server |
| `--repository` | flag | off | Generic repository and unit of work registered in DI; the repository only with `--sample`, for `Product`, whose endpoints stay on the `DbContext` |
| `--idempotency` | flag | off | Writes repeated with the same `Idempotency-Key` run once; needs `--auth jwt`, otherwise it is not added. With `--redis` the keys live in Redis |
| `--docker` | flag | off | `Dockerfile`, `.dockerignore` and `compose.yaml` |
| `--sql-version` | `2019`, `2022`, `2025` | `2022` | The matching EF Core compatibility level |

Run `dotnet new minimalapi --help` to list the options from the command line.

> [!NOTE]
> With `--docker --sql-logs` together, logging to SQL may not work on the first start: see [issue #20](https://github.com/AngeloDotNet/MinimalApi.Template/issues/20).

---

## Packages

The generated project is built on the [AppEngine](https://github.com/AngeloDotNet/appengine) libraries:

| Package | Used for |
|---|---|
| `TinyAppEngine` | OpenAPI, authentication, errors, results, serialization, localization and rate limiting |
| `TinyAppEngine.EFCore` | CRUD endpoints, audit and soft delete interceptors, migrations |
| `TinyAppEngine.EFCore.Repositories`, `.EFCore.UnitOfWork` | Repository and unit of work (`--repository`) |
| `TinyAppEngine.CorrelationId` | Request identifier in responses and logs |
| `TinyAppEngine.Idempotency`, `.Idempotency.Redis` | Request idempotency (`--idempotency`, on Redis with `--redis`) |
| `TinyAppEngine.Validations` | Endpoint validation with FluentValidation |
| `TinyAppEngine.Results.Abstractions` | The `Result` type returned by the business layer |
| `TinyAppEngine.Logging.Serilog` | Log enrichment with request data |
| `TinyAppEngine.HealthChecks` | The `/health/live` and `/health/ready` endpoints |

---

## Generated solution

```text
Shop/
├── Shop.Api/                 Host, endpoints, configuration
├── Shop.BusinessLayer/       Business logic and validators, independent of HTTP
├── Shop.DataAccessLayer/     DbContext, entities, migrations
├── Shop.Tests/               Integration tests
├── Directory.Build.props     Shared build settings
├── Directory.Packages.props  Package versions
├── global.json               Required SDK
├── README.md                 Configuration and commands (Italian)
└── README.en.md              The same in English
```

Dependencies point in one direction: `Api` → `BusinessLayer` → `DataAccessLayer`.

---

## Documentation

- [MinimalApi.Template wiki](http://wiki.aepserver.it/minimalapi-template/intro) (in Italian)
- [README of the generated project](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/content/MinimalApiTemplate/README.en.md): configuration, secrets, migrations, tests and containers
- [CHANGELOG](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/CHANGELOG.md)

---

## Security

- No secrets in the repository: connection strings and keys come from user secrets or environment variables.
- The JWT key in `appsettings.Development.json` is generated for local development only: never use it elsewhere.
- Expose OpenAPI and the documentation UI in Development only.
- `compose.yaml` is meant for local development, not for production.
- Check package vulnerabilities with `dotnet list package --vulnerable --include-transitive`.

---

## Maintaining the template

The content lives in `content/MinimalApiTemplate`. Optional code is delimited by `#if (UseXxx)` blocks, driven by the symbols in `.template.config/template.json`, so verify changes on a generated project rather than on the source folder.

```shell
dotnet pack MinimalApi.Template.csproj -c Release -o ./out
dotnet new install ./out/MinimalApi.Template.<version>.nupkg
dotnet new minimalapi -n Demo -o ../Demo --sample
cd ../Demo
dotnet build -warnaserror
dotnet test
```

The `ci` workflow repeats these steps for each option and for all of them together.

To release a new version:

1. Update `PackageVersion` in `MinimalApi.Template.csproj` and describe the changes in the CHANGELOG.
2. Push a matching tag, for example `2.0.0`: the `publish` workflow verifies the template and pushes the package.

Issues and pull requests are welcome: create a working branch, keep the change focused and make sure `ci` passes.

---

## License

Released under the MIT License: see [LICENSE](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/LICENSE).
