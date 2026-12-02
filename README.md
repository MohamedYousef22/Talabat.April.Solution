# Talabat.April.Solution

An e-commerce REST API (Talabat-style store) built with ASP.NET Core, using a clean, layered architecture.

## Features
- Products, brands and categories (with specification pattern for filtering)
- Customer basket stored in Redis
- User accounts with ASP.NET Core Identity and JWT authentication
- Orders (order aggregate)
- Payments with Stripe
- Global exception-handling middleware and consistent error responses
- Swagger / OpenAPI docs
- Database migrations and data seeding on startup

## Tech stack
- C# / .NET 6, ASP.NET Core Web API
- Entity Framework Core 6 + SQL Server (separate store and identity databases)
- Redis (StackExchange.Redis)
- ASP.NET Core Identity + JWT Bearer
- AutoMapper, Swashbuckle (Swagger), Stripe

## Solution structure
```
Talabat.April.Solution.sln
├── Talabat.APIs        # Web API: controllers, DTOs, errors, middleware, extensions
├── Talabat.Core        # Entities, repository/service contracts, specifications, IUnitOfWork
├── Talabat.Repository  # EF Core DbContexts, generic repository, basket repository, UnitOfWork, migrations, seeding
└── Talabat.Services    # Order, Payment, Product and Token services
```

## Getting started
Prerequisites: .NET 6 SDK, SQL Server, a Redis server on localhost.

1. Clone the repo.
2. Configure `Talabat.APIs/appsettings.json` (or user secrets): `DefaultConnection`, `IdentityConnection`, `RedisConnection`, `JWT` and `StripeSettings`. Use your own keys.
3. Run:
   ```
   dotnet run --project Talabat.APIs
   ```
   Migrations and seed data are applied automatically on startup.
4. Open the Swagger UI at the URL printed in the console.

## Status
Work in progress.
