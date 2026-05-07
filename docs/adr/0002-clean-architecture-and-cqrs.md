# 2. Clean Architecture with MediatR-based CQRS

Date: 2025-01-01

## Status

Accepted

## Context

We need a layout that scales from a small Web API to a multi-team service without rewrites, keeps business logic isolated from frameworks, and produces a testable surface area.

## Decision

- **Clean Architecture** with four projects: `Domain`, `Application`, `Infrastructure`, `Api`.
- **CQRS with MediatR**: every controller action dispatches a single `IRequest<T>` (command or query). Handlers live in feature folders.
- **FluentValidation** for request validation, run via a MediatR pipeline behaviour.
- **Manual mapping** (extension methods + LINQ projection expressions) instead of AutoMapper, both for performance and to avoid the post-v13 commercial licensing.

## Consequences

- Adding a feature is a deterministic checklist (see `CONTRIBUTING.md`).
- Domain logic is independent of EF Core and ASP.NET Core - we can swap either out without touching `Domain` or `Application`.
- Manual mapping costs more keystrokes but keeps the dependency graph free of mapping libraries.
