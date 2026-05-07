# Contributing

Thanks for taking the time to contribute. Please read these guidelines before opening a PR.

## Branching

- `main`  - protected, always green.
- `feature/<short-name>`  - new functionality.
- `fix/<short-name>`      - bug fixes.
- `chore/<short-name>`    - tooling, refactors, dependency bumps.

## Commit messages

Use [Conventional Commits](https://www.conventionalcommits.org/):

```
feat(products): support price reprice command
fix(api): return 404 instead of 500 when product missing
chore(deps): bump Serilog to 8.0.4
```

## Local checks

Before pushing:

```bash
dotnet format --verify-no-changes
dotnet build --no-restore -warnaserror
dotnet test --no-build
```

CI runs the same commands; failing locally now is faster than failing in CI.

## Adding a new feature (CQRS)

1. Add the use case under `src/WebApi.Application/Features/<Aggregate>/{Commands,Queries}/<UseCase>/`:
   - `<UseCase>Command.cs` (or `Query.cs`) - immutable record implementing `IRequest<T>`.
   - `<UseCase>CommandValidator.cs` - FluentValidation rules.
   - `<UseCase>CommandHandler.cs` - `IRequestHandler<TRequest, TResponse>`.
2. If the feature touches the domain, extend the aggregate in `src/WebApi.Domain/`.
3. Persistence changes go in `src/WebApi.Infrastructure/Persistence/Configurations/` plus an EF Core migration.
4. Expose via a controller action under `src/WebApi.Api/Controllers/V<n>/`.
5. Add unit tests for the validator/handler, and an integration test under `tests/WebApi.Api.IntegrationTests/`.

## Adding a new layer or project

1. `dotnet new classlib -n WebApi.<Layer> -o src/WebApi.<Layer>`.
2. `dotnet sln WebApi.sln add src/WebApi.<Layer>/WebApi.<Layer>.csproj`.
3. Wire references following the **inward-only** dependency rule (Domain has zero outgoing references; Application depends only on Domain; Infrastructure on Application+Domain; Api on the rest).
4. Pin every NuGet dependency in `Directory.Packages.props`.

## Code style

`.editorconfig` is the source of truth. The build will fail on style violations because `EnforceCodeStyleInBuild=true` and `TreatWarningsAsErrors=true` are set in `Directory.Build.props`.
