# T-001 — Solution skeleton

## Status
✅ Done

## Goal
Create the .NET solution with four projects (Domain, Application, Infrastructure, API)
following Clean Architecture, wire up project references, and install the baseline
NuGet packages needed for the rest of the project.

## Context
- T-000 is Done: repository and docs structure exist.
- No .NET projects exist yet.

## Prerequisites
- [x] T-000 is Done.
- [x] .NET 10 SDK is installed.

## Implementation steps
1. `dotnet new sln -n MiniOrder` (creates `MiniOrder.slnx` on .NET 10).
2. Create four projects:
   - `dotnet new classlib -n MiniOrder.Domain -o src/MiniOrder.Domain`
   - `dotnet new classlib -n MiniOrder.Application -o src/MiniOrder.Application`
   - `dotnet new classlib -n MiniOrder.Infrastructure -o src/MiniOrder.Infrastructure`
   - `dotnet new webapi -n MiniOrder.API -o src/MiniOrder.API --use-minimal-apis`
3. Add all four projects to the solution.
4. Wire references (inward only):
   - Application → Domain
   - Infrastructure → Application
   - API → Infrastructure
5. Install baseline packages (versions pinned to `10.x` for .NET 10 compatibility):
   - Application: MediatR, FluentValidation, Microsoft.Extensions.DependencyInjection.Abstractions
   - Infrastructure: EF Core, Npgsql.EFCore.PostgreSQL, Dapper, StackExchange.Redis,
     RabbitMQ.Client, Microsoft.Extensions.Caching.StackExchangeRedis
   - API: Microsoft.AspNetCore.Authentication.JwtBearer, Swashbuckle.AspNetCore
6. Verify `dotnet build` succeeds.

## Acceptance criteria
- [x] `MiniOrder.slnx` exists and lists all four projects.
- [x] `dotnet build` succeeds with zero errors.
- [x] Project references point inward only (Domain has zero references).
- [x] Baseline packages are installed.

## Architectural decisions
- **Why `.slnx` and not `.sln`?** .NET 10 defaults to the new XML-based solution format.
  It is functionally equivalent and supported by `dotnet build`, `dotnet test`, etc.
- **Why Minimal API for the API project?** It is the modern, low-ceremony approach in
  ASP.NET Core 8+ and aligns with the project's goal of demonstrating current best practices.
- **Why pin `Microsoft.*` packages to 10.x?** .NET 10 is the runtime; the 11.x packages
  target .NET 11 and are incompatible (NU1202). Pinning avoids version conflicts.
- **Why Swashbuckle 10.x?** Swashbuckle 11.x depends on Microsoft.OpenApi 3.x, which
  conflicts with Microsoft.AspNetCore.OpenApi 10.x (which requires OpenApi 2.x).
  Swashbuckle 10.x uses OpenApi 2.x and is compatible.

## Outcome
- Four projects created and referenced correctly.
- All baseline packages installed with .NET 10–compatible versions.
- `dotnet build` succeeds.