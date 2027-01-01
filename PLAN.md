# MinimalApi.Template 2.0.0: AppEngine, middleware, README e regole Claude

## Situazione attuale

- Il lavoro del 13/12 su `feature/template-2.0` non è committato; 2.0.0 non è mai stata pubblicata (ultima sul feed: 1.0.85).
- .NET è già a 10.0.16, l'ultima patch. I pacchetti TinyAppEngine sono invece fermi alle 1.x, ora sconsigliate.
- Manca il `PackageIcon`.

---

## Passi

0. Salvo questo piano in `PLAN.md` nella radice e committo il lavoro del 13/12 come base (nessun push).
- **Regole Claude (consigliate, solo in questo repository):** lanci tu `/kit:regole`, profilo `standard` con backend, sicurezza estesa e `backend-infra`, come AppEngine; poi riapri la sessione. Non entrano nel pacchetto del template.
1. **Dipendenze:** metapacchetto `TinyAppEngine` 6.0.2 e pacchetti opzionali correnti; ricontrollo .NET, SDK e le altre librerie.
2. **Refactoring:** adotto risultati, errori, validazione, OpenAPI, autenticazione, localizzazione e serializzazione di AppEngine.
3. Sostituisco il codice scritto a mano con `Security`, `HealthChecks`, `Logging.Serilog`, `Caching` e `Caching.Redis`.
4. **Esempio Product:** CRUD e paginazione di `TinyAppEngine.EFCore` sul `DbContext`; via `ProductRepository` e `/paged` manuale.
5. Nuova opzione `--repository` (spenta) per avere `EFCore.Repositories` e `EFCore.UnitOfWork`.
6. **Middleware:** aggiunte e interruttori descritti sotto.
7. **Grafica:** nuova icona `docs/icon.png` (128x128) e nuovo banner, ispirati a quelli di AppEngine; `PackageIcon` nel `.csproj`.
8. Aggiorno test, matrice CI e changelog.
9. **README professionali sul modello di AppEngine** (banner, badge, indice, tabelle dei pacchetti, installazione, avvisi, sicurezza, licenza): `README.md` in italiano e `README.en.md` in inglese, sia nella radice sia nel progetto generato.
10. **Wiki:** nuovo sito di documentazione del template nel repository della wiki (`docs/minimalapi-template/`), impostato come quelli degli altri progetti, con banner professionale. Verifica con `npm run typecheck` e `npm run build`; commit nella wiki solo con la tua conferma.

---

## Middleware

- **Sempre attivi:** header di sicurezza, Correlation ID, status code pages, oltre a quelli già presenti.
- **Attivi, disattivabili da `appsettings.json`:** HSTS (mai in Development), HTTPS redirect, compressione.
- **Spenti, attivabili da `appsettings.json`:** Static Files, Cookie Policy, Session, Antiforgery, Response Caching.
- **Opzioni del template:** `--rate-limit`, `--auth jwt` e la nuova `--idempotency` (store Redis se c'è `--redis`).
- **Ordine:** quello dell'immagine, salvo dove AppEngine impone altro: rate limiter dopo l'autenticazione, idempotenza dopo l'autorizzazione.

---

## Effetti da sapere

- Cambia il formato di alcune risposte: gli errori di validazione diventano `422`.
- Con le regole, come in AppEngine, i passi diventano issue e sub-issue su GitHub e ognuno aspetta il tuo OK.
- Il feed BaGet è HTTP: va usato solo da reti fidate.

---

## Verifica

- Genero ogni variante, anche `--repository` e `--idempotency`: `dotnet build -warnaserror`, `dotnet test`, controllo delle vulnerabilità.
- Controllo che i link dei README funzionino e che le due lingue dicano le stesse cose.
- Ricontrollo i difetti di AppEngine annotati nel changelog e segnalo quelli ancora presenti.
- SQL Server, Docker e Redis reali: se non disponibili in locale, lo dichiaro come non verificato.

Tag `v2.0.0`, push e pubblicazione restano fuori finché non li chiedi.
