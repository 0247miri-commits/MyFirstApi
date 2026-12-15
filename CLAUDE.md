# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core Web API (.NET 10) for a simple online store: users, products, categories, orders. Backed by SQL Server (LocalDB) via EF Core, with a few static HTML/JS pages served from `wwwroot`.

## Commands

The solution file lives inside the web project folder: `MyFirstApi/MyApiProject.slnx` (it references the sibling projects with `../`).

```bash
dotnet build MyFirstApi/MyApiProject.slnx
dotnet run --project MyFirstApi/MyApiProject.csproj --launch-profile https   # https://localhost:7236, http://localhost:5016
```

- Swagger UI is enabled only in Development: `/swagger` (OpenAPI doc at `/openapi/v1.json`).
- Static pages: `/RegisterUser/index.html`, `/UpdateUser/update.html`, `/Order/order.html`.
- `MyFirstApi/MyApiProject.http` can be used for manual requests.
- Tests: `dotnet test MyFirstApi/MyApiProject.slnx`. A single xUnit project, `Store.Tests/`, holds tests for every layer, one folder per layer. Service tests (`Services/`) mock the repositories with Moq and use the real `MappingProfile` through `Services/MapperFactory.cs`.
- Repository tests (`Repositories/`, trait `Category=Integration`) run against a separate LocalDB database, `storeDB_Tests`. `DatabaseFixture` creates it from `storeDBContext` at the start of a run and drops it at the end; it refuses any database name not ending in `_Tests`, so the real `storeDB` is never touched. Each test runs in a transaction that `RepositoryTestBase` rolls back. Run only the fast unit tests with `dotnet test MyFirstApi/MyApiProject.slnx --filter "Category!=Integration"`.
- **The test project is protected:** don't change, add or delete anything in `Store.Tests/` unless the user asked for that test change. A `PreToolUse` hook (`.claude/hooks/protect-tests.js`) and an ask rule in `.claude/settings.json` make every such action wait for the user's approval. When a test fails, fix the production code, or report the failure to the user and let them decide. Never weaken a test to make it pass.
- There is no linter configured.

## Architecture

Four projects, layered strictly top-down:

`MyFirstApi` (controllers, `Program.cs`) → `Service` (business logic, DTOs, AutoMapper profile) → `Repository` (EF Core `storeDBContext`, data access) → `Entities` (EF entity classes)

- **Controllers** (`MyFirstApi/Controllers`) take/return only DTOs and call `I*Service` interfaces. Routes are `api/[controller]` (e.g. `api/User/register`, `api/User/login`, `api/User/passwordStrength`, `api/Product`).
- **Services** map DTO ↔ entity with AutoMapper (`Service/Mapping/MappingProfile.cs`) and call `I*Repository`. Password strength checks use `zxcvbn-core` (score must be ≥ 3).
- **Repositories** use `storeDBContext` directly. Product listing (`ProductRepository.getProducts`) does filtering (description, min/max price, category ids), ordering by price and paging (`position` = 1-based page, `skip` = page size) and returns `(Items, TotalCount)`.
- **DTOs** are all C# `record`s nested inside the single class `Service/DTOs/StoreDTOs.cs`; consumers import them with `using static Service.DTOs.StoreDTOs;`. Because records use positional constructors, AutoMapper maps by constructor parameter name — when a source member name differs, use `ForCtorParam` (see `OrderItemDTO.product_name`) / `ForMember`.
- **DI registration** is manual in `Program.cs` (`AddTransient<IXService, XService>()` and `AddTransient<IXRepository, XRepository>()`). Every new service/repository pair must be added there. AutoMapper is registered by scanning `AppDomain.CurrentDomain.GetAssemblies()`.

### Data model / EF Core

- Entities and `storeDBContext` were scaffolded database-first with EF Core Power Tools (`Entities/efpt.config.json`, `UseDatabaseNames: true`, fluent API in `OnModelCreating`). Property names follow DB column names, which are inconsistent (`User.Email`/`First_name` vs `Product.product_name`/`category_id`) — match the existing casing of each entity, and DTO fields use snake_case lowercase to line up with them for AutoMapper.
- `storeDBContext` is in the `Repository` project (namespace `Repository`), not in `Entities`.
- Connection string `StoreConnection` in `MyFirstApi/appsettings.json` → `(localdb)\MSSQLLocalDB`, database `storeDB`. There are no EF migrations in the repo; schema changes are made in the DB and re-scaffolded.

### MCP server (Data API Builder)

`DataApiBuilder/dab-config.json` exposes `storeDB` as an MCP server (`store-db`, registered in `.mcp.json`, launched by `DataApiBuilder/start-mcp.cmd`). The connection string is read from `DataApiBuilder/.env` (`DAB_CONNECTION_STRING`, git-ignored), so `dab` commands must run from inside `DataApiBuilder/`. All entities are **read-only** for the `anonymous` role, and `Users.password` is excluded. GraphQL is disabled, and the MCP write tools (`create_record`, `update_record`, `delete_record`, `execute_entity`) are turned off. Only `describe_entities`, `read_records` and `aggregate_records` are exposed; keep it that way. Use it to inspect real data instead of guessing. To change it, use the `dab` CLI (`dab add` / `dab update`, run from `DataApiBuilder/`) and then `dab validate`. It's separate from the ASP.NET API and doesn't replace it.

### Logging

NLog (`MyFirstApi/nlog.config`): Info+ to a daily JSON file (absolute path configured in the file), Error+ sent by email via MailKit. `Microsoft.*` logs below Warning are dropped.

## Conventions

- Code comments are frequently in Hebrew; keep that style when editing nearby code.

## Git and GitHub (always ask first)

Never perform any Git or GitHub action without asking the user first and getting an explicit "yes" for that specific action. This includes `git commit`, `git push`, creating/switching/merging/deleting branches, opening or merging pull requests, any `gh` CLI command, and changing remotes. Approval for one action does not carry over to the next one.

- Read-only commands (`git status`, `git diff`, `git log`, `git branch`) are fine without asking.
- The user prefers to push to GitHub themselves, directly to `main`: don't create feature branches or pull requests unless asked. When work is ready, say which files changed and suggest the commands; let the user run them.

## Clean Code (mandatory in every step)

Every change in this project — new code, fixes, refactors — must follow Clean Code principles:

- **Meaningful names**: intention-revealing, correctly spelled names (no `Vaild`, `Massage`, `res`). C# methods/properties in PascalCase, locals/parameters in camelCase, private fields `_camelCase`. Exception: entity properties and DTO fields that must match DB column names for EF/AutoMapper.
- **Small, single-purpose methods**: each method does one thing at one level of abstraction. Controllers only validate input, call a service and shape the HTTP response; business rules live in services; data access lives in repositories.
- **No duplication (DRY)**: don't call the same service/repository method twice to get the same value — store the result in a variable.
- **No dead or unreachable code**: no statements after `return`, no commented-out code blocks, no unused `using` directives, parameters or variables.
- **Use `ILogger`, never `Console.WriteLine`**, and log with meaningful messages at the right level.
- **Async all the way**: no `async` methods without `await`; don't block on tasks (`.Result`, `.Wait()`).
- **Explicit nullability**: return types reflect when a value may be missing (`Task<User?>`), and callers handle the `null` case. Avoid magic sentinel values like `-1`.
- **Depend on abstractions**: inject interfaces via constructor; register every new pair in `Program.cs`.
- **Comments explain *why*, not *what***: prefer clear code over comments that restate it.
- **Boy Scout rule, scoped**: when touching a file, clean up the code you work in, but don't rename public routes/DTO contracts used by the `wwwroot` pages without updating those pages too.
