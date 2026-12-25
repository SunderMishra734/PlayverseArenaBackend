# PlayverseArena Backend — Developer & Architecture Guide

This document explains the solution structure, architecture, database schema, coding conventions, currently implemented features, local setup, and known gaps for **PlayverseArenaBackend** so any developer can onboard quickly.

---

## 1. Overview & Tech Stack

**PlayverseArenaBackend** is a **.NET 9** REST API backend for PlayverseArena, structured as a 4-project **Clean Architecture / layered** solution.

| Component | Technology / Version |
| --- | --- |
| Runtime / Target Framework | `.NET 9.0` (`net9.0`), `Nullable` enabled, `ImplicitUsings` enabled |
| Web Framework | ASP.NET Core Web API (`Microsoft.NET.Sdk.Web`) |
| Database / ORM | SQL Server + Entity Framework Core `9.0.23` (database-first scaffolded) |
| Validation | `FluentValidation` & `FluentValidation.DependencyInjectionExtensions` `12.2.0` |
| Authentication | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer` `9.0.23`) |
| API Docs | `Swashbuckle.AspNetCore` `9.0.6` + `Microsoft.AspNetCore.OpenApi` `9.0.23` |
| Solution File | `PlayverseArena.API/PlayverseArena.API.sln` |

---

## 2. Project Structure

```text
PlayverseArenaBackend/
├── .gitignore
├── README.md
├── PROJECT_GUIDE.md
├── PlayverseArena.API/                  # Presentation / HTTP layer (startup project)
│   ├── Controllers/
│   │   └── AuthController.cs
│   ├── Core-DI/
│   │   └── CommonDependencyResolver.cs  # DI registration extensions (BAL & DAL)
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Validators/
│   │   └── AuthValidator.cs             # FluentValidation rules
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── PlayverseArena.API.csproj
│   ├── PlayverseArena.API.http
│   ├── PlayverseArena.API.sln
│   └── Program.cs
├── PlayverseArena.Application/          # Business logic / use cases layer
│   ├── DTOs/
│   │   ├── ApiResponseDto.cs
│   │   └── AuthDto.cs
│   ├── Interfaces/
│   │   ├── Repositories/
│   │   │   ├── IAuthRepository.cs
│   │   │   └── IJWTHandlerRepository.cs
│   │   ├── Services/
│   │   │   ├── IAuthService.cs
│   │   │   └── IJWTHandlerService.cs
│   │   └── UnitOfWork/
│   │       └── IUnitOfWork.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   └── JWTHandlerService.cs
│   ├── Utilites/
│   │   └── PasswordHelper.cs            # Note folder/namespace typo: "Utilites"
│   └── PlayverseArena.Application.csproj
├── PlayverseArena.Core/                 # Domain layer (zero external dependencies)
│   ├── DBEntities/
│   │   ├── Console.cs
│   │   ├── Game.cs
│   │   ├── Payment.cs
│   │   ├── Pricing.cs
│   │   ├── Ticket.cs
│   │   └── User.cs
│   ├── Enums/
│   │   └── PlayverseArenaEnum.cs
│   ├── ModelEntities/
│   │   └── UserToken.cs
│   ├── Utilities/
│   │   ├── AppSettings.cs
│   │   └── Result.cs
│   └── PlayverseArena.Core.csproj
└── PlayverseArena.Infrastructure/       # Data access & external integrations layer
    ├── Context/
    │   └── PlayverseArenaDbContext.cs
    ├── Repositories/
    │   ├── AuthRepository.cs            # Implemented
    │   ├── JWTHandlerRepository.cs      # Implemented
    │   ├── ConsoleRepository.cs         # Stub
    │   ├── GameRepository.cs            # Stub
    │   ├── PaymentRepository.cs         # Stub
    │   ├── PricingRepository.cs         # Stub
    │   ├── TicketRepository.cs          # Stub
    │   └── UserRepository.cs            # Stub
    ├── UnitOfWork/
    │   └── UnitOfWork.cs
    └── PlayverseArena.Infrastructure.csproj
```

---

## 3. Architecture & Dependency Flow

```mermaid
flowchart LR
    API["PlayverseArena.API\n(Controllers, Validators, DI, Program.cs)"]
    APP["PlayverseArena.Application\n(DTOs, Services, Interfaces, Helpers)"]
    INFRA["PlayverseArena.Infrastructure\n(DbContext, Repositories, UnitOfWork)"]
    CORE["PlayverseArena.Core\n(DBEntities, ModelEntities, Enums, Result, AppSettings)"]

    API --> APP
    API --> INFRA
    INFRA --> APP
    INFRA --> CORE
    APP --> CORE
```

### Layer Responsibilities

| Layer | Project | Responsibilities | Should NOT contain |
| --- | --- | --- | --- |
| **Core** | `PlayverseArena.Core` | DB entities, domain/model objects (`UserToken`), enums, `AppSettings`, `Result<T>` | NuGet packages, EF DbContext, HTTP concerns |
| **Application** | `PlayverseArena.Application` | DTOs, service/repository/UoW interfaces, business logic services, password helper | EF Core queries, controller/HTTP types |
| **Infrastructure** | `PlayverseArena.Infrastructure` | `PlayverseArenaDbContext`, concrete repository implementations, `UnitOfWork`, JWT token generation | Controllers, HTTP response wrapping |
| **API** | `PlayverseArena.API` | Controllers, FluentValidation validators, DI setup, middleware pipeline, `appsettings*.json` | Direct DB queries, business logic |

### Typical Request Lifecycle

`HTTP Request` → `Controller` → `FluentValidation` → `Service` (`IUnitOfWork`) → `Repository` (`PlayverseArenaDbContext` / `AppSettings`) → returns `Result<T>` → `Controller` maps to `ApiResponseDto<T>` → `HTTP Response`.

---

## 4. Database Schema

The database is SQL Server, configured via `PlayverseArenaDbContext` (`PlayverseArena.Infrastructure/Context/PlayverseArenaDbContext.cs`). All `CreatedAt` columns default to `sysutcdatetime()`, `IsActive` columns default to `true`, and all foreign keys use `DeleteBehavior.ClientSetNull`.

```mermaid
erDiagram
    User ||--o{ Ticket : "creates (CreatedBy)"
    Console ||--o{ Game : "has"
    Console ||--o{ Pricing : "has"
    Console ||--o{ Ticket : "hosts"
    Game ||--o{ Ticket : "played in"
    Ticket ||--o{ Payment : "paid via"

    User {
        int UserId PK
        nvarchar FullName "max 100"
        nvarchar Email "max 150, UNIQUE"
        nvarchar PhoneNumber "max 15"
        nvarchar PasswordHash "max 255"
        tinyint Role "default 2 (Staff)"
        bit IsActive "default true"
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 UpdatedAt "nullable"
        datetime2 LastLogin "nullable"
    }

    Console {
        int ConsoleId PK
        nvarchar ConsoleName "max 100"
        nvarchar Description "max 250, nullable"
        bit IsActive "default true"
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 UpdatedAt "nullable"
    }

    Game {
        int GameId PK
        int ConsoleId FK
        nvarchar GameName "max 150"
        nvarchar Description "max 250, nullable"
        bit IsActive "default true"
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 UpdatedAt "nullable"
    }

    Pricing {
        int PricingId PK
        int ConsoleId FK
        tinyint NumberOfPlayers
        decimal PricePerPersonPerHour "decimal(10,2)"
        bit IsActive "default true"
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 UpdatedAt "nullable"
    }

    Ticket {
        int TicketId PK
        nvarchar TicketNumber "max 30, UNIQUE"
        nvarchar CustomerName "max 150"
        int ConsoleId FK
        int GameId FK
        tinyint NumberOfPlayers
        int Duration
        decimal PricePerPersonPerHour "decimal(10,2)"
        decimal TotalAmount "decimal(10,2)"
        tinyint TicketStatus "default 1 (Created)"
        tinyint PaymentStatus "default 1 (Pending)"
        int CreatedBy FK
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 StartedAt "nullable"
        datetime2 EndedAt "nullable"
    }

    Payment {
        int PaymentId PK
        int TicketId FK
        decimal Amount "decimal(10,2)"
        tinyint PaymentMethod
        tinyint PaymentStatus "default 1 (Pending)"
        nvarchar TransactionReference "max 150, nullable, UNIQUE when not null"
        datetime2 CreatedAt "default sysutcdatetime()"
        datetime2 PaidAt "nullable"
    }
```

### Notable Indexes & Constraints
- **Users:** `UQ` on `Email`; indexes on `IsActive`, `(Role, IsActive)`.
- **Consoles:** index on `IsActive`.
- **Games:** `UQ_Games_ConsoleId_GameName` on `(ConsoleId, GameName)`; index on `(ConsoleId, IsActive)`.
- **Pricing:** table name is explicitly singular (`Pricing`); `UQ_Pricing_Console_Players` on `(ConsoleId, NumberOfPlayers)`.
- **Tickets:** `UQ` on `TicketNumber`; descending indexes on `(CreatedAt, TicketId)` and variants prefixed with `ConsoleId`, `GameId`, `PaymentStatus`, and `TicketStatus`.
- **Payments:** filtered unique index `IX_Payments_TransactionReference` (`WHERE [TransactionReference] IS NOT NULL`); indexes on `TicketId` and `(PaymentStatus, CreatedAt DESC)`.

### Enums (`PlayverseArena.Core/Enums/PlayverseArenaEnum.cs`)

Stored as `byte` (`tinyint`) in the database:

| Enum | Values |
| --- | --- |
| `UserRole` | `Admin = 1`, `Staff = 2` |
| `TicketStatus` | `Created = 1`, `Active = 2`, `Closed = 3`, `Cancelled = 4` |
| `PaymentStatus` | `Pending = 1`, `Paid = 2`, `Failed = 3`, `Refunded = 4` |
| `PaymentMethod` | `Cash = 1`, `Online = 2` |

---

## 5. Conventions & Patterns Used

1. **Primary Constructors** — Controllers, services, repositories, and `UnitOfWork` use C# primary constructors for DI (e.g., `public class AuthService(IUnitOfWork unitOfWork) : IAuthService`).
2. **Internal Return Wrapper — `Result<T>`** (`PlayverseArena.Core/Utilities/Result.cs`)
   - Used by services and repositories to indicate success/failure without throwing for expected business failures.
   - Factory methods: `Result<T>.Success(value, message)`, `Result<T>.Failure()`, `Result<T>.Failure(message)`.
   - Accessing `.Value` when `IsSuccess == false` throws `InvalidOperationException`.
3. **API Response Envelope — `ApiResponseDto<T>`** (`PlayverseArena.Application/DTOs/ApiResponseDto.cs`)
   - Standard JSON response structure:
     ```json
     {
       "success": true,
       "message": "Login successful.",
       "data": "<payload>",
       "statusCode": 200
     }
     ```
   - Includes static helpers `SuccessResponse(data, message)` and `ErrorResponse(message, statusCode)`.
4. **Unit of Work** (`IUnitOfWork` / `UnitOfWork`)
   - Services depend on `IUnitOfWork`, not directly on individual repositories.
   - Repositories are lazily instantiated inside `UnitOfWork` using `??=`.
5. **Dependency Injection** (`PlayverseArena.API/Core-DI/CommonDependencyResolver.cs`)
   - `AddBALDependencies()` registers scoped services and scans validators via `AddValidatorsFromAssemblyContaining<AuthValidator>()`.
   - `AddDALDependencies()` registers `IUnitOfWork` as scoped.
   - `Program.cs` calls both extension methods.
6. **Strongly-Typed Configuration** (`PlayverseArena.Core/Utilities/AppSettings.cs`)
   - Bound in `Program.cs` as both `IOptions<AppSettings>` (`builder.Services.Configure<AppSettings>(...)`) and a singleton `AppSettings` instance (`builder.Configuration.Get<AppSettings>()!`).
   - Current sections: `ConnectionStrings:Dbcs` and `Jwt` (`Key`, `Issuer`, `Audience`, `Subject`, `Expiration`).
7. **Validation**
   - Uses `FluentValidation`. Validators live in `PlayverseArena.API/Validators/` and are explicitly injected and invoked inside controller actions (via `IValidator<TDto>`).

---

## 6. Currently Implemented Features

### Authentication — `POST /api/Auth/login`
- **Controller:** `PlayverseArena.API/Controllers/AuthController.cs`
- **Request Body (`AuthDto`):**
  ```json
  {
    "email": "user@example.com",
    "password": "Password1"
  }
  ```
- **Validation (`AuthValidator`):**
  - `Email`: required, must be a valid email address.
  - `Password`: required, min 8 characters, at least 1 uppercase letter, 1 lowercase letter, and 1 digit.
- **Flow:**
  1. Validates `AuthDto` → returns `400 Bad Request` with field-level error list on failure.
  2. `AuthService.CheckUser` hashes password with `PasswordHelper.HashPassword` (SHA-256) and calls `AuthRepository.CheckUser`.
  3. On success, calls `AuthRepository.UpdateLastLogin(userId)`.
  4. `JWTHandlerService.GenerateToken` checks `UserId > 0`, then `JWTHandlerRepository.GenerateToken` creates an HMAC-SHA256 JWT containing:
     - `ClaimTypes.NameIdentifier`: `UserId`
     - `ClaimTypes.Role`: `UserRole` enum name (`Admin` or `Staff`)
     - `Issuer`, `Audience`, and `Expires` (`Jwt.Expiration` days from now)
  5. Returns:
     - `200 OK` with `ApiResponseDto<string>` containing the JWT in `data`.
     - `401 Unauthorized` if credentials do not match.
     - `500 Internal Server Error` if token generation fails.

> Note: `AuthRepository.ChangePassword(int userId, string email, string newPassword)` exists on `IAuthRepository`/`AuthRepository`, but is not yet exposed via `IAuthService` or `AuthController`.

### Stubbed / Upcoming Modules
Empty repository classes already exist in `PlayverseArena.Infrastructure/Repositories/` (not yet backed by interfaces, `UnitOfWork` properties, services, DTOs, validators, or controllers):
- `ConsoleRepository`
- `GameRepository`
- `PaymentRepository`
- `PricingRepository`
- `TicketRepository`
- `UserRepository` (already injects `PlayverseArenaDbContext`)

---

## 7. How to Add a New Feature Module

Follow the existing pattern (for example, when implementing `Game`):

1. **DTOs** — Create request/response DTOs in `PlayverseArena.Application/DTOs/`.
2. **Repository Interface** — Create `IGameRepository` in `PlayverseArena.Application/Interfaces/Repositories/` returning `Result<T>` where appropriate.
3. **Repository Implementation** — Implement `IGameRepository` in `PlayverseArena.Infrastructure/Repositories/GameRepository.cs` using `PlayverseArenaDbContext`.
4. **Register in Unit of Work** — Add `IGameRepository GameRepository { get; }` to `IUnitOfWork` and the lazy backing property to `UnitOfWork`.
5. **Service Interface & Implementation** — Add `IGameService` in `PlayverseArena.Application/Interfaces/Services/` and `GameService(IUnitOfWork unitOfWork)` in `PlayverseArena.Application/Services/`.
6. **Register Service in DI** — Add `services.AddScoped<IGameService, GameService>();` in `CommonDependencyResolver.AddBALDependencies()`.
7. **Validator (if accepting input DTOs)** — Add `GameValidator : AbstractValidator<...>` in `PlayverseArena.API/Validators/` (auto-discovered by `AddValidatorsFromAssemblyContaining<AuthValidator>()`).
8. **Controller** — Add `GameController` in `PlayverseArena.API/Controllers/` with `[Route("api/[controller]")]` and `[ApiController]`, returning `ApiResponseDto<T>`.

---

## 8. Configuration & Running Locally

### Configuration Keys (`PlayverseArena.API/appsettings.json`)
- `ConnectionStrings:Dbcs` — SQL Server connection string (configured for local `localhost\SQLEXPRESS`, database `PlayverseArenaDB`, Windows Trusted Connection).
- `Jwt:Key` — Symmetric HMAC-SHA256 signing key.
- `Jwt:Issuer` — `PlayverseArenaAPI`
- `Jwt:Audience` — `PlayverseArenaClient`
- `Jwt:Subject` — `PlayverseArenaAccessToken`
- `Jwt:Expiration` — Token lifetime in days (currently `1`).

### Build & Run
From the repository root:

```powershell
# Restore & build the whole solution
dotnet build PlayverseArena.API/PlayverseArena.API.sln

# Run the API (Development environment)
dotnet run --project PlayverseArena.API/PlayverseArena.API.csproj
```

### Local URLs (`PlayverseArena.API/Properties/launchSettings.json`)
- HTTP profile: `http://localhost:5088`
- HTTPS profile: `https://localhost:7171` (and `http://localhost:5088`)
- Swagger UI (Development only): `/swagger` (e.g., `http://localhost:5088/swagger`)

---

## 9. Known Gaps, Quirks & Action Items

Be aware of these before adding protected endpoints or deploying:

| # | Area | Issue / Quirk | File(s) |
| --- | --- | --- | --- |
| 1 | **JWT Auth Middleware** | `app.UseAuthentication()` and `app.UseAuthorization()` are called, but `builder.Services.AddAuthentication(...).AddJwtBearer(...)` is **not registered yet**. `[Authorize]` attributes will not validate JWT tokens until configured. | `PlayverseArena.API/Program.cs` |
| 2 | **Active User Check** | `AuthRepository.CheckUser` does **not** filter by `u.IsActive` (whereas `ChangePassword` does), so deactivated users can currently log in. | `PlayverseArena.Infrastructure/Repositories/AuthRepository.cs` |
| 3 | **Password Hashing** | `PasswordHelper` uses unsalted SHA-256 and `==` comparison. Consider upgrading to a salted slow hash (e.g., BCrypt, Argon2, or PBKDF2) with `CryptographicOperations.FixedTimeEquals`. | `PlayverseArena.Application/Utilites/PasswordHelper.cs` |
| 4 | **UTC vs. Local Time** | SQL defaults use `sysutcdatetime()`, while `UpdateLastLogin` and `JWTHandlerRepository` use `DateTime.Now`. Prefer `DateTime.UtcNow` for consistency. | `AuthRepository.cs`, `JWTHandlerRepository.cs` |
| 5 | **Secrets Management** | `Jwt:Key` is currently committed in `appsettings.json`. Move it to `dotnet user-secrets` / environment variables / a secret store before production use. | `PlayverseArena.API/appsettings.json` |
| 6 | **UnitOfWork SaveChanges** | `IUnitOfWork` exposes repositories but has no `SaveChangesAsync()` method; `AuthRepository` calls `_context.SaveChangesAsync()` directly. Decide whether to standardize saves inside `UnitOfWork` for multi-repository transactions (e.g., creating a `Ticket` + `Payment`). | `IUnitOfWork.cs`, `UnitOfWork.cs` |
| 7 | **Namespace / Naming Quirks** | - Folder/namespace typo: `PlayverseArena.Application.Utilites` (missing `i`).<br>- `Validators/AuthValidator.cs` uses singular namespace `PlayverseArena.API.Validator`.<br>- Entities in `PlayverseArena.Core/DBEntities/` use namespace `PlayverseArena.Infrastructure` (from EF scaffolding).<br>- Entity `Console` shadows `System.Console` inside `PlayverseArena.Infrastructure`. | Various |
| 8 | **Unfinished Wiring** | `AuthRepository.ChangePassword` isn't exposed on `IAuthService` or `AuthController`. | `IAuthService.cs`, `AuthController.cs` |
| 9 | **Template Artifact** | `PlayverseArena.API.http` still contains the default `/weatherforecast/` sample request. | `PlayverseArena.API/PlayverseArena.API.http` |
| 10 | **Swagger JWT Button** | `AddSwaggerGen()` doesn't yet define a Bearer security scheme, so you can't pass JWT tokens from Swagger UI out of the box. | `PlayverseArena.API/Program.cs` |
| 11 | **CORS & Global Exception Handling** | Neither CORS policies nor a global exception-handling middleware are configured yet. | `PlayverseArena.API/Program.cs` |
| 12 | **EF Migrations / Tests** | No EF Core Migrations folder (database-first) and no unit/integration test projects exist yet. | Solution root |
