# CodeAlpha Backend Development Internship — Tasks

This repository contains my completed backend projects for the **CodeAlpha Backend Development Internship**, organized cleanly with each project in its own dedicated directory.

---

## Repository Structure

```text
codealpha_tasks/
├── JobBoardPlatform/           # Task 1: Job Board Platform REST API (.NET 8)
│   ├── src/
│   ├── JobBoard.sln
│   └── README.md
├── EventRegistrationSystem/    # Task 2: Event Registration System REST API (.NET 10 LTS)
│   ├── src/
│   ├── tests/
│   ├── EventRegistration.slnx
│   └── README.md
├── .gitignore
└── README.md
```

---

## Completed Tasks

### 1. [Job Board Platform API](./JobBoardPlatform/README.md)
A production-style Job Board RESTful API built with **ASP.NET Core 8**, **Clean Architecture**, **CQRS (MediatR)**, **Entity Framework Core (SQL Server)**, **ASP.NET Core Identity + JWT Authentication**, and **SignalR**.

**Key Highlights:**
- Role-based authentication & authorization for **Employers** and **Candidates**
- Paginated job listings with keyword search, multi-field filtering, and sorting
- Defense-in-depth resume upload & secure download (`.pdf` / `.docx` magic-bytes check, active-content scanning, strict 2 MB limit, owner/employer access control)
- Job application submission, duplicate prevention, and employer status tracking (`Reviewed`, `Accepted`, `Rejected`)
- Real-time & persistent notifications via **SignalR** (`/hubs/notifications`) and SQL Server

> See full architecture, endpoints, and setup instructions in [JobBoardPlatform/README.md](./JobBoardPlatform/README.md).

---

### 2. [Event Registration System API](./EventRegistrationSystem/README.md)
A production-minded Event Registration RESTful API built with **ASP.NET Core Web API (.NET 10 LTS)**, **Pragmatic Clean Architecture**, **Entity Framework Core (SQL Server)**, **ASP.NET Core Identity + JWT Authentication**, **FluentValidation**, and **Swagger / OpenAPI**.

**Key Highlights:**
- Pure `Domain` layer with invariants (`EndDate > StartDate`, registration ownership) and zero external dependencies
- Paginated event browsing (`GET /api/events`) and event detail retrieval (`GET /api/events/{id}`) plus admin-restricted event creation (`POST /api/events`)
- Authenticated event registration (`POST /api/registrations`), personal registration history (`GET /api/registrations/my-registrations`), and owner-only view/cancel (`GET`/`DELETE /api/registrations/{id}`)
- Database-enforced duplicate registration prevention (`UX_Registrations_UserId_EventId`) and date check constraint (`CK_Events_EndDate_After_StartDate`)
- Centralized `ExceptionHandlingMiddleware` returning consistent RFC 9110 `ProblemDetails`
- Automated **Unit Tests (19)** and **Integration Tests (10)** using xUnit, relational in-memory SQLite, and `WebApplicationFactory`

> See full architecture, ERD diagram, endpoints, sample requests/responses, and setup instructions in [EventRegistrationSystem/README.md](./EventRegistrationSystem/README.md).

---

## Quick Verification

### Run Event Registration System Tests
```powershell
dotnet test EventRegistrationSystem/EventRegistration.slnx
```

### Run Either API
Follow the **Getting Started / Configuration** section inside each project's `README.md` to configure your SQL Server connection string, JWT secret, apply EF Core migrations, and launch Swagger UI (`/swagger`).
