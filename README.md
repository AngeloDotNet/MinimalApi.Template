<p align="center">
  <img src="docs/banner.png" alt="MinimalApi.Template - a layered .NET 10 Minimal API starter" width="100%">
</p>

# MinimalApi.Template

A `dotnet new` template that creates a layered ASP.NET Core Minimal API on .NET 10, with persistence, logging, API versioning, OpenAPI documentation and tests already wired up. Optional features are added only when you ask for them.

[![ci](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml/badge.svg)](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

## Contents

- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Quick start](#quick-start)
- [Template options](#template-options)
- [Generated solution](#generated-solution)
- [Maintaining the template](#maintaining-the-template)
- [Contributing](#contributing)
- [License](#license)

## Features

Every generated project includes:

| Area | What you get |
|---|---|
| Architecture | API, business layer, data access layer and test projects |
| Persistence | Entity Framework Core 10 with SQL Server, retry on failure, database exceptions as typed exceptions |
| API | Minimal APIs discovered automatically, URL segment versioning, problem details for errors |
| Documentation | OpenAPI with Swagger UI or Scalar, enabled in Development only by default |
| Validation | FluentValidation endpoint filters |
| Observability | Serilog structured logging, liveness and readiness health checks |
| Security | CORS restricted to configured origins, forwarded headers limited to known proxies |
| Quality | xUnit integration tests, `.editorconfig`, central package management, NuGet audit |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server 2019 or later, to run the generated API against a database
- Access to the BaGet feed `nuget.aepserver.it`, which hosts the template and the `TinyAppEngine` packages
- Docker, only for the `--docker` option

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

## Template options

```shell
dotnet new minimalapi -n Shop --auth jwt --sample --otel --sql-version 2025
```

| Option | Values | Default | Adds |
|---|---|---|---|
| `--auth` | `none`, `jwt` | `none` | JWT Bearer authentication and a protected sample endpoint |
| `--sample` | flag | off | A `Product` CRUD with migration, validation, paging, auditing and soft delete |
| `--rate-limit` | flag | off | Rate limiting per authenticated user or client address |
| `--otel` | flag | off | OpenTelemetry traces and metrics, exported through OTLP |
| `--redis` | flag | off | `HybridCache` and output caching backed by Redis, with sample endpoints |
| `--sql-logs` | flag | off | A Serilog sink writing to SQL Server |
| `--docker` | flag | off | `Dockerfile`, `.dockerignore` and `compose.yaml` |
| `--sql-version` | `2019`, `2022`, `2025` | `2022` | The matching EF Core compatibility level |

Run `dotnet new minimalapi --help` to list the options from the command line.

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
└── README.md                 Configuration and day-to-day commands
```

Dependencies point in one direction: `Api` → `BusinessLayer` → `DataAccessLayer`.

Configuration, secrets, migrations, tests and containers are described in the `README.md` of the generated project ([source](content/MinimalApiTemplate/README.md)).

## Maintaining the template

The template content lives in [`content/MinimalApiTemplate`](content/MinimalApiTemplate). Optional code is delimited by `#if (UseXxx)` blocks, driven by the symbols in [`template.json`](content/MinimalApiTemplate/.template.config/template.json), so verify changes on a generated project rather than on the source folder.

```shell
dotnet pack MinimalApi.Template.csproj -c Release -o ./out
dotnet new install ./out/MinimalApi.Template.<version>.nupkg
dotnet new minimalapi -n Demo -o ../Demo --sample
cd ../Demo
dotnet build -warnaserror
dotnet test
```

The [`ci`](.github/workflows/ci.yml) workflow repeats these steps for each option and for all of them together.

To release a new version:

1. Update `PackageVersion` in `MinimalApi.Template.csproj` and describe the changes in [CHANGELOG.md](CHANGELOG.md).
2. Push a matching tag, for example `v2.0.0`. The [`publish`](.github/workflows/publish.yml) workflow verifies the template and pushes the package.

## Contributing

Issues and pull requests are welcome. Create a feature branch, keep the change focused and make sure the `ci` workflow passes.

## License

Released under the [MIT License](LICENSE).
