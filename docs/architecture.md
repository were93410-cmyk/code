# Architecture

This solution follows **Clean Architecture** (a.k.a. Onion / Hexagonal / Ports & Adapters). The overarching rule is the **Dependency Rule**: source code in an inner layer must not know about anything in an outer layer.

## Layers

### 1. Domain (`WebApi.Domain`)

Enterprise business rules. Pure C# types, no framework or persistence concerns.

- **Entities** are objects with identity and a lifecycle, and may behave as **aggregate roots** (marker `IAggregateRoot`). All state changes go through methods on the aggregate; properties have private setters.
- **Value Objects** are immutable, equality-by-value types (`Money`, `Address`, `Email`, ...).
- **Domain Events** (`IDomainEvent`) are raised by aggregates and dispatched by infrastructure when changes are persisted.
- **Domain Exceptions** signal invariant violations.

### 2. Application (`WebApi.Application`)

Orchestrates use cases. Owns the abstractions needed to fulfil business workflows and depends only on Domain.

- **Commands** mutate state; **Queries** return DTOs. Both are MediatR `IRequest<T>` records.
- **Validators** are FluentValidation classes invoked by the `ValidationBehaviour` pipeline.
- **Behaviours** are MediatR pipeline behaviours (`LoggingBehaviour`, `ValidationBehaviour`).
- **Interfaces** like `IApplicationDbContext`, `IDateTimeProvider`, `ICurrentUserService` are the *ports* implemented by Infrastructure.
- **DTOs** are read models returned to API consumers; they never expose Domain types.

### 3. Infrastructure (`WebApi.Infrastructure`)

Adapters for everything outside the application: databases, message brokers, identity providers, third-party APIs.

- **Persistence** holds the EF Core `ApplicationDbContext`, entity configurations, interceptors, and seeding.
- **Identity** would house ASP.NET Core Identity / OIDC integration (placeholder folder).
- **Services** provides concrete implementations for Application interfaces.

### 4. API (`WebApi.Api`)

The presentation layer and composition root.

- **Controllers** translate HTTP into MediatR requests. They contain no business logic.
- **Middleware** centralises cross-cutting concerns (exception handling -> ProblemDetails).
- **Extensions** keep `Program.cs` slim by grouping registrations.
- **Filters** add per-action behaviour (e.g. authorization, rate limiting).

## CQRS request flow

```
HTTP request
   ↓
Controller (api/v1/products)
   ↓ Mediator.Send(GetProductByIdQuery)
LoggingBehaviour
   ↓
ValidationBehaviour          → throws ValidationException → 400 ProblemDetails
   ↓
GetProductByIdQueryHandler
   ↓ IApplicationDbContext   (EF Core, in-memory or relational)
ProductDto
   ↓
Controller returns Ok(dto)
```

## Why central package management?

`Directory.Packages.props` is the single source of truth for NuGet versions. This:

1. Eliminates drift between projects (e.g. one project on EF Core 8.0.5 and another on 8.0.10).
2. Makes Renovate / Dependabot updates a one-line PR.
3. Forces conscious upgrades — bumping a package automatically affects every consumer.

## Adding a new aggregate

1. Create the entity, value objects, and domain events in `WebApi.Domain/Entities/<Aggregate>/`.
2. Add an `IEntityTypeConfiguration<T>` in `WebApi.Infrastructure/Persistence/Configurations/`.
3. Expose it through `IApplicationDbContext`.
4. Build use cases under `WebApi.Application/Features/<Aggregate>/`.
5. Surface via `WebApi.Api/Controllers/V1/<Aggregate>Controller.cs`.

## Architecture decisions

Material decisions (e.g. choice of database, identity provider, mapping strategy) should be recorded as ADRs under `docs/adr/`. Use the [MADR](https://adr.github.io/madr/) template.
