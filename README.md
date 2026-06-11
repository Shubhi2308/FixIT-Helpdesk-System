# FixIt — Enterprise IT Helpdesk & Ticketing System

FixIt is a real-time IT helpdesk platform built with ASP.NET Core 8 and React 18. It supports ticket lifecycle management, SLA monitoring, real-time updates via SignalR, analytics dashboards, and file attachments.

## Architecture

```mermaid
flowchart TB
    subgraph Client["React 18 Frontend"]
        UI[Pages & Components]
        RQ[React Query]
        CTX[Auth / Toast / Notification Context]
        SR[SignalR Client]
    end

    subgraph API["ASP.NET Core 8 API"]
        CTRL[Controllers]
        SVC[Services]
        REPO[Repositories]
        HUB[TicketHub]
        HF[Hangfire SLA Job]
    end

    subgraph Data["SQL Server"]
        EF[EF Core]
        SP[Stored Procedures]
        IV[Indexed Views]
    end

    UI --> RQ --> CTRL
    CTX --> UI
    SR <--> HUB
    CTRL --> SVC --> REPO --> EF --> Data
    HF --> SVC
    SVC --> HUB
```

### Layered backend

```
Controllers → Services → Repositories → EF Core → SQL Server
```

| Layer | Responsibility |
|-------|----------------|
| Controllers | HTTP routing, auth policies, DTO responses |
| Services | Business logic, validation orchestration, SignalR broadcasts |
| Repositories | Database access only |
| Entities | EF Core domain models (never exposed to frontend) |

## Project Structure

```
FixIt_System/
├── backend/          ASP.NET Core 8 Web API
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── Interfaces/
│   ├── DTOs/
│   ├── Entities/
│   ├── Mappings/
│   ├── Data/Seed/    DbInitializer, DataSeeder
│   ├── Middleware/
│   ├── SignalR/
│   ├── BackgroundJobs/
│   └── Helpers/
├── frontend/         React 18 + Vite + Tailwind
└── FixIt.sln
```

## Tech Stack

| Layer    | Technology |
|----------|------------|
| Backend  | ASP.NET Core 8, EF Core, Identity, JWT, SignalR, Hangfire, FluentValidation, AutoMapper |
| Frontend | React 18, Vite, Tailwind CSS, React Query, Recharts, SignalR client |
| Database | SQL Server |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB or full instance)

## Getting Started

### 1. Database Setup

Update the connection string in `backend/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FixItDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Backend

```bash
cd backend
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

API runs at `http://localhost:5000` — Swagger at `/swagger`.

After migration, run stored procedures and indexed views:

```bash
sqlcmd -S localhost -d FixItDb -i Scripts/02_StoredProcedures.sql
sqlcmd -S localhost -d FixItDb -i Scripts/03_IndexedViews.sql
```

#### Demo seed data (Development)

In `appsettings.Development.json`, `SeedData:Enabled` is `true`. On first startup the app seeds:

- **100 users** (70 Employee, 25 Agent, 5 Supervisor)
- **500 tickets** with comments, audit logs, and sample attachments
- Default password for all demo users: **`FixIt@2024`**

| Account | Email | Role |
|---------|-------|------|
| Employee | `user001@fixit.com` | Employee |
| Agent | `user071@fixit.com` | Agent |
| Supervisor | `user096@fixit.com` | Supervisor |

Set `SeedData:Enabled` to `false` to skip re-seeding on subsequent runs (seed is skipped automatically once 500+ tickets exist).

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at `http://localhost:5173` (proxies `/api` and `/hubs` to the backend).

## Features

- JWT authentication with refresh token rotation
- Role-based access (Employee, Agent, Supervisor)
- Full ticket CRUD with status workflow and audit trail
- Real-time comments, status updates, assignments, and notifications (SignalR)
- SLA engine with Hangfire (5-minute breach checks, auto-escalation)
- Analytics dashboard and reports (KPIs, charts, agent performance)
- File attachments on tickets (upload / download)
- User profile page

## Phase 7 — Completed

- [x] `AttachmentController` — upload, list, download
- [x] `AttachmentService` + `AttachmentRepository` with role-based access
- [x] File storage under `wwwroot/uploads/{ticketId}/`
- [x] `DataSeeder` — 100 users, 500 tickets, comments, audit logs, sample attachments
- [x] `AttachmentPanel` on ticket detail page
- [x] `/profile` page with account info and role descriptions
- [x] README with architecture diagram and demo credentials

## Attachment API Endpoints

| Method | Endpoint | Policy | Description |
|--------|----------|--------|-------------|
| POST | `/api/attachment/ticket/{id}` | Employee | Upload file (max 10 MB) |
| GET | `/api/attachment/ticket/{id}` | Employee | List attachments for ticket |
| GET | `/api/attachment/{id}/download` | Employee | Download attachment file |

Allowed extensions: `.jpg`, `.jpeg`, `.png`, `.pdf`, `.txt`, `.zip`

## Report API Endpoints

| Method | Endpoint | Policy | Description |
|--------|----------|--------|-------------|
| GET | `/api/report/dashboard-kpis` | Agent | KPI summary cards |
| GET | `/api/report/ticket-statistics` | Agent | Chart data (daily, category, status, resolution) |
| GET | `/api/report/agent-performance` | Supervisor | Agent metrics table + chart |

## SignalR Events

| Event | Scope | Trigger |
|-------|-------|---------|
| `ReceiveComment` | Ticket group | New comment posted |
| `ReceiveStatusUpdate` | Ticket group | Status changed / closed |
| `ReceiveAssignment` | Ticket group | Ticket assigned |
| `ReceiveNotification` | User | Any notification created |
| `ReceiveSlaEscalation` | Ticket group | SLA breach escalation |

## Ticket API Endpoints

| Method | Endpoint | Policy | Description |
|--------|----------|--------|-------------|
| POST | `/api/tickets` | Employee | Create ticket |
| GET | `/api/tickets` | Employee | List tickets (filtered, paginated) |
| GET | `/api/tickets/{id}` | Employee | Get ticket with audit history |
| GET | `/api/tickets/breached` | Agent | List SLA-breached tickets |
| PUT | `/api/tickets/{id}/status` | Agent | Update ticket status |
| PUT | `/api/tickets/{id}/assign` | Agent | Assign ticket to agent |
| PUT | `/api/tickets/{id}/close` | Agent | Close resolved ticket |
| GET | `/api/category` | Employee | List categories |
| GET | `/api/category/agents` | Agent | List assignable agents |

## Auth API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | Public | Register new employee |
| POST | `/api/auth/login` | Public | Login and receive tokens |
| POST | `/api/auth/refresh-token` | Public | Rotate access/refresh tokens |
| POST | `/api/auth/logout` | Bearer | Revoke refresh token |
| GET | `/api/auth/me` | Bearer | Get current user profile |

## Database Schema

| Table | Description |
|-------|-------------|
| ApplicationUsers | Extended Identity users |
| Tickets | Helpdesk tickets |
| Categories | Ticket categories (8 seeded) |
| Comments | Ticket comments |
| Attachments | File attachments |
| Notifications | User notifications |
| AuditLogs | Status change audit trail |
| SLARules | SLA hours per priority (4 seeded) |
| RefreshTokens | JWT refresh tokens |

## Ticket Lifecycle

```
Open → In Progress → Pending → Resolved → Closed
```

## Roles

| Role | Access |
|------|--------|
| Employee | Create tickets, track progress, comment, upload attachments |
| Agent | Manage queue, assign tickets, change status, internal notes, reports |
| Supervisor | SLA monitoring, escalations, agent performance analytics |

## Other URLs

| URL | Description |
|-----|-------------|
| `/swagger` | API documentation (Development) |
| `/hangfire` | Hangfire dashboard (SLA jobs) |
| `/hubs/ticket` | SignalR hub endpoint |

## License

Proprietary — FixIt Enterprise Helpdesk System
