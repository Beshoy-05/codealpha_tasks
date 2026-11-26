# Job Board Platform API

A production-style **Job Board Platform** RESTful API built with **ASP.NET Core 8**, **Clean Architecture**, **CQRS (MediatR)**, **Entity Framework Core (SQL Server)**, **ASP.NET Core Identity + JWT Authentication**, and **SignalR Real-Time Notifications**.

---

## Architecture

The solution follows **Clean Architecture** with strict inward-pointing dependencies:

```text
src/
├── JobBoard.Domain/          # Entities, Enums, Role constants (Core business models)
├── JobBoard.Application/     # CQRS Commands & Queries (MediatR), FluentValidation, DTOs, Interfaces
├── JobBoard.Infrastructure/  # EF Core DbContext & Configurations, Identity, JWT, SignalR, Secure File Storage & Scanner
└── JobBoard.API/             # Thin Controllers, Global Exception Handling Middleware, Swagger, DI Composition Root
```

---

## Key Features

- **Authentication & Role-Based Authorization (JWT + Identity)**
  - Dedicated registration flows for **Employers** and **Candidates** (Shared Primary Key with `AspNetUsers`).
  - Role-protected endpoints (`Employer` / `Candidate`).
- **Job Listings & Advanced Search**
  - Create and view job postings.
  - Paginated job search with keyword search (`Title`, `Description`, `Requirements`, `Location`, `CompanyName`), filters (`location`, `employmentType`, `experienceLevel`, `status`, `employerId`), and sorting (`createdAt`, `deadline`, `title`).
- **Defense-in-Depth Resume Upload & Secure Download**
  - Strict `2 MB` size limit enforced at Kestrel, Validator, and Stream levels.
  - Allowlisted `.pdf` and `.docx` formats with **Magic Bytes** verification.
  - Deep active-content inspection: blocks PDF scripts/actions (`/JavaScript`, `/JS`, `/Launch`, `/OpenAction`, `/EmbeddedFile`, hex-obfuscated tokens) and DOCX macros (`vbaProject`), ActiveX, embedded binaries, DDE commands, remote template injection, XXE, and Zip Bombs.
  - Stored outside `wwwroot` with randomized GUID filenames; downloadable only by the owning Candidate or an Employer whose job received an application with that resume.
- **Job Applications & Tracking**
  - Candidates apply to published, non-expired jobs (duplicate applications prevented at both application and unique-index DB levels) and track their applications (`GET /api/JobApplications/my`).
  - Employers view applicants per job (`GET /api/Job/{jobId}/candidates`) and update application statuses (`Reviewed`, `Accepted`, `Rejected`).
- **Real-Time & Persistent Notifications (SignalR + SQL Server)**
  - Instant WebSocket push via `/hubs/notifications` (`ReceiveNotification`) + database persistence for offline users.
  - Automatic notifications to the **Employer** when a candidate applies, and to the **Candidate** when their application status changes.

---

## API Endpoints Overview

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/Auth/register/employer` | Public | Register an employer account & company profile |
| `POST` | `/api/Auth/register/candidate` | Public | Register a candidate account & profile |
| `POST` | `/api/Auth/login` | Public | Authenticate and receive a JWT token |
| `GET` | `/api/Job` | Public | Search, filter, sort, and paginate jobs |
| `GET` | `/api/Job/{jobId}` | Public | Get full details of a job |
| `POST` | `/api/Job` | Employer | Post a new job |
| `GET` | `/api/Job/{jobId}/candidates` | Employer (Owner) | List candidates who applied to a specific job |
| `POST` | `/api/Resumes` | Candidate | Upload a validated PDF/DOCX resume (`<= 2 MB`) |
| `GET` | `/api/Resumes/my` | Candidate | List uploaded resumes |
| `GET` | `/api/Resumes/{id}/download` | Owner / Authorized Employer | Securely download a resume |
| `DELETE` | `/api/Resumes/{id}` | Candidate (Owner) | Delete a resume |
| `POST` | `/api/JobApplications` | Candidate | Apply to a job |
| `GET` | `/api/JobApplications/my` | Candidate | Track submitted job applications |
| `PATCH` | `/api/JobApplications/status` | Employer (Job Owner) | Update an application's status |
| `GET` | `/api/Notifications` | Authenticated | List user notifications (paginated) |
| `GET` | `/api/Notifications/unread-count` | Authenticated | Get unread notification count |
| `PATCH` | `/api/Notifications/{id}/read` | Authenticated | Mark a notification as read |
| `PATCH` | `/api/Notifications/read-all` | Authenticated | Mark all notifications as read |
| `WS` | `/hubs/notifications` | Authenticated (`?access_token=`) | Real-time SignalR notification hub |

---

## Getting Started

1. **Configure Database & JWT**
   Update `ConnectionStrings:DefaultConnection` and `JwtSettings:Secret` in `src/JobBoard.API/appsettings.json` (use User Secrets or Environment Variables in production).

2. **Apply EF Core Migrations**
   ```powershell
   dotnet ef database update --project src/JobBoard.Infrastructure --startup-project src/JobBoard.API
   ```

3. **Run the API**
   ```powershell
   dotnet run --project src/JobBoard.API
   ```
   Open Swagger UI in Development (`/swagger`) and use the **Authorize** button with your JWT token.
