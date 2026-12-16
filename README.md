# GBG Employee Task Management System

<p align="center">
  <img src="assets/GBG-Employee-Task-Management-System.png" alt="GBG Employee Task Management System" width="100%">
</p>

A role-based ASP.NET Core MVC web application for managing employees, departments, and task assignments within an organization. Built with .NET 8, Entity Framework Core, SQL Server, and ASP.NET Core Identity.

## Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [User Roles & Permissions](#user-roles--permissions)
- [Technology Stack](#technology-stack)
- [Architecture Overview](#architecture-overview)
- [Getting Started](#getting-started)
- [Security Notes & Known Limitations](#security-notes--known-limitations)
- [Future Improvements](#future-improvements)

## Overview

The GBG Employee Task Management System is an internal portal enabling organizations to manage employees, departments, and task assignments through a web interface. It supports three user roles â€” Admin, Manager, and Employee â€” each with a dedicated workspace and scoped permissions. Administrators manage the full organization (employees, managers, departments) and have visibility into all tasks and activity logs. Managers oversee their direct reports, assign tasks, and monitor team progress. Employees view their own profile, track assigned tasks, and update task status.

## Key Features

- Employee management (CRUD; Admin only)
- Manager management and direct-report oversight (Admin creates; Manager views own reports)
- Department management (CRUD; Admin only; deletion blocked if employees assigned)
- Task assignment and tracking (Admin/Manager create; Employees view own tasks only)
- Task status updates with server-side ownership enforcement
- Employee profile with task progress and pagination
- Manager dashboard with team completion statistics and quick actions
- Activity logs audit trail (Admin only)
- ASP.NET Core Identity login/register; role determined by email suffix (`@Employee.com`, `@Manager.com`)
- Role-aware sidebar and topbar navigation that adapt dynamically
- Dark/light mode persisted in browser localStorage
- Responsive layout with collapsible mobile sidebar drawer
- AJAX forms submitting asynchronously with inline JSON success/error feedback
- Client-side filtering on manager, task, and log lists without server round-trips

## User Roles & Permissions

| Feature | Admin | Manager | Employee |
|---------|-------|---------|----------|
| View all employees / managers | âœ… | âŒ | âŒ |
| Create employees / managers | âœ… | âŒ | âŒ |
| View all tasks | âœ… | âŒ | âŒ |
| Create tasks for any employee | âœ… | âŒ | âŒ |
| View activity logs | âœ… | âŒ | âŒ |
| View own profile and tasks | âŒ | âŒ | âœ… |
| View own direct reports' tasks | âŒ | âœ… (server-verified) | âŒ |
| Create tasks for direct reports | âŒ | âœ… (server-verified) | âŒ |
| Update own task status | âŒ | âœ… (own direct reports' tasks) | âœ… (own tasks only) |

## Technology Stack

| Layer | Technology | Version |
|-------|-----------|---------|
| Framework | ASP.NET Core MVC | .NET 8 |
| Language | C# | Latest (nullable enabled) |
| Data Access | Entity Framework Core | 8.0.19 |
| Database Provider | SQL Server | 8.0.19 |
| Authentication | ASP.NET Core Identity | 8.0.19 |
| Logging | Serilog (Console, File) | 9.0.0 |
| CSS Framework | Bootstrap 5 | Bundled |
| Icons | Bootstrap Icons | 1.11.3 |
| JavaScript | jQuery + jQuery Validation | Bundled |
| Font | Plus Jakarta Sans | Google Fonts |
| Architecture | Traditional 3-Tier Layered | task â†’ BLL â†’ DAL |

## Architecture Overview

The application uses a traditional 3-Tier Layered Architecture with Repository + Unit of Work pattern. It is **not** Clean Architecture.

- **Presentation** (`task`): Controllers, Razor Views, middleware, routing, DI in `Program.cs`.
- **Business Logic** (`BLL`): Service interfaces + implementations; helpers `FileHelper` and `LogHelper`.
- **Data Access** (`DAL`): `websiteContext : IdentityDbContext<User>`; Fluent API configurations; Repositories and `UnitOfWork`; single migration (`20251026131846_last`).

```mermaid
graph TD
    Browser[Browser / User] -->|HTTP| MVC[ASP.NET Core MVC Controllers]
    MVC -->|Auth + AuthZ| Identity[ASP.NET Core Identity]
    MVC --> BLL[BLL Service Layer]
    BLL --> UoW[Unit of Work]
    UoW --> Repo[Repositories]
    Repo --> EF[Entity Framework Core]
    EF --> DB[(SQL Server)]
    MVC -->|Razor Views| View[UI]
    style BLL fill:#e1f5fe
    style DAL fill:#fff3e0
    style MVC fill:#f3e5f5
    style DB fill:#e8f5e9
```

## Getting Started

- **.NET 8.0 SDK** required
- SQL Server instance needed

```bash
git clone https://github.com/abdelrahman-MohamedFathi/GBG-Employee-Task-Management-System.git
cd GBG-Employee-Task-Management-System
dotnet ef database update --project DAL --startup-project task
dotnet run --project task
```

Navigate to `/User/Login` to sign in. Register at `/User/Register`; email suffix assigns role (`@Employee.com` â†’ Employee, `@Manager.com` â†’ Manager).

## Security Notes & Known Limitations

- **Default credentials**: Seeded Admin account and auto-generated employee/manager passwords are predictable and weak. **Must be replaced** before any shared or production deployment.
- **Email-suffix role assignment**: Self-registration assigns roles based on email domain. Any user registering with `@Manager.com` becomes a Manager.
- **Application security**: The application implements authentication and role-based authorization, but requires additional security hardening before production deployment. Missing protections include no rate limiting, no 2FA, no account lockout beyond Identity defaults, and no HTTPS enforcement in code.
- **No automated tests**: No unit, integration, or UI test projects exist.

## Future Improvements

- Restrict manager creation to admin invitations instead of email-suffix self-registration
- Implement password complexity, account lockout, and 2FA
- Add task due dates, priorities, and categories
- Add file attachments to tasks beyond profile images
- Parameterize connection string via environment variables or user secrets
