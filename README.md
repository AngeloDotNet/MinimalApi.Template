![MinimalApi.Template: punto di partenza a livelli per Minimal API .NET 10](https://raw.githubusercontent.com/AngeloDotNet/MinimalApi.Template/main/docs/banner.png)

# MinimalApi.Template

[![ci](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml/badge.svg)](https://github.com/AngeloDotNet/MinimalApi.Template/actions/workflows/ci.yml) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![Licenza MIT](https://img.shields.io/badge/licenza-MIT-green)

**Italiano** · [English](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/README.en.md)

Template `dotnet new` che crea una Minimal API ASP.NET Core a livelli su .NET 10, con persistenza, log, versionamento, documentazione OpenAPI e test già collegati. Le funzioni opzionali si aggiungono solo se le chiedi.

[Funzionalità](#funzionalità) · [Installazione](#installazione) · [Avvio rapido](#avvio-rapido) · [Opzioni](#opzioni-del-template) · [Pacchetti](#pacchetti) · [Documentazione](#documentazione) · [Sicurezza](#sicurezza) · [Licenza](#licenza)

---

## Funzionalità

Ogni progetto generato include:

| Area | Cosa trovi |
|---|---|
| Architettura | Progetti API, business layer, data access layer e test |
| Persistenza | Entity Framework Core 10 con SQL Server, nuovi tentativi sugli errori transitori, eccezioni tipizzate |
| API | Minimal API scoperte automaticamente, versionamento nell'URL, errori come problem details |
| Documentazione | OpenAPI con Swagger UI o Scalar, attiva per default solo in Development |
| Validazione | Filtri FluentValidation sugli endpoint |
| Osservabilità | Log strutturati con Serilog, health check di liveness e readiness |
| Sicurezza | Header di sicurezza, HSTS e reindirizzamento a HTTPS, CORS limitato alle origini configurate, forwarded headers solo dai proxy noti |
| Middleware | Pipeline ordinata con compressione e correlation ID; sessione, antiforgery e altri si accendono dalla configurazione |
| Qualità | Test di integrazione xUnit, `.editorconfig`, versioni dei pacchetti centralizzate, audit NuGet |

---

## Requisiti

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server 2019 o successivo, per eseguire l'API generata su un database
- Accesso al feed BaGet `nuget.aepserver.it`, che ospita il template e i pacchetti `TinyAppEngine`
- Docker, solo per l'opzione `--docker`

---

## Installazione

1. Aggiungi la sorgente dei pacchetti.

   ```shell
   dotnet nuget add source http://nuget.aepserver.it/v3/index.json --name Baget --allow-insecure-connections
   ```

2. Installa il template.

   ```shell
   dotnet new install MinimalApi.Template
   ```

> [!WARNING]
> Il feed usa HTTP, quindi i pacchetti non sono protetti in transito. Usalo solo da reti fidate.

Per aggiornare esegui `dotnet new update`; per rimuovere il template `dotnet new uninstall MinimalApi.Template`.

---

## Avvio rapido

```shell
dotnet new minimalapi -n Shop
cd Shop

dotnet user-secrets set "ConnectionStrings:SqlConnection" "<stringa di connessione>" --project Shop.Api
dotnet run --project Shop.Api
```

L'API risponde su `https://localhost:5001`. In Development l'interfaccia di documentazione è all'indirizzo radice.

| Endpoint | Descrizione |
|---|---|
| `GET /api/v1/test/hello` | Messaggio di saluto |
| `GET /api/v1/test/datetime` | Ora corrente, nel fuso dell'header facoltativo `x-time-zone` |
| `GET /health/live` | Il processo è attivo |
| `GET /health/ready` | Le dipendenze sono raggiungibili |
| `GET /openapi/v1.json` | Documento OpenAPI |

---

## Opzioni del template

```shell
dotnet new minimalapi -n Shop --auth jwt --sample --otel --sql-version 2025
```

| Opzione | Valori | Default | Cosa aggiunge |
|---|---|---|---|
| `--auth` | `none`, `jwt` | `none` | Autenticazione JWT Bearer e un endpoint protetto di esempio |
| `--sample` | flag | spenta | CRUD `Product` con migrazione, validazione, paginazione, audit e soft delete. Con `--auth jwt` tutti i suoi endpoint richiedono un token |
| `--rate-limit` | flag | spenta | Limite di richieste per utente autenticato o indirizzo del client |
| `--otel` | flag | spenta | Tracce e metriche OpenTelemetry, esportate con OTLP |
| `--redis` | flag | spenta | `HybridCache` e output caching su Redis, con endpoint di esempio |
| `--sql-logs` | flag | spenta | Log Serilog scritti anche su SQL Server |
| `--repository` | flag | spenta | Repository generico e unit of work registrati nella DI; il repository solo con `--sample`, per `Product`, i cui endpoint restano sul `DbContext` |
| `--idempotency` | flag | spenta | Una sola esecuzione delle scritture ripetute con `Idempotency-Key`; richiede `--auth jwt`, altrimenti non viene aggiunta. Con `--redis` le chiavi stanno su Redis |
| `--docker` | flag | spenta | `Dockerfile`, `.dockerignore` e `compose.yaml` |
| `--sql-version` | `2019`, `2022`, `2025` | `2022` | Compatibility level di EF Core corrispondente |

`dotnet new minimalapi --help` elenca le opzioni da riga di comando.

> [!NOTE]
> Con `--docker --sql-logs` insieme, il log su SQL può non funzionare al primo avvio: vedi la [issue #20](https://github.com/AngeloDotNet/MinimalApi.Template/issues/20).

---

## Pacchetti

Il progetto generato si appoggia alle librerie [AppEngine](https://github.com/AngeloDotNet/appengine):

| Pacchetto | Uso nel progetto |
|---|---|
| `TinyAppEngine` | OpenAPI, autenticazione, errori, risultati, serializzazione, localizzazione e rate limiting |
| `TinyAppEngine.EFCore` | Endpoint CRUD, interceptor di audit e soft delete, migrazioni |
| `TinyAppEngine.EFCore.Repositories`, `.EFCore.UnitOfWork` | Repository e unit of work (`--repository`) |
| `TinyAppEngine.CorrelationId` | Identificativo di richiesta in risposta e nei log |
| `TinyAppEngine.Idempotency`, `.Idempotency.Redis` | Idempotenza delle richieste (`--idempotency`, su Redis con `--redis`) |
| `TinyAppEngine.Validations` | Validazione degli endpoint con FluentValidation |
| `TinyAppEngine.Results.Abstractions` | Tipo `Result` restituito dal business layer |
| `TinyAppEngine.Logging.Serilog` | Arricchimento dei log con i dati della richiesta |
| `TinyAppEngine.HealthChecks` | Endpoint `/health/live` e `/health/ready` |

---

## Soluzione generata

```text
Shop/
├── Shop.Api/                 Host, endpoint, configurazione
├── Shop.BusinessLayer/       Logica e validatori, indipendenti da HTTP
├── Shop.DataAccessLayer/     DbContext, entità, migrazioni
├── Shop.Tests/               Test di integrazione
├── Directory.Build.props     Impostazioni di build comuni
├── Directory.Packages.props  Versioni dei pacchetti
├── global.json               SDK richiesto
├── README.md                 Configurazione e comandi (italiano)
└── README.en.md              Lo stesso in inglese
```

Le dipendenze vanno in una sola direzione: `Api` → `BusinessLayer` → `DataAccessLayer`.

---

## Documentazione

- [Wiki di MinimalApi.Template](http://wiki.aepserver.it/minimalapi-template/intro)
- [README del progetto generato](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/content/MinimalApiTemplate/README.md): configurazione, segreti, migrazioni, test e container
- [CHANGELOG](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/CHANGELOG.md)

---

## Sicurezza

- Nessun segreto nel repository: stringhe di connessione e chiavi arrivano da User Secrets o variabili d'ambiente.
- La chiave JWT in `appsettings.Development.json` è generata per il solo sviluppo locale: non usarla altrove.
- OpenAPI e interfaccia di documentazione vanno esposti solo in Development.
- `compose.yaml` serve allo sviluppo locale, non alla produzione.
- Controlla le vulnerabilità dei pacchetti con `dotnet list package --vulnerable --include-transitive`.

---

## Manutenzione del template

Il contenuto è in `content/MinimalApiTemplate`. Il codice opzionale è racchiuso in blocchi `#if (UseXxx)`, guidati dai simboli di `.template.config/template.json`: le modifiche si verificano su un progetto generato, non sulla cartella sorgente.

```shell
dotnet pack MinimalApi.Template.csproj -c Release -o ./out
dotnet new install ./out/MinimalApi.Template.<versione>.nupkg
dotnet new minimalapi -n Demo -o ../Demo --sample
cd ../Demo
dotnet build -warnaserror
dotnet test
```

Il workflow `ci` ripete questi passi per ogni opzione e per tutte insieme.

Per pubblicare una versione:

1. Aggiorna `PackageVersion` in `MinimalApi.Template.csproj` e descrivi le modifiche nel CHANGELOG.
2. Invia il tag corrispondente, per esempio `2.0.0`: il workflow `publish` verifica il template e pubblica il pacchetto.

Issue e pull request sono benvenute: crea un branch di lavoro, tieni la modifica circoscritta e verifica che `ci` passi.

---

## Licenza

Distribuito con licenza MIT: vedi [LICENSE](https://github.com/AngeloDotNet/MinimalApi.Template/blob/main/LICENSE).
