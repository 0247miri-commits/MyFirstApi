# MyFirstApi – Online Store REST API

A REST API for a simple online store (users, products, categories and orders), built with **ASP.NET Core on .NET 10**. A few static HTML/JavaScript pages that call the API are served from the `wwwroot` folder.

## Architecture

The solution is divided into layers. Each layer has one responsibility and talks only to the layer below it:

```
MyFirstApi (Controllers)  →  Service  →  Repository  →  Entities
```

| Layer | Project / folder | Responsibility |
|---|---|---|
| **Application (controllers)** | `MyFirstApi/Controllers` | Receives HTTP requests, validates input, calls the service layer and returns HTTP responses |
| **Service** | `Service` | Business logic, and mapping between entities and DTOs |
| **Repository** | `Repository` | Data access with Entity Framework Core |
| **Entities** | `Entities` | Classes that represent the database tables |
| **DTOs** | `Service/DTOs` | The objects the API receives and returns |
| **Tests** | `Store.Tests` | Unit and integration tests |

### Dependency injection

The layers are connected through **dependency injection**. Each layer depends on interfaces (for example `IUserService`, `IUserRepository`), not on concrete classes, and all registrations are in `MyFirstApi/Program.cs`. This keeps the layers loosely coupled and makes them easy to test with mocks.

### Database first and Entity Framework Core

The project was built **database first**: the database was designed first, and the entity classes and `storeDBContext` were generated from it. Data access uses **Entity Framework Core** as the ORM, with SQL Server (LocalDB).

### Async all the way

All the work that waits on I/O, such as database calls, uses `async` and `await`. While a request is waiting for the database, its thread is released to handle other requests instead of sitting idle. This makes the API more **scalable** under load.

### DTOs and AutoMapper

The API never exposes entities directly. It receives and returns **DTOs** (Data Transfer Objects) instead:

- **Separation:** the API's public contract is independent of the database structure, and sensitive fields such as passwords are never returned.
- **No circular references:** entities have navigation properties that point at each other (for example, a user has orders and each order has a user), which creates cycles when serialized to JSON. DTOs contain only the data each response needs, so there are no cycles.

All DTOs are C# **`record`** types, so they are immutable and concise. Mapping between entities and DTOs is done with **AutoMapper** (`Service/Mapping/MappingProfile.cs`).

### Configuration

Configuration is stored in `appsettings.json`, with environment-specific settings in `appsettings.{Environment}.json` (for example `appsettings.Development.json`). ASP.NET Core loads the file that matches the current environment on top of the base file.

### Logging and error handling

Logging uses the **NLog** library (`MyFirstApi/nlog.config`). Log entries are written to a daily file, and errors are also sent by email.

Two custom middlewares are registered in the request pipeline:

- **`ErrorHandlingMiddleware`:** catches every unhandled exception, writes it to the log and returns a `500` response with a standard error body (`ProblemDetails`).
- **`RatingMiddleware`:** records every API request (host, method, path, referer, user agent and time) in the `Rating` table.

## Tests

`Store.Tests` is an **xUnit** project:

- **Service tests** (`Store.Tests/Services`): unit tests that mock the repositories with **Moq**.
- **Repository tests** (`Store.Tests/Repositories`): integration tests against a separate test database, `storeDB_Tests`, which is created at the start of the test run and deleted at the end. The real database is never touched.

## Getting started

**Requirements:** the .NET 10 SDK and SQL Server LocalDB with a `storeDB` database.

```bash
# Build
dotnet build MyFirstApi/MyApiProject.slnx

# Run (http://localhost:5016, https://localhost:7236)
dotnet run --project MyFirstApi/MyApiProject.csproj --launch-profile https

# Run all tests
dotnet test MyFirstApi/MyApiProject.slnx

# Run only the unit tests (no database needed)
dotnet test MyFirstApi/MyApiProject.slnx --filter "Category!=Integration"
```

In the Development environment, Swagger UI is available at `/swagger`.
