# T-020 — EF Core persistence

## Status
🚧 In Progress

## Goal
Implement the persistence layer for the `Order` aggregate using Entity Framework Core and
PostgreSQL. This includes the `DbContext`, entity configurations, and the implementation of
`IOrderRepository`.

## Context
- T-001 (solution skeleton) and T-002 (Docker Compose) are Done.
- The Domain layer contains `Order` and `OrderItem`.
- The Application layer defines `IOrderRepository`.
- PostgreSQL container is running via `docker compose up -d`.

## Prerequisites
- [x] T-002 is Done (PostgreSQL is running on `localhost:5432`).
- [x] `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore` are installed.

## Implementation steps
1. Create `AppDbContext` in `MiniOrder.Infrastructure/Persistence/`.
2. Create `OrderConfiguration` and `OrderItemConfiguration` (Fluent API) in the same folder.
3. Implement `OrderRepository` in `MiniOrder.Infrastructure/Persistence/Repositories/`.
4. Add connection string to `MiniOrder.API/appsettings.json` and `appsettings.Development.json`.
5. Register `AppDbContext` and `IOrderRepository` in `Infrastructure/DependencyInjection.cs`.
6. Apply the DI extension in `Program.cs`.
7. Generate the initial migration (`dotnet ef migrations add InitialCreate`).
8. Apply the migration automatically on startup (only in Development).

## Acceptance criteria
- [ ] `dotnet build` succeeds.
- [ ] `dotnet ef migrations add InitialCreate` succeeds.
- [ ] The API starts up and applies the migration without errors.
- [ ] `psql` shows the `Orders` and `OrderItems` tables.

## Architectural decisions
- **Why Fluent API and not Data Annotations?** Fluent API keeps the Domain layer clean (no
  EF Core attributes on Domain entities). It also provides more control.
- **Why apply migrations on startup?** For local development convenience. In production,
  migrations should be applied via a separate deployment step.
- **Why use `Guid` for primary keys?** It allows generating IDs on the client side before
  hitting the database, which is useful for distributed systems.

## Outcome
- `AppDbContext` and entity configurations implemented.
- `OrderRepository` implemented with EF Core.
- Connection string configured for PostgreSQL on port 5435 (to avoid conflicts with local PostgreSQL).
- DI registered in `Infrastructure/DependencyInjection.cs` and `Program.cs`.
- Initial migration `20261208163723_InitialCreate` applied successfully.
- Tables `Orders`, `OrderItems`, and `__EFMigrationsHistory` created and verified via `psql`.