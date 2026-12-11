# Event Registration System API

A production-minded RESTful backend built with **ASP.NET Core Web API (.NET 10 LTS)**, **SQL Server**, **Entity Framework Core**, **ASP.NET Core Identity**, **JWT Bearer Authentication**, **FluentValidation**, and **Swagger / OpenAPI**.

---

## Architecture Overview

This solution follows **Pragmatic Clean Architecture** with inward-pointing dependencies across four focused projects:

```text
EventRegistration.API            (HTTP delivery, controllers, middleware, Swagger, JWT auth)
        │
        ├──▶ EventRegistration.Application   (Use cases, DTOs, FluentValidation, abstractions)
        │           │
        │           ▼
        │    EventRegistration.Domain        (Core entities, domain invariants, role constants)
        │
        └──▶ EventRegistration.Infrastructure (EF Core DbContext, SQL Server configs, Identity, JWT)
```

### Why Pragmatic Clean Architecture Fits This Project

- **Right-sized complexity:** The domain has a clear, bounded set of rules (event date consistency, duplicate registration prevention, and per-user registration ownership). Separating **Domain**, **Application**, **Infrastructure**, and **API** keeps business rules independent of HTTP and database plumbing without introducing unnecessary indirection.
- **No over-engineering:** There is **no MediatR**, **no generic repository**, and **no Unit of Work wrapper** over `DbContext`. EF Core `DbContext` already implements Unit of Work and Repository semantics; exposing a focused `IApplicationDbContext` abstraction lets Application services use `AsNoTracking()` and targeted `Select(...)` projections directly, avoiding N+1 queries and extra boilerplate.
- **Pure Domain layer:** `EventRegistration.Domain` has **zero external dependencies** (not even EF Core or ASP.NET Core Identity). `ApplicationUser` lives in `EventRegistration.Infrastructure` and maps to `Registration.UserId` via EF Core Fluent API (`IEntityTypeConfiguration`).

---

## Project Structure

```text
├── EventRegistration.slnx
├── README.md
├── src/
│   ├── EventRegistration.Domain/
│   │   ├── Constants/Roles.cs
│   │   ├── Entities/
│   │   │   ├── Event.cs
│   │   │   └── Registration.cs
│   │   └── Exceptions/DomainException.cs
│   ├── EventRegistration.Application/
│   │   ├── Abstractions/             (IApplicationDbContext, IEventService, IRegistrationService, IIdentityService)
│   │   ├── Common/                   (Custom exceptions, PagedResult, ValidationExtensions)
│   │   ├── DTOs/                     (Auth, Events, Registrations)
│   │   ├── Services/                 (EventService, RegistrationService)
│   │   ├── Validators/               (FluentValidation request/query validators)
│   │   └── DependencyInjection.cs
│   ├── EventRegistration.Infrastructure/
│   │   ├── Identity/                 (ApplicationUser, IdentityService, JwtSettings, JwtTokenGenerator)
│   │   ├── Persistence/
│   │   │   ├── Configurations/       (IEntityTypeConfiguration classes)
│   │   │   ├── Migrations/           (EF Core SQL Server migrations)
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── DatabaseSeeder.cs
│   │   └── DependencyInjection.cs
│   └── EventRegistration.API/
│       ├── Controllers/              (AuthController, EventsController, RegistrationsController)
│       ├── Extensions/               (JWT setup, Swagger setup, ClaimsPrincipal helpers)
│       ├── Middleware/               (ExceptionHandlingMiddleware -> RFC 9110 ProblemDetails)
│       └── Program.cs
└── tests/
    ├── EventRegistration.UnitTests/
    └── EventRegistration.IntegrationTests/
```

---

## Database Design & ERD

The database uses **SQL Server** with **EF Core Code First** and **ASP.NET Core Identity**.

```mermaid
erDiagram
    AspNetUsers ||--o{ Registrations : "places"
    Events ||--o{ Registrations : "receives"

    AspNetUsers {
        nvarchar(450) Id PK
        nvarchar(150) FullName
        nvarchar(256) Email
        nvarchar(256) UserName
        nvarchar(max) PasswordHash
    }

    Events {
        uniqueidentifier Id PK
        nvarchar(200) Title
        nvarchar(2000) Description
        nvarchar(300) Location
        datetime2 StartDate
        datetime2 EndDate
        datetime2 CreatedAt
    }

    Registrations {
        uniqueidentifier Id PK
        nvarchar(450) UserId FK
        uniqueidentifier EventId FK
        datetime2 RegistrationDate
    }
```

### Key Constraints & Indexes

- **Duplicate Prevention:** Unique composite index `UX_Registrations_UserId_EventId` on `Registrations(UserId, EventId)` prevents duplicate registrations even under concurrent requests (backed by both application validation and `DbUpdateException` handling -> HTTP `409 Conflict`).
- **Date Consistency:** Database check constraint `CK_Events_EndDate_After_StartDate` (`EndDate > StartDate`) reinforces both Domain and FluentValidation rules.
- **Query Performance Indexes:**
  - `IX_Events_StartDate` on `Events(StartDate)` for chronological pagination.
  - `UX_Registrations_UserId_EventId` serves lookups filtered by `UserId` as its leading column.
  - `IX_Registrations_EventId` on `Registrations(EventId)` for FK lookups.
- **Foreign Keys & Delete Behavior:** Both `Registrations.UserId -> AspNetUsers.Id` and `Registrations.EventId -> Events.Id` are required foreign keys configured with `ON DELETE CASCADE`.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (LocalDB, SQL Server Express, or SQL Server Developer/Docker)
- EF Core CLI (`dotnet tool install --global dotnet-ef`)

---

## Configuration & SQL Server Setup

Sensitive configuration (`ConnectionStrings:DefaultConnection` and `JwtSettings:SecretKey`) is **never committed to `appsettings.json`**. Configure them via **.NET User Secrets** (for local development) or **environment variables** (for production/CI).

### 1. Configure Local User Secrets

```powershell
dotnet user-secrets init --project src/EventRegistration.API

# SQL Server LocalDB example (replace Server=localhost;... for full SQL Server)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=EventRegistrationDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True" --project src/EventRegistration.API

# Generate and store a strong random JWT signing key (at least 32 characters)
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 48
$rng.GetBytes($bytes)
$rng.Dispose()
dotnet user-secrets set "JwtSettings:SecretKey" ([Convert]::ToBase64String($bytes)) --project src/EventRegistration.API
```

### Alternative: Environment Variables

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=EventRegistrationDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
$env:JwtSettings__SecretKey = "<your-32+-character-random-secret>"
```

### 2. Apply Database Migrations

```powershell
dotnet ef database update --project src/EventRegistration.Infrastructure --startup-project src/EventRegistration.API
```

### 3. Run the Application

```powershell
dotnet run --project src/EventRegistration.API
```

In `Development`, the API automatically seeds default roles (`User`, `Admin`) and three sample upcoming events if the `Events` table is empty.

Open Swagger UI at:

- `http://localhost:5063/swagger` (or `https://localhost:7178/swagger` when using the `https` profile)

---

## API Endpoints

### Authentication

| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Public | Register a new user account and return a JWT token |
| `POST` | `/api/auth/login` | Public | Authenticate credentials and return a JWT token |

### Events

| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/events?pageNumber=1&pageSize=10` | Public | List events with pagination (max `pageSize` = 100) |
| `GET` | `/api/events/{id}` | Public | Get full details for a single event |
| `POST` | `/api/events` | `Admin` Role | Create a new event (optional admin management) |

### Registrations

| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/registrations` | Authenticated | Register the current user for an event |
| `GET` | `/api/registrations/my-registrations` | Authenticated | List all registrations belonging to the current user |
| `GET` | `/api/registrations/{id}` | Authenticated (Owner) | View a single registration owned by the current user |
| `DELETE` | `/api/registrations/{id}` | Authenticated (Owner) | Cancel a registration owned by the current user |

All error responses return RFC 9110 `ProblemDetails` (`application/problem+json`) with consistent HTTP status codes (`400`, `401`, `403`, `404`, `409`, `500`) and a `traceId`.

---

## Example Requests & Responses

### 1. Register a User

**Request:** `POST /api/auth/register`

```json
{
  "fullName": "Jane Doe",
  "email": "jane.doe@example.com",
  "password": "StrongPassword1!"
}
```

**Response:** `201 Created`

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAtUtc": "2026-12-11T16:30:00Z",
  "userId": "a7f24c9d-1b7c-4f21-9b5e-90f32e10e8a1",
  "fullName": "Jane Doe",
  "email": "jane.doe@example.com",
  "roles": ["User"]
}
```

### 2. List Events (Paginated)

**Request:** `GET /api/events?pageNumber=1&pageSize=10`

**Response:** `200 OK`

```json
{
  "items": [
    {
      "id": "8e1c8321-7d89-4f7c-b7aa-1371a79d1522",
      "title": ".NET 10 Architecture Summit",
      "location": "Cairo Tech Hub - Hall A",
      "startDate": "2026-12-25T09:00:00Z",
      "endDate": "2026-12-25T17:00:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 3,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

### 3. Register for an Event

**Request:** `POST /api/registrations`  
Header: `Authorization: Bearer <accessToken>`

```json
{
  "eventId": "8e1c8321-7d89-4f7c-b7aa-1371a79d1522"
}
```

**Response:** `201 Created`

```json
{
  "id": "b1753437-329a-469a-8530-3a829de0fd19",
  "eventId": "8e1c8321-7d89-4f7c-b7aa-1371a79d1522",
  "eventTitle": ".NET 10 Architecture Summit",
  "eventLocation": "Cairo Tech Hub - Hall A",
  "eventStartDate": "2026-12-25T09:00:00Z",
  "eventEndDate": "2026-12-25T17:00:00Z",
  "registrationDate": "2026-12-11T15:20:00Z"
}
```

### 4. Duplicate Registration Error

**Response:** `409 Conflict` (`application/problem+json`)

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "You are already registered for this event.",
  "instance": "/api/registrations",
  "traceId": "0HN9A1B2C3D4E:00000001"
}
```

### 5. Cancel a Registration

**Request:** `DELETE /api/registrations/b1753437-329a-469a-8530-3a829de0fd19`  
Header: `Authorization: Bearer <accessToken>`

**Response:** `204 No Content`

---

## Running Tests

Run both unit tests and end-to-end API integration tests:

```powershell
dotnet test EventRegistration.slnx
```

- **Unit Tests (`EventRegistration.UnitTests`):** Verify domain invariants (`Event`, `Registration`) and application services (`EventService`, `RegistrationService`) using an in-memory relational SQLite database.
- **Integration Tests (`EventRegistration.IntegrationTests`):** Exercise the full ASP.NET Core HTTP pipeline via `WebApplicationFactory<Program>`, verifying JWT auth, pagination, successful registration, duplicate prevention (`409`), nonexistent events (`404`), unauthorized access (`401`), cross-user ownership protection (`403`), cancellation (`204`), and admin role enforcement (`403`/`400`/`201`).
