# CONTRIBUTING.md

## Overview
This repository follows a clean, layered architecture optimized for ASP.NET Core 8 and Razor Pages (prefer Razor Pages when the workspace contains a Razor Pages project). The goal is predictable structure, testability, and minimal coupling between layers.

## Project Structure
Follow this layout for new features and projects:

- `src/Domain` — Entities, value objects, domain exceptions, repository interfaces. No framework dependencies.
- `src/Application` — Use cases, DTOs, interfaces for services/repositories, validation, mapping profiles. Pure C# with only abstractions.
- `src/Infrastructure` — EF Core DbContext, repository implementations, external integrations (email, file storage). Depends on Application and Domain.
- `src/Web` — Razor Pages project (UI), DI composition root, app settings, static files, page handlers. Depends on Application and Infrastructure.
- `tests/` — Unit and integration tests. Mirror the `src/` structure.

Use feature folders inside each layer when a feature spans many files.

## Razor Pages vs MVC
- Prefer Razor Pages for page-centric workflows (Admin Panels, CRUD pages). Razor Pages keep page code close to markup and reduce ceremony.
- Use MVC controllers only for API endpoints or complex routing scenarios.

## Coding Standards
- Target: .NET 8 and C# 12.
- Use `async`/`await` for I/O-bound operations. Accept `CancellationToken` in public async methods and handlers.
- Avoid static mutable state and global singletons.
- Keep methods short and focused (single responsibility).
- Use constructor injection for dependencies. Register services with appropriate lifetimes:
  - `AddSingleton` only for stateless, thread-safe services.
  - `AddScoped` for request-scoped services (DbContext).
  - `AddTransient` for lightweight, short-lived services.

## Naming Conventions
- Files and classes: `PascalCase`.
- Private fields: `_camelCase` with leading underscore.
- Interfaces: `I` prefix (e.g., `IOrderRepository`).
- DTOs/ViewModels: `PascalCase` with suffix `Dto` or `ViewModel`.

## EF Core and SQL Server
- Keep connection strings in `appsettings.{Environment}.json` and reference via typed options or `IConfiguration`.
- Use migrations for schema changes: `dotnet ef migrations add <Name>` and `dotnet ef database update` in CI only for integration testing.
- Register `DbContext` with `AddDbContext<TContext>(options => options.UseSqlServer(...))` and use pooled contexts (`AddDbContextPool`) only after measuring performance.
- Avoid business logic inside DbContext or entity constructors that require services.

## Security
- Never commit sensitive secrets. Use user secrets for development and environment variables or Azure Key Vault in production.
- Validate and sanitize user input carefully.
- Use ASP.NET Core Identity or a secure authentication/authorization mechanism for the Admin Panel.

## Testing
- Unit tests for Application and Domain layers. Prefer xUnit.
- Integration tests for Infrastructure (EF Core InMemory or SQL Server testing container).
- Maintain test projects under `tests/` naming like `tests.Application.Unit`, `tests.Infrastructure.Integration`.

## Formatting and .editorconfig
- This repository uses an `.editorconfig` (automatically created if missing). Follow these rules:
  - 4 spaces for indentation
  - trim trailing whitespace
  - utf-8 charset
  - insert final newline

## Pull Request Checklist
- Code builds locally and in CI.
- Unit tests pass.
- No secrets in the diff.
- Changes match the project's coding standards.
- Add or update documentation for breaking changes.

## Commit Message Guidelines
- Use imperative, present tense (e.g., "Add order validation").
- Reference issue/ticket when applicable.

## CI / CD
- Build and test in CI for every PR.
- Run EF Core migrations in deployment pipelines with approvals.

## Documentation
- Keep README up to date with setup steps (DB, secrets, migrations).

## Contact
For questions about architecture or conventions, open an issue or reach out in the project communication channel.