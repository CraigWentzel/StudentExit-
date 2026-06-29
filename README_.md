# StudentExit — Gate Exit Tracking & Authorization System

A backend API that simulates a school gate-scanning system: students scan a QR code on exit, and the system checks whether they have an active, approved authorization window for that time. Unauthorized exits are logged and trigger a notification.

Built as a portfolio project to demonstrate API design, EF Core relational modeling, and defensive backend validation.

## Tech Stack

- **ASP.NET Core 8.0** Web API (C#)
- **Entity Framework Core 8.0.6** — code-first, migration-driven schema
- **SQL Server** (local dev, `TrustServerCertificate=True`)
- **Swagger / OpenAPI** for manual endpoint testing

## Core Flow

```
Gate scan (QR code) → look up student → check active authorization window
   ├── Window found  → log scan as "Authorized"      → no alert
   └── No window found → log scan as "Unauthorized"   → create Alert row → notify
```

This logic lives in `GateController.Scan()` and is the heart of the system.

## Data Model

| Entity | Purpose |
|---|---|
| `Student` | Id, Name, **QRCode** (unique) |
| `Authorization` | A time window (`StartTime`–`EndTime`) a student is approved to exit, tied to an `ApproverId` |
| `Scan` | A record of every gate scan attempt, with resulting `Status` |
| `Alert` | Created automatically when a scan falls outside any authorization window |

All four tables are related via `StudentId` foreign keys with cascade delete.

## Key Design Decisions

**QR code as the lookup key, not the database ID.**
A real gate scanner reads a printed/displayed QR code string — it has no concept of an internal `StudentId`. `GateController.Scan()` accepts a `QRCode` string and resolves the student server-side. This also meant adding a **unique index** on `Student.QRCode` (migration `AddUniqueQRCodeIndex`), since the entire security model breaks if two students can share a code — `FirstOrDefault()` would silently match whichever row the DB returns first.

**Alerting is behind an interface, not hardcoded.**
`IAlertNotificationService` currently has one implementation, `LoggingAlertNotificationService`, which writes a structured warning to the console/log. Production would likely swap this for email or SMS — because `GateController` depends only on the interface, that's a one-line change in `Program.cs`'s DI registration, not a rewrite of the controller.

**Validation is explicit, not left to EF Core's exceptions.**
Several places where input could otherwise cause an unhandled `DbUpdateException` (a raw 500) are checked up front and turned into meaningful HTTP responses instead:
- Creating an `Authorization` for a `StudentId` that doesn't exist → `404`
- `EndTime` at or before `StartTime` → `400`
- Creating a `Student` with a `QRCode` that's already in use → `409`
- Scanning a QR code with no matching student → `404`

**Nullable navigation properties on join-adjacent models.**
`Authorization`, `Scan`, and `Alert` originally had non-nullable `Student` navigation properties (`= null!`). With `[ApiController]`'s automatic model validation, that made `Student` an implicitly *required* field on every incoming POST/PUT — even though a client should never be expected to submit a full nested student object, only a `StudentId`. Changed to `Student?` to fix.

**JSON cycle protection.**
`Student` ↔ `Authorization`/`Scan`/`Alert` is a bidirectional relationship. `Program.cs` configures `ReferenceHandler.IgnoreCycles` so that future use of EF Core's `.Include()` (e.g. to enrich a student response with their scan history) won't cause `System.Text.Json` to throw on the circular reference.

## API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/student` | List all students |
| GET | `/api/student/{id}` | Get one student |
| POST | `/api/student` | Create a student (rejects duplicate QR codes) |
| PUT | `/api/student/{id}` | Update a student |
| DELETE | `/api/student/{id}` | Delete a student |
| GET | `/api/authorization` | List all authorization windows |
| POST | `/api/authorization` | Create a window (validates student exists, end > start) |
| PUT | `/api/authorization/{id}` | Update a window |
| DELETE | `/api/authorization/{id}` | Delete a window |
| GET | `/api/gate/students` | List students (gate-context convenience endpoint) |
| POST | `/api/gate/scan` | **Core endpoint** — submit a scan, get authorized/unauthorized result |
| GET | `/api/alert` | List all alerts |
| GET | `/api/alert/{id}` | Get one alert |
| DELETE | `/api/alert/{id}` | Delete an alert |

## Setup

1. Update the connection string in `appsettings.json` if needed.
2. Run migrations:
   ```
   Update-Database
   ```
   (or `dotnet ef database update` from a terminal)
3. `dotnet run`, then open `/swagger` to explore and test the API.

Seed data includes 8 students with pre-assigned QR codes (see `AppDbContext.OnModelCreating`).

## Manual Test Coverage

The following scenarios were exercised end-to-end via Swagger and confirmed against console/SQL logs:

- ✅ Authorized scan (active window) → `200`, no alert created
- ✅ Unauthorized scan (no window) → `200`, `Alert` row created, notification logged
- ✅ Scan with unrecognized QR code → `404`, no crash
- ✅ Create authorization for nonexistent student → `404`
- ✅ Create authorization with invalid time range → `400`
- ✅ Create student with duplicate QR code → `409`

## Possible Next Steps

- Automated xUnit test suite for the authorization-window matching logic (boundary timestamps, overlapping windows)
- Real email/SMS implementation of `IAlertNotificationService`
- Authentication/authorization on the API itself (currently open — fine for a local demo, not for production)
- A small frontend or simulated scanner client to demo the flow without Swagger
