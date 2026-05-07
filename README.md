# WebApi

Production-grade ASP.NET Core 8 Web API scaffold organised around **Clean Architecture**, designed for enterprise teams.

> Replace the `WebApi.*` project names with `<YourCompany>.<YourProduct>.*` (e.g. `Acme.Billing.Api`) when you adopt this template.

---

## Solution layout

```
.
├── .editorconfig                 # Solution-wide style + analyzer rules
├── .gitattributes
├── .gitignore
├── Directory.Build.props         # MSBuild settings applied to every project
├── Directory.Packages.props      # Central NuGet version management
├── global.json                   # Pinned .NET SDK version
├── nuget.config                  # NuGet feed configuration
├── WebApi.sln
├── README.md
├── docs/
│   ├── architecture.md
│   └── adr/                      # Architecture Decision Records
├── docker/
│   └── Dockerfile
├── docker-compose.yml
├── build/
│   └── scripts/                  # CI helper scripts
├── .github/
│   └── workflows/
│       └── ci.yml                # Build + test workflow
├── src/
│   ├── WebApi.Domain/            # Enterprise rules: entities, value objects, domain events
│   ├── WebApi.Application/       # Use cases (CQRS commands/queries), validation, behaviours
│   ├── WebApi.Infrastructure/    # EF Core, external services, identity
│   └── WebApi.Api/               # ASP.NET Core host, controllers, middleware, OpenAPI
└── tests/
    ├── Directory.Build.props     # Test-specific build overrides
    ├── WebApi.Domain.UnitTests/
    ├── WebApi.Application.UnitTests/
    └── WebApi.Api.IntegrationTests/
```

### Dependency direction

```
       ┌──────────────────────────────┐
       │           WebApi.Api         │  (presentation)
       └──────────────┬───────────────┘
                      │
        ┌─────────────┴─────────────┐
        ▼                           ▼
┌──────────────────┐      ┌──────────────────────┐
│ WebApi.Application│◄────│ WebApi.Infrastructure│
└────────┬─────────┘      └──────────┬───────────┘
         │                           │
         └────────────┬──────────────┘
                      ▼
              ┌───────────────┐
              │ WebApi.Domain │  (no outward references)
              └───────────────┘
```

The **Domain** layer has no dependencies. **Application** depends only on Domain. **Infrastructure** depends on Application + Domain. **Api** depends on Application + Infrastructure (composition root).

---

## Tech stack

| Concern              | Library                                                          |
| -------------------- | ---------------------------------------------------------------- |
| Framework            | ASP.NET Core 8                                                   |
| Persistence          | Entity Framework Core 8 (in-memory by default)                   |
| Mediator / CQRS      | MediatR                                                          |
| Validation           | FluentValidation                                                 |
| Mapping              | Hand-written extension methods (no AutoMapper dependency)        |
| Logging              | Serilog (Console + rolling file sinks)                           |
| API versioning       | Asp.Versioning                                                   |
| OpenAPI              | Swashbuckle.AspNetCore                                           |
| Health checks        | Microsoft.Extensions.Diagnostics.HealthChecks (+ EF Core)        |
| Testing              | xUnit + FluentAssertions + Moq + Microsoft.AspNetCore.Mvc.Testing |
| Code quality         | StyleCop, Microsoft.CodeAnalysis.NetAnalyzers, .editorconfig     |

---

## Getting started

### Prerequisites

- .NET 8 SDK (pinned via `global.json`)
- Docker (optional, for the bundled Dockerfile)

### Build & test

```bash
dotnet restore
dotnet build --no-restore
dotnet test --no-build
```

### Run the API

```bash
dotnet run --project src/WebApi.Api
```

Endpoints:
- `GET    /api/v1/products`           - paginated list
- `GET    /api/v1/products/{id}`      - by id
- `POST   /api/v1/products`           - create
- `GET    /health`                    - liveness/readiness
- `GET    /swagger`                   - OpenAPI UI (Development only)

The dev environment seeds an in-memory database with a couple of sample products on startup.

### Docker

```bash
docker build -f docker/Dockerfile -t webapi:local .
docker run --rm -p 8080:8080 webapi:local
```

---

## Project-by-project tour

### `src/WebApi.Domain`

```
Common/         Entity<TId>, ValueObject, IDomainEvent, IAggregateRoot
Entities/       Aggregate roots (e.g. Product)
Enums/          Domain enums
Events/         Domain event records
Exceptions/     DomainException
ValueObjects/   Money and other value types
```

### `src/WebApi.Application`

```
Common/
  Behaviours/   MediatR pipeline behaviours (Logging, Validation)
  Exceptions/   NotFoundException, ValidationException
  Interfaces/   IApplicationDbContext, IDateTimeProvider, ICurrentUserService
  Mappings/     Hand-rolled DTO mappings
  Models/       PaginatedList<T>
Features/
  Products/
    Commands/CreateProduct/   Command + handler + validator
    Queries/GetProductById/   Query + handler
    Queries/GetProducts/      Query + handler
    Dtos/                     Read-side DTOs
DependencyInjection.cs        AddApplication() composition extension
```

### `src/WebApi.Infrastructure`

```
Persistence/
  Configurations/    IEntityTypeConfiguration<T> mappings
  ApplicationDbContext.cs
  DatabaseSeeder.cs
Identity/            (placeholder)
Services/            Concrete IDateTimeProvider, etc.
DependencyInjection.cs        AddInfrastructure() composition extension
```

### `src/WebApi.Api`

```
Configurations/      Strongly-typed options classes
Controllers/
  V1/                Versioned controllers (URL segment v{version:apiVersion})
  ApiControllerBase.cs
Extensions/          Service-registration helpers
Filters/             MVC filters
Middleware/          ExceptionHandlingMiddleware (RFC 7807 ProblemDetails)
appsettings.json
appsettings.Development.json
Program.cs           Composition root + pipeline
```

---

## Conventions

- **Central Package Management** — every NuGet version lives in `Directory.Packages.props`; project files reference packages by name only.
- **Nullable reference types** are enabled solution-wide.
- **`TreatWarningsAsErrors`** is on for `src/`, relaxed for `tests/` (see `tests/Directory.Build.props`).
- **`LoggerMessage` source generators** are used for hot-path logging.
- **CQRS via MediatR** — every controller action maps to a single command/query.
- **Aggregates raise domain events** through `Entity<TId>.RaiseDomainEvent`; a real implementation should dispatch them in a `SaveChangesInterceptor`.
- **API versioning** uses URL segment (`/api/v1/...`).
- **Errors** are returned as `application/problem+json` (RFC 7807).

---

## Swap the in-memory database for a real one

1. Replace `UseInMemoryDatabase` in `WebApi.Infrastructure/DependencyInjection.cs` with `UseSqlServer` / `UseNpgsql` / `UseSqlite`.
2. Set `ConnectionStrings:Default` in `appsettings.json` (or via env var `ConnectionStrings__Default`).
3. Add the appropriate EF Core provider package to `Directory.Packages.props` and reference it from the Infrastructure project.
4. Add migrations with `dotnet ef migrations add Initial --project src/WebApi.Infrastructure --startup-project src/WebApi.Api`.

---

## License

Provided as-is for internal use as a starting template.
