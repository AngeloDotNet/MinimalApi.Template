# MinimalApi.Template

**Italiano** · [English](README.en.md)

Minimal API ASP.NET Core su .NET 10, creata con il template `dotnet new minimalapi`. [Documentazione del template](http://wiki.aepserver.it/minimalapi-template/intro).

## Progetti

| Progetto | Responsabilità |
|---|---|
| `MinimalApi.Template.Api` | Host, endpoint, configurazione |
| `MinimalApi.Template.BusinessLayer` | Logica e validatori, indipendenti da HTTP |
| `MinimalApi.Template.DataAccessLayer` | DbContext, entità, migrazioni |
| `MinimalApi.Template.Tests` | Test di integrazione |

## Avvio

Salva la stringa di connessione fuori dal repository, poi avvia l'API:

```shell
dotnet user-secrets set "ConnectionStrings:SqlConnection" "<stringa di connessione>" --project MinimalApi.Template.Api
dotnet run --project MinimalApi.Template.Api
```

L'API risponde su `https://localhost:5001`.

## Configurazione

Le impostazioni sono in `appsettings.json`. Si sovrascrivono con gli User Secrets (Development) o con variabili d'ambiente, usando `__` come separatore di sezione.

| Chiave | A cosa serve |
|---|---|
| `ConnectionStrings:SqlConnection` | Database dell'applicazione (obbligatoria) |
| `AppSettings:ApiVersions` | Versioni dell'API pubblicate |
| `AppSettings:ApiDocumentationTool` | `None`, `SwaggerUI` o `Scalar` |
| `ApiDocumentation:Enabled` | Espone OpenAPI e interfaccia di documentazione. Attivo solo in Development |
| `Cors:AllowedOrigins` | Origini del browser ammesse a chiamare l'API. Vuoto significa nessuna |
| `ForwardedHeaders:KnownProxies`, `KnownNetworks` | Reverse proxy di cui si accettano i forwarded headers |
| `Database:ApplyMigrationsOnStartup` | Applica le migrazioni in sospeso all'avvio |
| `HealthChecks` | Percorsi di `/health/live` e `/health/ready`, timeout del controllo sul database, API key facoltativa per la readiness |
<!--#if (UseJwt) -->
| `JwtSettings:JwtBearer:SecurityKey` | Chiave di firma, almeno 32 caratteri (obbligatoria fuori da Development) |
<!--#endif -->
<!--#if (UseRateLimit) -->
| `RateLimiting:AnonymousPermitLimit`, `AuthenticatedPermitLimit`, `Window` | Richieste ammesse in ogni finestra per indirizzo del client o per utente autenticato |
<!--#endif -->
<!--#if (UseIdempotency && UseRedis) -->
| `Redis:Host`, `Port`, `Password`, `UseTls` | Redis per le chiavi di idempotenza. La password è obbligatoria: User Secrets o `Redis__Password`, e va ripetuta in `ConnectionStrings:Redis` (`...,password=...`) |
| `Idempotency:KeyPrefix` | Prefisso delle chiavi su Redis: uno per applicazione |
<!--#endif -->
<!--#if (UseRedis) -->
| `ConnectionStrings:Redis` | Server Redis usato per la cache |
<!--#endif -->
<!--#if (UseSqlLogs) -->
| `ConnectionStrings:LogsConnection` | Database dei log. Il database deve esistere, la tabella viene creata da sola |
<!--#endif -->
<!--#if (UseOtel) -->
| `OTEL_EXPORTER_OTLP_ENDPOINT` | Collector OTLP. La telemetria viene esportata solo se impostato |
<!--#endif -->

## Middleware

Sempre attivi: header di sicurezza, correlation ID (`X-Correlation-Id`, anche nei log) e problem details per le risposte di errore senza corpo. Gli altri si accendono e spengono dalla sezione `Middleware` di `appsettings.json`:

| Chiave | Predefinito | Note |
|---|---|---|
| `Hsts` | attivo | Mai in Development |
| `HttpsRedirection` | attivo | |
| `ResponseCompression` | attivo | |
| `StaticFiles` | spento | File in `wwwroot` |
| `CookiePolicy` | spento | Cookie `HttpOnly`, `Secure`, `SameSite=Lax` |
| `Session` | spento | In memoria, quindi per una sola istanza, salvo cache distribuita registrata. Con più istanze servono anche chiavi Data Protection condivise |
| `Antiforgery` | spento | Serve agli endpoint che ricevono form. Con più istanze servono chiavi Data Protection condivise |
| `ResponseCaching` | spento | Segue le intestazioni `Cache-Control` |

## Aggiungere endpoint

Implementa `IEndpointRouteHandlerBuilder` nel progetto `Api`: viene scoperto all'avvio. Vedi `Endpoints/TestEndpoints.cs`. Restituisci gli errori come `Result` e convertili con `result.ToApiResponse(HttpContext)`.

> [!NOTE]
> Come contenuto di `Result<T>` usa un tipo riferimento. Con un tipo valore, un risultato fallito risponde con il valore predefinito invece dei problem details.
<!--#if (UseJwt) -->

## Autenticazione

Gli endpoint con `RequireAuthorization()` richiedono un token JWT Bearer, vedi `Endpoints/SecureEndpoints.cs`. I token si emettono dal tuo endpoint di login con `IJwtBearerService.CreateTokenAsync`.
<!--#if (UseSample) -->

Tutti gli endpoint dei prodotti, letture comprese, richiedono un token.
<!--#endif -->

`appsettings.Development.json` contiene una chiave generata per il solo sviluppo locale. Non usarla in altri ambienti.
<!--#endif -->
<!--#if (UseIdempotency) -->

## Idempotenza

Una scrittura ripetuta con la stessa intestazione `Idempotency-Key` viene eseguita una volta sola e riceve la risposta già prodotta. Il token deve contenere il claim `NameIdentifier` con l'id stabile dell'utente, da aggiungere quando lo emetti:

```csharp
await jwt.CreateTokenAsync(userName, [new Claim(ClaimTypes.NameIdentifier, userId)]);
```

Senza il claim, una richiesta con la chiave risponde 500.
<!--#if (UseSample) -->

È attiva sulle scritture dei prodotti.
<!--#else -->

Si attiva su un endpoint o un gruppo con `WithEngineIdempotency()`.
<!--#endif -->
<!--#if (UseRedis) -->

Le chiavi stanno su Redis e sono condivise tra le istanze. Se Redis non risponde, la richiesta con la chiave riceve 503 e non viene eseguita.
<!--#else -->

Le chiavi stanno in memoria: valgono per una sola istanza e si perdono al riavvio.
<!--#endif -->
<!--#endif -->
<!--#if (UseRedis) -->

## Cache

`Endpoints/CacheEndpoints.cs` mostra le due cache: `GET /api/v1/cache/data` usa `HybridCache` (memoria, poi Redis), `GET /api/v1/cache/output` memorizza l'intera risposta con l'output caching. Entrambe scadono dopo 30 secondi.
<!--#endif -->

<!--#if (UseRepository) -->
## Repository e unit of work

`IUnitOfWork` è registrata per `ApplicationDbContext`. Il repository non salva mai: dopo le modifiche chiama `SaveChangesAsync` della unit of work.

Il template usa `NoTracking`: un'entità letta senza tracking va passata a `Update` del repository prima di salvare, altrimenti la modifica si perde senza errori. Per una transazione usa `ExecuteInTransactionAsync`, con letture e modifiche dentro l'operazione: `BeginTransactionAsync` non è compatibile con `EnableRetryOnFailure`, attivo nel template.
<!--#if (UseSample) -->

`IRepository<Product, int>` è registrato con gli ordinamenti `name` (predefinito) e `price`. Non controlla permessi né proprietà dei record: vanno aggiunti negli endpoint che lo usano. Gli endpoint di `Product` restano sul `DbContext`.
<!--#endif -->

Per un'altra entità, registrala in `Extensions/PersistenceExtensions.cs` con `AddPersistence`.

<!--#endif -->
## Migrazioni del database

```shell
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Nome> -p MinimalApi.Template.DataAccessLayer -s MinimalApi.Template.Api
dotnet ef database update -p MinimalApi.Template.DataAccessLayer -s MinimalApi.Template.Api
```

## Test

```shell
dotnet test
```
<!--#if (UseSample) -->

Il test del CRUD richiede un SQL Server, altrimenti viene saltato. Crea un database temporaneo e poi lo elimina:

```shell
# PowerShell
$env:TEST_SQL_CONNECTION = "Data Source=localhost;Integrated Security=True;TrustServerCertificate=True"
dotnet test
```
<!--#endif -->
<!--#if (UseDocker) -->

## Container

Crea un file `.env` (ignorato da Git) con una password robusta, poi avvia lo stack:

```shell
echo "SA_PASSWORD=<password robusta>" > .env
docker compose up --build
```

L'API è disponibile su `http://localhost:8080`. Il file compose serve allo sviluppo locale.
<!--#endif -->

## Sorgenti dei pacchetti

I pacchetti `TinyAppEngine` arrivano da un feed privato HTTP dichiarato in `NuGet.config`. La macchina che compila deve poterlo raggiungere.
