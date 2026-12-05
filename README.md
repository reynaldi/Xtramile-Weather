# Xtramile Weather API

A production-shaped ASP.NET Core Web API and a lightweight React client for browsing countries and
cities, reading current weather for a city, and attaching notes to it. The backend follows Onion
Architecture with CQRS through MediatR, EF Core persistence on SQLite, and an offline test suite;
the client lives in `client/`. Both test suites run offline.

## Architecture

One project per layer, dependencies point inward only:

```
Xtramile.API  ->  Xtramile.Infrastructure  ->  Xtramile.Application  ->  Xtramile.Domain
      |                    |                          |
      +--------------------+--------------------------+
```

| Project | Responsibility |
| --- | --- |
| `Xtramile.Domain` | Entities (`Country`, `City`, `WeatherNote`), value objects (`Temperature`, `RelativeHumidity`, `Wind`, `SkyCondition`, `WeatherSnapshot`), and domain rules. No framework packages. |
| `Xtramile.Application` | MediatR queries/commands, handlers, DTOs, FluentValidation validators, `ValidationBehavior`, and ports (`ICountryRepository`, `ICityRepository`, `IWeatherNoteRepository`, `IUnitOfWork`, `IWeatherService`). No EF Core, ASP.NET, or Infrastructure references. |
| `Xtramile.Infrastructure` | `AppDbContext`, EF Core configurations and migrations, catalog seed, repository implementations, OpenWeather HTTP adapter, deterministic stub adapter, DI registration. |
| `Xtramile.API` | Thin controllers, ProblemDetails exception handling, DI composition, OpenAPI/Scalar. No business logic. |
| `Xtramile.Tests` | Domain, handler, validator, persistence, architecture, and API integration tests. |
| `client/` | React + TypeScript + Vite client: TanStack Query, hand-written CSS with design tokens, Vitest tests. Talks to the API through a development proxy. |

Read the design decisions in [`docs/adr`](docs/adr) and the vocabulary in [`GLOSSARY.md`](GLOSSARY.md).

### CQRS flow

- `GET` endpoints dispatch a query through `IMediator`; handlers read through repositories with
  `.AsNoTracking()` and return DTOs.
- `POST /api/weather/notes` dispatches a command; the handler resolves the catalog city, creates
  the `WeatherNote` through its factory (trimming and length rules), adds it through the
  repository, and calls `IUnitOfWork.SaveChangesAsync` once.
- FluentValidation runs in a MediatR pipeline behavior before every handler.
- Exceptions are translated to RFC 9457 ProblemDetails: validation 400, domain/ambiguous 400,
  missing 404, upstream 502, timeout 504, unexpected 500.

### Weather data flow

1. Resolve `cityName` + optional `countryCode` against the catalog (`AsNoTracking`).
2. `IWeatherService` returns a raw imperial `WeatherReading` (`units=imperial`).
3. The handler builds the domain `WeatherSnapshot`: `Temperature.FromFahrenheit`,
   `DewPoint.Calculate` (Magnus formula), `Wind.FromMph`, `RelativeHumidity`, `SkyCondition`.
4. The response exposes both Fahrenheit and Celsius.

OpenWeatherMap 2.5 does not return dew point, so it is derived from temperature and relative
humidity; see [ADR 0003](docs/adr/0003-computed-dew-point.md).

## Requirements

- .NET SDK 11.0.100 or later
- Node.js 20.19 or later for the client in `client/`
- No external database server; SQLite is embedded
- A key is only needed for the real OpenWeatherMap provider; the deterministic stub needs none

## Setup

```powershell
dotnet tool restore
dotnet restore
dotnet build
dotnet test

cd client
npm install
cd ..
```

## Run

The application has two processes: the API and the Vite dev server. Run them in two terminals
from the repository root.

### 1. Start the API

```powershell
dotnet run --project src/Xtramile.API --launch-profile http
```

The API listens on `http://localhost:5106`.

- Scalar API reference: `http://localhost:5106/scalar/v1`
- OpenAPI document: `http://localhost:5106/openapi/v1.json`
- Seed check: `GET http://localhost:5106/api/countries` (16 countries)

### 2. Start the frontend

In a second terminal:

```powershell
cd client
npm install   # first run only
npm run dev
```

Open <http://localhost:5173>. Selecting a country, then a city, loads the weather; the note form
saves against the selected city.

The dev server proxies `/api` to `http://localhost:5106`, so the browser only talks to port 5173
and the API needs no CORS policy. If the API runs on another port, change the proxy target in
`client/vite.config.ts` or set `VITE_API_BASE_URL` in `client/.env.local`.

Production build:

```powershell
cd client
npm run build    # emits client/dist/
npm run preview  # serves the built files locally
```

Full client documentation — scripts, configuration, architecture, and design decisions — is in
[`client/README.md`](client/README.md).

### If something does not work

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| Page says "Cannot reach the API…" | The API is not running or is on another port | Start step 1; confirm `http://localhost:5106/api/countries` responds in a browser |
| `npm run dev` fails on a fresh clone | Dependencies are not installed | `cd client; npm install` |
| `Port 5173 is in use` | Another dev server is running | Stop it, or run `npm run dev -- --port 5174` |
| Weather returns 502/504 | `Weather:Provider` is `OpenWeather` without a working key | Set a key (below) or switch to the stub with `$env:Weather__Provider = "Stub"` |
| Theme choice seems stuck | The toggle remembers your choice | Use the sun/moon button; the value is stored in `localStorage` |

`Weather:Provider` selects the weather source. When unset it defaults to `OpenWeather`; set it to
`Stub` for deterministic, offline per-city values. The SQLite database (`xtramile.db`) is created
and migrated on startup in Development only.

### Use the real OpenWeatherMap API

```powershell
dotnet user-secrets set "Weather:Provider" "OpenWeather" --project src/Xtramile.API
dotnet user-secrets set "OpenWeather:ApiKey" "<your-key>" --project src/Xtramile.API
```

Environment variables work too:

```powershell
$env:Weather__Provider = "OpenWeather"
$env:OpenWeather__ApiKey = "<your-key>"
```

`OpenWeather:BaseUrl` and `OpenWeather:TimeoutSeconds` are configured in `appsettings.json`.
Outside Development and Testing, the API refuses to start when `OpenWeather` is selected without
a key.

## API

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/countries` | All catalog countries, ordered by name. |
| GET | `/api/countries/{countryCode}/cities` | Cities of one country. Unknown code returns 404. |
| GET | `/api/weather/{cityName}?countryCode=ID` | Current weather. `countryCode` is optional but required to disambiguate duplicate names. |
| POST | `/api/weather/notes` | Create a note for a city. Returns 201 + the note + `Location`. |
| GET | `/api/weather/notes/{id}` | One note by id. |
| GET | `/api/weather/notes?cityName=Jakarta&countryCode=ID` | Notes for a city, newest first. |

### Weather response

```json
{
  "location": { "city": "Jakarta", "country": "Indonesia", "countryCode": "ID" },
  "observedAtUtc": "2026-12-04T07:00:00+00:00",
  "sky": { "condition": "Clouds", "description": "scattered clouds", "icon": "03d" },
  "temperature": { "celsius": 30.0, "fahrenheit": 86.0 },
  "feelsLike": { "celsius": 33.0, "fahrenheit": 91.4 },
  "dewPoint": { "celsius": 23.9, "fahrenheit": 75.0 },
  "humidityPercent": 70,
  "wind": { "speedKph": 13.0, "directionDegrees": 120, "directionCompass": "ESE" },
  "visibilityMeters": 10000,
  "pressureHpa": 1008
}
```

### Create a note

```http
POST /api/weather/notes
Content-Type: application/json

{
  "countryCode": "ID",
  "cityName": "Jakarta",
  "content": "Great weather for a walk."
}
```

```json
{
  "id": "f0c9f0f8-2f6b-4c04-9d4c-4d0f8a0f8f11",
  "cityName": "Jakarta",
  "countryCode": "ID",
  "countryName": "Indonesia",
  "content": "Great weather for a walk.",
  "createdAtUtc": "2026-12-04T07:00:00+00:00"
}
```

Notes are global because the assignment has no user/authentication concept. `content` is trimmed
and limited to 1000 characters.

## EF Core configuration and state management

- Provider: SQLite. Connection string `Default` in `appsettings.json`.
- `AppDbContext` implements `IUnitOfWork`; repositories share the same scoped context.
- Configurations live in `Persistence/Configurations`; no attributes on domain entities.
- Catalog data is seeded with `HasData` from `CatalogSeed` (16 countries, 76 cities), so
  `Migrate()` always produces the same catalog. Every country has at least one city.
- `Cities` has a restrictive FK to `Countries`; `WeatherNotes` has a restrictive FK to `Cities`
  and an index on `(CityId, CreatedAtUtc)`.
- All repository reads use `.AsNoTracking()`; only the newly created note is tracked.
- `CreatedAtUtc` is stored as UTC `DateTime`; the API exposes it as `DateTimeOffset`.

Migrations:

```powershell
dotnet ef migrations add <Name> --project src/Xtramile.Infrastructure --startup-project src/Xtramile.API --output-dir Persistence/Migrations
dotnet ef database update --project src/Xtramile.Infrastructure --startup-project src/Xtramile.API
```

Migrations run automatically only in Development. Outside Development, apply them explicitly (the
`database update` command above, or a deployment step) before starting the API.

Do not edit generated migrations by hand.

## Testing

The suite runs fully offline and never calls OpenWeatherMap.

```powershell
dotnet test
```

73 backend tests cover:

- **Domain**: Fahrenheit/Celsius edge cases (freezing, boiling, −40°, absolute zero), dew point at
  0%/100% humidity and negative temperatures, wind conversion and 16-point compass, note
  invariants.
- **CQRS handlers**: query handlers with NSubstitute mocks; command handlers against real SQLite
  in memory, asserting persisted rows and FK enforcement.
- **Validation**: every FluentValidation rule and the MediatR `ValidationBehavior`.
- **API integration**: `WebApplicationFactory<Program>` with `IWeatherService` and `DbContext`
  replaced, covering the seeded catalog, every required weather field in both units, note
  create/read/list, 400/404/502/504 ProblemDetails.
- **Architecture**: Domain stays framework-free; Application never references EF Core, ASP.NET,
  or Infrastructure; API does not reference EF Core directly.

The client adds 20 offline tests (Vitest + Testing Library):

```powershell
cd client
npm test
```

They cover unit formatting edge cases (freezing, boiling, negative and negative-zero values), the
ProblemDetails-to-copy mapping, note form trimming and disabled state, the country/city cascade,
and every required weather metric in both units.

## Developer tooling

- `Xtramile.slnx` solution with all five projects.
- Central package management (`Directory.Packages.props`) and shared build settings
  (`Directory.Build.props`).
- `.editorconfig`, `.http` request collection, Scalar/OpenAPI.
- Local `dotnet-ef` tool manifest (`.config/dotnet-tools.json`).
- Client: Vite, strict TypeScript, ESLint 10 flat config, Prettier, Vitest, a dev proxy, and
  `client/.gitignore`.
- No Docker or CI by design; both can be added without changing the application.

## AI assistant configuration

- [`AGENTS.md`](AGENTS.md) is the canonical project instruction file: layer boundaries, CQRS
  conventions, frontend rules, naming, test rules, and commands.
- [`CLAUDE.md`](CLAUDE.md) imports `AGENTS.md` with `@AGENTS.md`, so Claude Code and other agents
  see the same rules without duplicated prose.

## Frontend

The client in [`client/`](client/README.md) implements the assignment's UI workflow:

1. Load countries into the country dropdown.
2. Selecting a country loads its cities into the city dropdown.
3. Selecting a city queries the weather and renders location, UTC/local time, sky, both
   temperatures, feels-like, dew point, humidity, wind (speed and compass), visibility, and
   pressure.
4. A note form dispatches the POST command and shows inline feedback; the city's notes are
   re-read from the API after a successful save.

Design in brief: React 19 + TypeScript + Vite, TanStack Query for server state, hand-written CSS
with a token layer and `data-theme`/`data-sky` attributes, no UI kit, no web fonts, and no
third-party requests. The selection is mirrored into `?country=&city=` so reloads and shared links
work without a router. Development uses a Vite proxy instead of a CORS policy, so the API remains
single-origin. See `client/README.md` for the full rationale and the contrast measurements.

## Design notes

- **Strict Onion data access** — repositories + `IUnitOfWork`, no `DbSet` in Application
  ([ADR 0001](docs/adr/0001-strict-onion-data-access.md)).
- **MediatR 12.5.0** — last Apache-2.0 release; 13+ is RPL-1.5 or commercial
  ([ADR 0002](docs/adr/0002-mediatr-12-5.md)).
- **Computed dew point** — avoids the separate One Call subscription and geocoding call
  ([ADR 0003](docs/adr/0003-computed-dew-point.md)).
- **SQLite over EF InMemory** — real FKs, indexes, and migrations in tests.
- **No auth/rate limiting** — out of scope; notes are global.
- **Frontend talks through a proxy** — keeps the API free of CORS configuration in development.
- **Client styles are token-driven** — one palette, one spacing scale, light/dark from the same
  tokens; sky gradients are accessibility-checked rather than decorative-only.
