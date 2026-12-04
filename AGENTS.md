# Xtramile Weather - agent instructions

## Architecture

- Onion architecture, one project per layer: `Domain <- Application <- Infrastructure <- API`.
- **Domain**: entities, value objects, domain rules. No framework packages.
- **Application**: CQRS requests, handlers, DTOs, validators, ports (interfaces). Never reference
  EF Core, ASP.NET, or Infrastructure.
- **Infrastructure**: EF Core/SQLite, repositories, seed data, migrations, the OpenWeather HTTP
  adapter, and the stub adapter.
- **API**: thin controllers, DI composition, ProblemDetails. No business logic.

## CQRS

- One request type per file. Queries are read-only; commands mutate.
- Every handler is `sealed`, accepts `CancellationToken ct`, and returns a DTO, never an entity.
- Pipeline: `ValidationBehavior` runs before the handler.
- All EF read queries use `.AsNoTracking()` inside the repository implementation.
- Commands add or mutate through a repository and call `IUnitOfWork.SaveChangesAsync` exactly
  once.
- Validation failures throw `ValidationException`; domain invariants throw `DomainException`;
  missing catalog rows throw `NotFoundException`; upstream failures throw
  `UpstreamServiceException`.

## Conventions

- Namespaces mirror folders: `Xtramile.<Layer>.<Feature>.<Kind>`.
- Requests: `<Verb><Noun>Query` / `<Verb><Noun>Command`; handlers: `<Request>Handler`; DTOs:
  `<Noun>Dto` / `<Noun>Response`.
- Private fields are `_camelCase`; async methods end with `Async`; `CancellationToken ct` is the
  last parameter.
- Never expose EF entities from the API. Never accept database ids in request bodies.
- Time comes from `TimeProvider`, never `DateTimeOffset.UtcNow` directly.

## Tests

- Every automated test must run offline. Never call OpenWeatherMap from a test.
- Domain and validator tests use plain MSTest.
- Query handler tests mock ports with NSubstitute.
- Command handler tests use the real SQLite in-memory fixture and assert persisted state.
- API tests use `WebApplicationFactory<Program>` with `IWeatherService` replaced by a fake.
- Test names: `Method_Scenario_ExpectedResult`.

## Commands

```powershell
dotnet tool restore
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Xtramile.API
dotnet ef migrations add <Name> --project src/Xtramile.Infrastructure --startup-project src/Xtramile.API --output-dir Persistence/Migrations
```

## Do not

- Do not edit generated migrations by hand; use `dotnet ef`.
- Do not add Docker, CI, or a frontend without being asked.
- Do not add a package without checking its license first (MediatR 13+ and FluentAssertions 8+
  are not acceptable here).
