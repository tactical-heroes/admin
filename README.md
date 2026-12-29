# Tactical Heroes Admin

Administrative web application for Tactical Heroes.

## Stack

- .NET 10
- ASP.NET Core
- Blazor Web App with Interactive Auto render mode
- MudBlazor
- YARP
- Kiota
- Docker
- Helm
- GitHub Actions

## Local Development

Restore packages:

```bash
dotnet restore TacticalHeroes.Admin.slnx
```

Build the solution:

```bash
dotnet build TacticalHeroes.Admin.slnx --configuration Release
```

Run tests:

```bash
dotnet test TacticalHeroes.Admin.slnx --configuration Release
```

Apply the [Admin migrations](#data-protection-keys), then run the application:

```bash
dotnet run --project src/TacticalHeroes.Admin/TacticalHeroes.Admin.csproj --launch-profile https
```

Local UI and login use `https://localhost:5173` with the dev API. Register
this origin's `/oauth/callback` and `/oauth/logout-callback` in the API client.

## Repository Layout

- `src/TacticalHeroes.Admin/` - ASP.NET Core host and same-origin YARP gateway.
- `src/TacticalHeroes.Admin.Client/` - Interactive Auto application shell, routing, layouts, and module composition.
- `src/Modules/` - module RCL projects: Identity for accounts and access, Compendium for game content, and FileManager for files and folders.
- `src/TacticalHeroes.Admin.Api/` - generated Kiota client and shared API transport primitives.
- `src/TacticalHeroes.Admin.Shared/` - reusable presentation primitives without domain dependencies.
- `tests/` - module component, API unit, shared component, and architecture tests.
- `openapi/` - pinned Tactical Heroes API contract.
- `deploy/helm/` - Helm deployment values.

## Initialization Notes

### Data Protection keys

The server stores Data Protection keys in `admin.data_protection_keys` in the
existing API database, with migration history in `admin.__ef_migrations_history`.
Set `ConnectionStrings:PostgreSqlConnectionString` in configuration or override
the local default through `ConnectionStrings__PostgreSqlConnectionString`.
Development and production use separate databases.

Local defaults target `tactical-heroes` on `localhost:5432`; override the
connection string for other credentials.

Local development requires PostgreSQL and the Admin migrations. The core migrator
generates and applies migrations using `appsettings.Migrator.json`:

```bash
dotnet build tools/TacticalHeroes.Admin.Ef.Migrator
cd tools/TacticalHeroes.Admin.Ef.Migrator/bin/Debug/net10.0
dotnet TacticalHeroes.Admin.Ef.Migrator.dll
```

Review and commit generated migrations. Deployment runs the migration Job before
the application. The first switch to database keys may require signing in again;
subsequent pod replacements reuse the saved keys.

### Application composition

The ASP.NET Core host renders one application on the server, serves the
WebAssembly client, and proxies browser API requests through YARP. UI modules
are Razor Class Libraries registered explicitly by the client shell; they are
not separate SPAs or deployments. The shell and each module expose route
contracts with route templates and typed URL builders; components do not own
raw internal route strings. Kiota client code is generated from
`openapi/tactical-heroes.json` into the API project's intermediate output during
the build and is not committed to the repository.

The pinned contract combines the development API's `identity-v1`, `compendium-v1`
and `file-manager-v1` documents under `/openapi/`. For the two multipart file
creation endpoints, keep the form fields in a single object schema. Kiota 1.34.1
generates an incompatible request body for the API's equivalent per-field
`allOf` schemas. Keep the binary `application/octet-stream` response for
`DownloadFile` so the client requests file content. The development document
currently omits the response body for this endpoint.

Users support multiple roles and permission matrices. UI visibility follows
permissions; the API enforces access independently. Apply the API's
`RemoveNonPermissionClaims` migration (deletes non-permission claims) before
deploying this frontend, then sign in again.

Successful API responses with `X-Session-Refresh-Required: true` trigger a session
refresh and reload the current page, preserving its query string and fragment.
Authenticated clients also refresh after API `401` responses. HTML page loads,
including F5, validate the access token through OIDC userinfo before rendering.
Page requests are identified by Blazor endpoint metadata, without URL prefix checks.
Revoked access tokens trigger a refresh that updates the session cookie and UI
claims. API and OIDC protocol requests do not perform this additional check.
There is no background polling. The API must preserve refresh tokens for normal
permission changes; blocked users and revoked sessions must still fail refresh.

The client shell and module RCLs follow Feature-Sliced Design. Each `Pages` slice
owns its route, form models, validators, and API adapters. Create and update flows
use separate page slices; reusable domain controls belong in `Entities`.
List filters, page numbers, and sorting are query-string state, so list views can be
bookmarked and restored. Repeated `sort` parameters preserve sort priority, for example
`?sort=name&sort=-id`. Fields use camelCase; a leading `-` means descending and no prefix means ascending.
Legacy `Field:asc` / `Field:desc` links remain supported. API requests still use
`field:asc` / `field:desc`. Click column headings to cycle ascending, descending,
and no sorting; Ctrl/Command + click adds columns in selection order, and Alt + click
removes a criterion. Lists use MudDataGrid with server-side ordering and the shared
page-size selector and numbered pagination. Sorting changes
reset the page while retaining filters and page size. The status display name column
is not sortable until the API supports translating its projection to SQL.
Razor markup, component code, and isolated styles are kept in `.razor`,
`.razor.cs`, and `.razor.css` files respectively. Architecture tests enforce
the allowed FSD folders, dependency direction, module isolation, typed route
state, and Razor file conventions.

### Observability

The server host uses `PANiXiDA.Core.Observability` to export .NET runtime and HTTP
metrics, application logs, and distributed traces over OTLP. The same NuGet package
is referenced by the WebAssembly client with its browser extension. Helm values
send telemetry to the platform collector and set separate service names for development and production:
`tactical-heroes-admin-development` and `tactical-heroes-admin-production`.

Core's `AddAspNetCoreInstrumentation()` already subscribes to the built-in .NET 10
Blazor meters; the admin does not need to register them again:

- `Microsoft.AspNetCore.Components`: navigation and event-handler duration.
- `Microsoft.AspNetCore.Components.Lifecycle`: parameter updates and render batches.
- `Microsoft.AspNetCore.Components.Server.Circuits`: active circuits in memory,
  connected circuits, and circuit lifetime. A circuit represents a browser tab,
  not a unique user. These measurements cover server execution, not browser WASM.

YARP participates in tracing alongside ASP.NET Core and HTTP client instrumentation.
Proxied API requests retain the trace ID and upstream sampling decision while
receiving a child span context, so the admin and API spans belong to one trace.

For local collection, set `OTEL_SERVICE_NAME=tactical-heroes-admin-local` and
`OTEL_EXPORTER_OTLP_ENDPOINT` to an accessible collector (the SDK default is
`http://localhost:4317`). No collector credentials belong in source control.

After deployment, select the admin service in Application Telemetry and inspect
runtime memory, GC, JIT, and HTTP metrics. Blazor circuit and component metrics
are exported separately and need matching Grafana queries/panels. Compare a
warmed-up process with connected and disconnected circuits when investigating
memory; process memory growth is not a per-user allocation measurement.

### WebAssembly telemetry through the BFF

The host and WASM client use the `PANiXiDA.Core.Observability` SDK, pinned in
`global.json`. The client calls `builder.AddObservability()` before `Build()` and
`host.UseObservability()` afterwards.

The host enables the Core relay with `BrowserTelemetry:Enabled=true` and maps it
with `app.MapBrowserTelemetry()`. `AuthorizationPolicy` selects the admin policy.

Client `wwwroot/appsettings.json` sets `OTEL_EXPORTER_OTLP_ENDPOINT` to `/telemetry`.
Blazor/HTTP traces, metrics, and `ILogger` records reach the Collector through the
BFF after sign-in. Removing the endpoint disables export. Telemetry does not renew
the session, and browser credentials are not forwarded to the Collector.

Host settings `BrowserTelemetry:CollectorEndpoint` and `BrowserTelemetry:ServiceName`
select the frontend receiver (port 4319) and service identity. Keep request limits
aligned: client `OpenTelemetry:Otlp:MaxRequestSizeBytes` <= BFF
`BrowserTelemetry:MaxRequestBodySize` <= Collector `observability.frontendTelemetry.maxRequestBodySize`
(default 1 MiB). The BFF permits up to 120 requests per minute per user.
