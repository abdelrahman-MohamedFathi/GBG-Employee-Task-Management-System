# GBG Employee Task Management System — Role & Authorization Audit Report

**Audit Type:** Comprehensive Read-Only Role, Authorization & Security Audit  
**Target Repository:** `c:\Users\t\source\repos\task` (ASP.NET Core MVC .NET 8 — 3-Tier: `task` / `BLL` / `DAL`)  
**Roles Audited:** `Admin`, `Manager`, `Employee` (plus `Anonymous / Unauthenticated`)  
**Audit Date:** 2026-12-16  

---

## Section 1 — Executive Summary

### Overall Authorization Architecture

The GBG Employee Task Management System implements **ASP.NET Core Identity** with cookie-based authentication (`AddIdentity<User, IdentityRole>()`) and three static roles seeded at startup (`Admin`, `Manager`, `Employee`) in `DAL/Context/DbInitializer.cs:16-23`.

Authorization is enforced **exclusively in the Presentation Layer (`task`)** using:
1. **Declarative RBAC** via `[Authorize]` and `[Authorize(Roles = "...")]` attributes on MVC controllers and actions.
2. **Imperative ownership/relationship checks** in two controllers:
   - `EmployeeController.CanAccessEmployeeTasks(int targetEmployeeId)` (`task/Controllers/EmployeeController.cs:271-296`) — enforces `Admin` (all), `Manager` (direct reports only), and `Employee` (own records only).
   - Inline manager ownership checks inside `AssignTaskController.CreateEmplyeeTask` GET and POST (`task/Controllers/AssignTaskController.cs:56-64, 87-95`).
3. **Navigation-level route allowlisting** via `NavigationContextService` (`task/Services/NavigationContextService.cs:10-259`), which validates `returnUrl` parameters against role-specific route tables (`AdminAllowedRoutes`, `ManagerAllowedRoutes`, `EmployeeAllowedRoutes`, `PublicAllowedRoutes`) to prevent open redirects and cross-role redirect loops.
4. **Conditional UI rendering** in `_SidebarNav.cshtml`, `_Layout.cshtml`, `Home/Index.cshtml`, and `Home/AccessDenied.cshtml`.

The **Business Logic Layer (`BLL`)** and **Data Access Layer (`DAL`)** perform **zero authorization or ownership checks**; they trust the calling controller completely.

### Current Security & Authorization Condition

- **Strengths:**
  - Server-side role checks (`[Authorize(Roles = ...)]`) are present on all protected controllers (`EmployeeController`, `ManagerController`, `DepartmentController`, `AssignTaskController`, `ActivityLogController`).
  - **Direct-report isolation for Managers** and **self-only isolation for Employees** are properly enforced server-side on `Employee/Tasks`, `Employee/EditTask` (GET & POST), `AssignTask/CreateEmplyeeTask` (GET & POST), `Manager/MyProfile`, and `Employee/MyProfile`. Changing route IDs or posting another employee's `EmployeeId` is blocked server-side with `403 Forbid` (and `EmployeeController.EditTask` overwrites `task.EmployeeId = existingTask.EmployeeId`).
  - `NavigationContextService` robustly blocks open redirects, protocol-relative URLs, path traversal, and redirects to destructive endpoints.
- **Critical & High-Risk Weaknesses:**
  - **Public self-registration grants the `Manager` role to anyone** whose email contains the substring `@Manager` (`UserController.cs:106-143`), enabling immediate unauthenticated privilege escalation.
  - **Hardcoded Admin, Manager, and Employee credentials** are embedded directly in `Views/User/Login.cshtml:31-58, 76, 85` (with Admin credentials pre-filled in the HTML inputs).
  - **Employees can overwrite task `Title` and `Description`** on `Employee/EditTask` despite the UI labeling the action `"Update Status"` (`EmployeeController.cs:216-250`, `Views/Employee/EditTask.cshtml:186-220`).
  - **CSRF protection (`[ValidateAntiForgeryToken]`) is missing** on 9 out of 11 state-changing endpoints (only `Employee/Delete` and `Department/Delete` validate anti-forgery tokens), and `User/Logout` accepts `GET`.
  - **Direct EF Core entity binding** across POST actions introduces over-posting / mass-assignment risks.
  - **`ConfigureApplicationCookie` is registered before `AddIdentity`** (`task/Program.cs:78-87`), causing `AddIdentity` to overwrite `LoginPath` and `AccessDeniedPath` back to the non-existent defaults `/Account/Login` and `/Account/AccessDenied`.

---

## Section 2 — Role Permissions Matrix

Legend:
- **Allowed** — Role can perform action on all applicable records.
- **Restricted** — Denied server-side (403 Forbidden / Access Denied).
- **Own Data Only** — Permitted only for the authenticated user's own `Employee` record / assigned tasks.
- **Direct Reports Only** — Permitted only for `Employee` records where `targetEmployee.ManagerId == currentManager.EmployeeId`.
- **Not Implemented** — No endpoint/workflow exists in the application.

| Feature / Action | Admin | Manager | Employee | Server-Side Enforcement Location |
|---|---|---|---|---|
| **View Home / Landing Page** | Allowed | Allowed | Allowed | `HomeController.Index` (no `[Authorize]` — also public) |
| **View Privacy Page** | Allowed | Allowed | Allowed | `HomeController.Privacy` (no `[Authorize]` — also public) |
| **View Role Dashboard** | Allowed (`Home/Index`) | Own Data Only (`Manager/MyProfile`) | Own Data Only (`Employee/MyProfile`) | `ManagerController.cs:40`, `EmployeeController.cs:43` |
| **View All Employees** | Allowed | Restricted | Restricted | `EmployeeController.cs:63` (`[Authorize(Roles = "Admin")]`) |
| **Search Employees by ID** | Allowed | Restricted | Restricted | `EmployeeController.cs:63-68` |
| **Create Employee** | Allowed | Restricted | Restricted | `EmployeeController.cs:73, 85` |
| **Edit Employee** | Allowed | Restricted | Restricted | `EmployeeController.cs:106, 137` |
| **Delete Employee** | Allowed | Restricted | Restricted | `EmployeeController.cs:256` (`[HttpPost]`, `[ValidateAntiForgeryToken]`) |
| **View Employee's Department** | Allowed | Restricted | Restricted | `EmployeeController.cs:160` |
| **View All Managers** | Allowed | Restricted | Restricted | `ManagerController.cs:53` |
| **Create Manager** | Allowed | Restricted | Restricted | `ManagerController.cs:72, 82` |
| **Edit Manager** | Not Implemented | Not Implemented | Not Implemented | No action in `ManagerController` *(Note: Admin could hit `Employee/Edit/{managerId}` directly)* |
| **Delete Manager** | Not Implemented | Not Implemented | Not Implemented | Commented out in `ManagerRepository.cs:68-72`; disabled in UI *(Note: Admin could POST to `Employee/Delete/{managerId}`)* |
| **View Manager's Direct Reports (`Manager/ViewEmployees`)** | Allowed | Restricted | Restricted | `ManagerController.cs:61` (`[Authorize(Roles = "Admin")]`) |
| **View Own Direct Reports (on Dashboard)** | Restricted | Direct Reports Only | Restricted | `ManagerController.cs:40-49` (`ManagerRepository.GetManagerByUserId`) |
| **View Departments** | Allowed | Restricted | Restricted | `DepartmentController.cs:12` (controller-level `[Authorize(Roles = "Admin")]`) |
| **Manage Departments (Create / Edit / Delete)** | Allowed | Restricted | Restricted | `DepartmentController.cs:12, 44-123` |
| **View All Tasks (`AssignTask/Index`)** | Allowed | Restricted | Restricted | `AssignTaskController.cs:40` |
| **View Tasks for Specific Employee (`Employee/Tasks`)** | Allowed | Direct Reports Only | Own Data Only | `EmployeeController.cs:177-181`, `CanAccessEmployeeTasks` (`:271-296`) |
| **Create & Assign Tasks (`AssignTask/CreateEmplyeeTask`)** | Allowed | Direct Reports Only | Restricted | `AssignTaskController.cs:50, 56-64, 77, 87-95` |
| **Edit Task Details (Title & Description)** | Allowed | Direct Reports Only | **Own Data Only** *(Unintended)* | `EmployeeController.cs:192, 215-250`, `CanAccessEmployeeTasks` |
| **Update Task Status** | Allowed | Direct Reports Only | Own Data Only | `EmployeeController.cs:192, 215-250`, `CanAccessEmployeeTasks` |
| **Delete Tasks** | Not Implemented | Not Implemented | Not Implemented | `AssignTaskRepository.DeleteTask` (`:55-63`) exists in DAL only; not exposed in BLL/Controller |
| **View Activity Logs** | Allowed | Restricted | Restricted | `ActivityLogController.cs:7` (`[Authorize(Roles = "Admin")]`) |
| **View Own Profile** | Not Implemented | Own Data Only (`Manager/MyProfile`) | Own Data Only (`Employee/MyProfile`) | `ManagerController.cs:40`, `EmployeeController.cs:43` |
| **Manage / Edit Own Profile** | Not Implemented | Not Implemented | Not Implemented | No self-service profile edit or password change actions exist |
| **Self-Registration (`User/Register`)** | Allowed (Public) | Allowed (Public) | Allowed (Public) | `UserController.cs:78-158` (no `[Authorize]`; creates `Employee` or `Manager`) |
| **Login / Logout** | Allowed | Allowed | Allowed | `UserController.cs:34-73, 163-167` |

---

## Section 3 — Controller & Action Inventory

Default routing in `task/Program.cs:152-160`:
- Route `"Login"`: `{controller=User}/{action=Login}/{id?}`
- Route `"Default"`: `{controller}/{action}/{id?}` with `defaults: { action = "Index" }` and `constraints: { Id = new IntRouteConstraint() }`.

### 1. `UserController` (`task/Controllers/UserController.cs`) — Controller `[Authorize]`: **None**

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `Login(string? returnUrl)` | GET | `/`, `/User/Login` | Anonymous / All | None | N/A (Public) | Topbar/Sidebar "Log In", `Views/User/Login.cshtml` |
| `Login(string _Email, string _Password, string? returnUrl)` | POST | `/User/Login` | Anonymous / All | Valid credentials; validates `returnUrl` via `NavigationContextService` | Yes (Password check via `SignInManager`) | `Views/User/Login.cshtml` form |
| `Register()` | GET | `/User/Register` | Anonymous / All | None | N/A (Public) | Sidebar / Login "Register Now", `Views/User/Register.cshtml` |
| `Register(FirstName, LastName, Email, Password, ConfirmPassword)` | POST | `/User/Register` | Anonymous / All | Email contains `@Employee` or `@Manager` (case-sensitive) | **Weak** (Self-assigns `Manager`/`Employee` role!) | `Views/User/Register.cshtml` form |
| `Logout()` | GET (any) | `/User/Logout` | Anonymous / All | None | No `[HttpPost]`, no CSRF token | Sidebar footer & topbar dropdown "Logout" |

### 2. `HomeController` (`task/Controllers/HomeController.cs`) — Controller `[Authorize]`: **None**

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `Index()` | GET (any) | `/Home/Index` | Anonymous / All | None | N/A (Public) | Sidebar "Home", Login default redirect |
| `Privacy()` | GET (any) | `/Home/Privacy` | Anonymous / All | None | N/A (Public) | Sidebar "Privacy" |
| `Error()` | GET (any) | `/Home/Error` | Anonymous / All | None | N/A (Public) | `UseExceptionHandler` / `ErrorHandlingMiddleware` |
| `AccessDenied()` | GET (any) | `/Home/AccessDenied` | Anonymous / All | None | N/A (Public) | Intended `AccessDeniedPath` (broken by `Program.cs` ordering) |

### 3. `EmployeeController` (`task/Controllers/EmployeeController.cs`) — Controller `[Authorize]`: `[Authorize]` (Line 17)

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `MyProfile(int page = 1)` | GET (any) | `/Employee/MyProfile` | `Employee` | Own `Employee` row matched via `_userManager.GetUserId(User)`; redirects to `Home/Index` if null | Yes (`:43-50`) | Sidebar / Topbar "My Profile & Tasks", `Home/Index` CTA |
| `Index(int? searchId)` | GET | `/Employee/Index` | `Admin` | None (returns all where `IsManager == false`) | Yes (`:63`) | Sidebar "Employees", `Home/Index` "Manage Employees" |
| `Create(string? returnUrl)` | GET | `/Employee/Create` | `Admin` | None | Yes (`:73`) | `Views/Employee/Index.cshtml` "Add Employee" |
| `Create(Employee emp)` | POST | `/Employee/Create` | `Admin` | Forces `emp.IsManager = false`, creates Identity user + `Employee` role | Yes (`:85`), **No CSRF token** | AJAX `FormData` POST in `Views/Employee/Create.cshtml:300` |
| `Edit(int id, string? returnUrl)` | GET | `/Employee/Edit/{id}` | `Admin` | None (Note: `GetEmployeeById` does not filter `IsManager == false`) | Yes (`:106`) | `Views/Employee/Index.cshtml` "Edit" button |
| `Edit(Employee emp, [FromRoute] int id)` | POST | `/Employee/Edit/{id}` | `Admin` | Route `id` overwrites `emp.EmployeeId`; preserves `ImagePath`, `UserId`, `IsManager` | Yes (`:137`), **No CSRF token** | AJAX `FormData` POST in `Views/Employee/Edit.cshtml:313` |
| `ViewDepartment(int id, string? returnUrl)` | GET | `/Employee/ViewDepartment/{id}` | `Admin` | None | Yes (`:160`) | `Views/Employee/Index.cshtml` "Dept" button |
| `Tasks(int id, string? returnUrl)` | GET | `/Employee/Tasks/{id}` | `Admin`, `Manager`, `Employee` | `CanAccessEmployeeTasks(id)`: Admin=all, Manager=direct report (`ManagerId == currentManager.EmployeeId`), Employee=own (`UserId == currentUserId`) | Yes (`:177-181, 271-296`) | `Employee/Index` "Tasks", `Manager/MyProfile` & `Manager/ViewEmployees` "View Tasks", `AssignTask/Index` "Employee Tasks" |
| `EditTask(int id, string? returnUrl)` | GET | `/Employee/EditTask/{id}` | `Admin`, `Manager`, `Employee` | `CanAccessEmployeeTasks(task.EmployeeId)` | Yes (`:192, 200-201`) | `Employee/MyProfile` "Update Status", `Employee/Tasks` "Edit" |
| `EditTask(AssignTask task, string? returnUrl)` | POST | `/Employee/EditTask` | `Admin`, `Manager`, `Employee` | `CanAccessEmployeeTasks(existingTask.EmployeeId)`; overwrites `task.EmployeeId = existingTask.EmployeeId` | Partial (`:215-229`) — **Does not restrict `Title`/`Description` for `Employee`; no CSRF token** | Standard form POST in `Views/Employee/EditTask.cshtml:186` |
| `Delete(int id, string? returnUrl)` | POST | `/Employee/Delete` | `Admin` | None (`GetEmployeeById` does not filter `IsManager == false`; does not delete Identity `User`) | Yes (`:254-256`, `[ValidateAntiForgeryToken]`) | `Views/Employee/Index.cshtml:460` Delete form |

### 4. `ManagerController` (`task/Controllers/ManagerController.cs`) — Controller `[Authorize]`: `[Authorize]` (Line 13)

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `MyProfile()` | GET | `/Manager/MyProfile` | `Manager` | Own `Employee` row where `UserId == userId && IsManager == true`; includes only direct reports (`e.Employees`) | Yes (`:40-48`, `ManagerRepository.cs:22-32`) | Sidebar / Topbar "Manager Dashboard", `Home/Index` CTA |
| `Index()` | GET | `/Manager/Index` | `Admin` | None (all where `IsManager == true`) | Yes (`:53`) | Sidebar "Managers" |
| `ViewEmployees(int id, string? returnUrl)` | GET | `/Manager/ViewEmployees/{id}` | `Admin` | None (loads employees where `ManagerId == id`) | Yes (`:61`) | `Views/Manager/Index.cshtml:120` "View Employees" |
| `Create(string? returnUrl)` | GET | `/Manager/Create` | `Admin` | None | Yes (`:72`) | `Views/Manager/Index.cshtml:57` "Add Manager" |
| `Create(Employee manager)` | POST | `/Manager/Create` | `Admin` | Forces `manager.IsManager = true`, creates Identity user + `Manager` role | Yes (`:82`), **No CSRF token** | AJAX `FormData` POST in `Views/Manager/Create.cshtml:115` |

### 5. `DepartmentController` (`task/Controllers/DepartmentController.cs`) — Controller `[Authorize]`: `[Authorize(Roles = "Admin")]` (Line 12)

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `Index(int? searchId)` | GET | `/Department/Index` | `Admin` | None | Yes (`:12`) | Sidebar "Departments" |
| `Create(string? returnUrl)` | GET | `/Department/Create` | `Admin` | None | Yes (`:12`) | `Views/Department/Index.cshtml:56` "Add Department" |
| `Create(Department dept)` | POST | `/Department/Create` | `Admin` | None | Yes (`:12`), **No CSRF token** | AJAX POST in `Views/Department/Create.cshtml:89` |
| `Edit(int Id, string? returnUrl)` | GET | `/Department/Edit/{id}` | `Admin` | None | Yes (`:12`) | `Views/Department/Index.cshtml:117` "Edit" |
| `Edit(Department dept, string? returnUrl)` | POST | `/Department/Edit` | `Admin` | None | Yes (`:12`), **No CSRF token** | Standard form POST in `Views/Department/Edit.cshtml:38` |
| `Delete(int id, string? returnUrl)` | POST | `/Department/Delete/{id}` | `Admin` | Intended: block deletion if department has employees | Yes for role (`:12`, `[ValidateAntiForgeryToken]`); **Broken business check** (`GetDepartmentById` omits `.Include(d => d.Employees)`) | `Views/Department/Index.cshtml:125` Delete form |

### 6. `AssignTaskController` (`task/Controllers/AssignTaskController.cs`) — Controller `[Authorize]`: `[Authorize]` (Line 13)

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `Index()` | GET | `/AssignTask/Index` | `Admin` | None (returns all tasks across all employees) | Yes (`:40`) | Sidebar "All Tasks", `Home/Index` CTA |
| `CreateEmplyeeTask(int Id, string? returnUrl)` | GET | `/AssignTask/CreateEmplyeeTask/{id}` | `Admin`, `Manager` | If not `Admin`: target `emp.ManagerId == currentManager.EmployeeId`, else `Forbid()` | Yes (`:50, 56-64`) | `Manager/MyProfile:433`, `Manager/ViewEmployees:207`, `AssignTask/Index:134` |
| `CreateEmplyeeTask(AssignTask Task)` | POST | `/AssignTask/CreateEmplyeeTask` | `Admin`, `Manager` | If not `Admin`: target `emp.ManagerId == currentManager.EmployeeId`, else `Forbid()` | Yes (`:77, 87-95`), **No CSRF token** | AJAX POST in `Views/AssignTask/CreateEmplyeeTask.cshtml:190` |

### 7. `ActivityLogController` (`task/Controllers/ActivityLogController.cs`) — Controller `[Authorize]`: `[Authorize(Roles = "Admin")]` (Line 7)

| Action | HTTP | Route | Allowed Roles | Ownership Conditions | Server-Side Enforced | UI Entry Point |
|---|---|---|---|---|---|---|
| `Index()` | GET | `/ActivityLog/Index` | `Admin` | None (returns all `ActivityLogs` ordered by `CreatedAt` desc) | Yes (`:7`) | Sidebar "Activity Logs", Topbar dropdown, `Home/Index` CTA |

---

## Section 4 — Role-Specific Workflows

### A. Admin Workflow (Login → Logout)
1. **Login (`/User/Login`)**: Authenticates via `UserController.Login` (default seeded account `AdminTest@Admin.com`). Redirects to valid `returnUrl` or `/Home/Index`.
2. **Home (`/Home/Index`)**: Sees quick action buttons for **Manage Employees**, **All Tasks**, and **Activity Logs**. Sidebar exposes: `Home`, `Employees`, `Managers`, `Departments`, `All Tasks`, `Activity Logs`, and `Privacy`.
3. **Employee Management (`/Employee/Index`)**: Views all non-manager employees (`IsManager == false`), searches by `EmployeeId`, creates employees (`POST /Employee/Create` via AJAX — auto-generates `{FirstName}@Employee.com` and `{FirstName}@12345`), edits employees (`POST /Employee/Edit/{id}` via AJAX), inspects an employee's department (`/Employee/ViewDepartment/{id}`), views/edits any employee's tasks (`/Employee/Tasks/{id}`, `/Employee/EditTask/{id}`), and deletes employees (`POST /Employee/Delete`).
4. **Manager Management (`/Manager/Index`)**: Views all managers (`IsManager == true` and `ManagerId == null`), creates managers (`POST /Manager/Create` via AJAX — auto-generates `{FirstName}@Manager.com` and `{FirstName}@12345`), and views a manager's direct reports (`/Manager/ViewEmployees/{id}`), from which Admin can assign tasks or view tasks. Editing and deleting managers are not exposed in the UI (the Delete Manager link is disabled).
5. **Department Management (`/Department/Index`)**: Full CRUD — views departments with headcount and salary sums, searches by `DepartmentId`, creates (`POST /Department/Create` via AJAX), edits (`POST /Department/Edit`), and deletes (`POST /Department/Delete`).
6. **Task Management (`/AssignTask/Index`)**: Views all tasks with client-side search and status filtering, navigates to an employee's task list, assigns new tasks (`/AssignTask/CreateEmplyeeTask/{empId}`), and edits any task (`/Employee/EditTask/{taskId}`). Cannot delete tasks.
7. **Activity Logs (`/ActivityLog/Index`)**: Views all `ActivityLog` entries with client-side filtering (status, entity, operation, search text) and a toggle for developer columns (`Log ID`, `Controller`, `Action`, `Additional Data`).
8. **Logout (`/User/Logout`)**: Signs out via `SignInManager.SignOutAsync()` and redirects to `/User/Login`.

### B. Manager Workflow (Login → Logout)
1. **Login (`/User/Login`)**: Authenticates and redirects to valid `returnUrl` or `/Home/Index`. *(Note: Even though `NavigationContextService.GetRoleDefaultUrl` defines `/Manager/MyProfile` as the Manager default, `UserController.Login` always redirects to `Home/Index` when `returnUrl` is absent.)*
2. **Home (`/Home/Index`)**: Sees a single CTA button: **Open Manager Dashboard**. Sidebar exposes only `Manager Dashboard` (`/Manager/MyProfile`), `Home`, and `Privacy`.
3. **Manager Dashboard (`/Manager/MyProfile`)**:
   - Views personal info (Name, Manager ID, Email, Department, Monthly Salary, Direct Reports count).
   - Views aggregate team task KPIs (Total Tasks, Completed, Pending, overall Completion %).
   - Views the **My Direct Team** table (direct reports sorted by task completion rate), showing each employee's photo, name, ID, email, department, and progress bar.
4. **Assigning Tasks (`/AssignTask/CreateEmplyeeTask/{empId}`)**: Clicks **Add Task** for a direct report, fills `Title` and `Description` (hidden `Status = "Pending"`), and submits via AJAX. Server verifies `emp.ManagerId == currentManager.EmployeeId`.
5. **Viewing & Editing Direct Reports' Tasks (`/Employee/Tasks/{empId}` → `/Employee/EditTask/{taskId}`)**: Clicks **View Tasks** for a direct report, then clicks **Edit** on any task to update `Title`, `Description`, or `Status`. Server verifies `CanAccessEmployeeTasks`.
6. **Restricted Areas**: Cannot access `/Employee/Index`, `/Employee/Create`, `/Employee/Edit`, `/Employee/Delete`, `/Employee/ViewDepartment`, `/Manager/Index`, `/Manager/ViewEmployees`, `/Manager/Create`, `/Department/*`, `/AssignTask/Index`, `/ActivityLog/Index`, or any task/employee outside their direct reports.
7. **Logout (`/User/Logout`)**: Signs out and redirects to `/User/Login`.

### C. Employee Workflow (Login → Logout)
1. **Login (`/User/Login`)**: Authenticates and redirects to valid `returnUrl` or `/Home/Index`.
2. **Home (`/Home/Index`)**: Sees a single CTA button: **Open My Profile & Tasks**. Sidebar exposes only `My Profile & Tasks` (`/Employee/MyProfile`), `Home`, and `Privacy`.
3. **Employee Profile & Tasks (`/Employee/MyProfile`)**:
   - Views own personal info (Photo, Full Name, Employee ID, Email, Department, Manager Name, Monthly Salary).
   - Views own task progress KPIs (Completion Rate %, Total, Done, Pending).
   - Views own paginated task list (`My Tasks`).
4. **Updating Tasks (`/Employee/EditTask/{taskId}`)**: Clicks **Update Status** on a task row. Opens `EditTask.cshtml`, which currently allows editing **Title, Description, and Status** (not just Status). Server verifies `CanAccessEmployeeTasks` (`targetEmployee.UserId == currentUserId`) and pins `task.EmployeeId = existingTask.EmployeeId`.
5. **Direct URL Access to `/Employee/Tasks/{ownEmployeeId}`**: Not linked in the Employee UI, but explicitly allowed by `EmployeeController.Tasks` (`[Authorize(Roles = "Admin,Manager,Employee")]`) and `NavigationContextService.EmployeeAllowedRoutes` for the employee's own `EmployeeId`.
6. **Restricted Areas**: Cannot view/edit other employees' tasks, cannot create/assign tasks, cannot view departments/managers/activity logs, and cannot edit their own profile details.
7. **Logout (`/User/Logout`)**: Signs out and redirects to `/User/Login`.

---

## Section 5 — Authorization Gaps

| # | Gap Category | Mismatch Details | Evidence |
|---|---|---|---|
| 1 | **UI vs Controller (Employee Task Editing)** | `Employee/MyProfile.cshtml:371` labels the button **"Update Status"**, implying Employees should only change `Status`. However, `EditTask.cshtml:188-202` renders editable inputs for `Title` and `Description`, and `EmployeeController.EditTask` POST (`:216-250`) persists all three fields for Employees. | `Views/Employee/MyProfile.cshtml:371`, `Views/Employee/EditTask.cshtml:186-220`, `EmployeeController.cs:216-250` |
| 2 | **UI vs Controller (Manager Dashboard Missing Employee `Department` & `User`)** | `Views/Manager/MyProfile.cshtml:409-415` displays `@emp.User?.Email` and `@(emp.Department?.DepartmentName ?? "Not Assigned")` for each direct report, but `ManagerRepository.GetManagerByUserId` (`:24-31`) only includes `e.Employees` → `AssignedTasks`, not `e.Employees` → `Department` or `e.Employees` → `User`. Those columns render blank / `"Not Assigned"`. | `DAL/Repositories/ManagerRepository.cs:22-32`, `Views/Manager/MyProfile.cshtml:409-415` |
| 3 | **UI vs Controller vs DAL (Department Delete Guard)** | `Views/Department/Index.cshtml:123-145` disables the Delete button when `empCount > 0`. `DepartmentController.Delete` (`:112-118`) attempts to enforce this server-side via `dept.Employees?.Any()`, but `DepartmentRepository.GetDepartmentById` (`:31-34`) does **not** `.Include(d => d.Employees)`. Thus, `dept.Employees` is always empty, making the server-side check ineffective (relying solely on SQL FK constraints / crashing on delete). | `DepartmentController.cs:112-120`, `DAL/Repositories/DepartmentRepository.cs:31-34` |
| 4 | **UI vs Controller (`Manager/Index.cshtml` Disabled Delete Link)** | `Views/Manager/Index.cshtml:125-130` renders a disabled `<a asp-controller="Employee" asp-action="Delete" ...>` link. Meanwhile, `EmployeeController.Delete` (`:257-268`) does **not** verify `emp.IsManager == false`, meaning an Admin can still delete a Manager record by posting directly to `/Employee/Delete`. | `Views/Manager/Index.cshtml:125-130`, `EmployeeController.cs:257-268` |
| 5 | **UI vs Controller (`Employee/Tasks.cshtml` Phantom Form)** | `Views/Employee/Tasks.cshtml:228` wraps the tasks table in `<form asp-action="Tasks" method="post">`, but `EmployeeController.Tasks` only has `[HttpGet]` (`:176-178`). | `Views/Employee/Tasks.cshtml:228`, `EmployeeController.cs:176-187` |
| 6 | **Controller vs BLL / DAL (Zero Defense-in-Depth)** | All BLL services (`EmployeeService`, `ManagerService`, `AssignTaskService`, `DepartmentService`, `ActivityLogService`) and DAL repositories execute without any caller/role/ownership validation. Any future controller, API, or background caller invoking `BLL` methods bypasses authorization unless it manually replicates controller checks. | `BLL/Services/*.cs`, `DAL/Repositories/*.cs` |
| 7 | **UI vs Controller (`User/Register` Incomplete Employee Creation)** | `UserController.Register` (`:111-117, 130-136`) creates `new Employee { FirstName, LastName, UserId, IsManager }` without `DepartmentId` (a required FK to `Departments`) or `Salary` (range `1000..100000000`). Saving to SQL Server fails with a FK constraint violation on `DepartmentId = 0`, leaving an orphaned `AspNetUsers` record with the assigned role. | `UserController.cs:110-143`, `DAL/Models/Employee.cs:27-48` |
| 8 | **Middleware & Identity Configuration Order** | `Program.cs:78-87` calls `ConfigureApplicationCookie` **before** `AddIdentity`, so `LoginPath` (`/User/Login`) and `AccessDeniedPath` (`/Home/AccessDenied`) are overwritten by Identity defaults (`/Account/Login`, `/Account/AccessDenied`). Additionally, `ErrorHandlingMiddleware` (`Program.cs:140`) runs **after** `UseRouting()`, so mutating `context.Request.Path = "/Home/Error"` and calling `_next(context)` cannot re-route to `HomeController.Error`. | `task/Program.cs:78-87, 133-140`, `task/Middleware/ErrorHandlingMiddleware.cs:72-76, 99-102` |
| 9 | **Pagination Mismatch in `Employee/MyProfile`** | `EmployeeController.MyProfile` (`:52`) calculates `TotalPages` using `pageSize = 2`, while `Views/Employee/MyProfile.cshtml:340, 394` paginates using `pageSize = 3`. | `EmployeeController.cs:52-56`, `Views/Employee/MyProfile.cshtml:339-345, 394` |

---

## Section 6 — Security Findings

### Finding 1 — Public Self-Registration Privilege Escalation to `Manager` Role & Orphaned Account Creation
- **Severity:** **Critical**
- **Affected Controller & Action:** `UserController.Register` (`POST /User/Register`)
- **Exact File & Line:** `task/Controllers/UserController.cs:83-158`
- **Explanation:** `UserController.Register` is publicly accessible (no `[Authorize]`) and assigns roles purely by checking whether the user-supplied `Email` string contains `"@Manager"` or `"@Employee"` (`:106, 125`). There is no email verification, domain ownership check, admin approval, or invitation token. Furthermore, `_userManager.CreateAsync(user, Password)` (`:101`) executes **before** validating the email format (`:106-149`), so submitting any email without `@Employee`/`@Manager` still persists a valid Identity user in `AspNetUsers` with no role.
- **Realistic Exploitation Scenario:** An unauthenticated external attacker submits a registration request using any email containing `@Manager` (e.g., `attacker@Manager.anything`). The server immediately creates an `AspNetUsers` account, grants the `Manager` role, and signs the attacker in. Even if the subsequent `Employee` insert fails due to missing `DepartmentId`, the user account with the `Manager` role remains committed in `AspNetUsers`.
- **Recommended Fix:**
  1. Remove public self-registration for privileged roles (`Manager` / `Admin`), or restrict `Register` to `[Authorize(Roles = "Admin")]` since Admins already provision Employees and Managers via `Employee/Create` and `Manager/Create`.
  2. If public registration is required, assign only the lowest-privilege role (or a pending/unapproved state), validate email format **before** calling `CreateAsync`, and wrap `User` + `Employee` creation in a transaction or compensating rollback.

---

### Finding 2 — Hardcoded Admin, Manager, and Employee Credentials Exposed in Login View
- **Severity:** **Critical**
- **Affected View & Seed Code:** `Views/User/Login.cshtml`, `DAL/Context/DbInitializer.cs`
- **Exact File & Line:** `task/Views/User/Login.cshtml:31-58, 76, 85`; `DAL/Context/DbInitializer.cs:26-27`
- **Explanation:** The Login page embeds plaintext credentials for `Admin` (`AdminTest@Admin.com` / `Admin@12345`), `Manager` (`Abdelrahman@Manager.com` / `Abdelrahman@12345`), and `Employee` (`Abdelrahman@Employee.com` / `Abdelrahman@12345`) in HTML `data-email`/`data-password` attributes, and pre-fills the Admin email and password directly in the `<input value="...">` fields.
- **Realistic Exploitation Scenario:** Any unauthenticated user who opens `/User/Login` (or views the page source) obtains full Administrator access in one click.
- **Recommended Fix:** Remove all hardcoded credentials and quick-fill buttons from `Views/User/Login.cshtml` (or gate demo quick-fill strictly behind an explicit `IWebHostEnvironment.IsDevelopment()` + non-production configuration flag). Move seeded Admin credentials out of source code into User Secrets / environment variables.

---

### Finding 3 — Unauthorized Modification of Task `Title` and `Description` by Employees (+ Unvalidated `Status`)
- **Severity:** **High**
- **Affected Controller & Action:** `EmployeeController.EditTask` (`GET` & `POST /Employee/EditTask`)
- **Exact File & Line:** `task/Controllers/EmployeeController.cs:191-250`; `task/Views/Employee/EditTask.cshtml:186-220`
- **Explanation:** Although `EmployeeController.EditTask` correctly verifies `CanAccessEmployeeTasks(existingTask.EmployeeId)` and locks `task.EmployeeId = existingTask.EmployeeId`, it binds the entire `AssignTask` entity and passes it directly to `_assignTaskService.UpdateTask(task)` (`:240`). Employees can therefore overwrite the task's `Title` and `Description` (even though `MyProfile.cshtml:371` labels this workflow `"Update Status"`). Additionally, `task.Status` is never validated server-side against the allowed list (`Pending`, `In Progress`, `Completed`), allowing arbitrary status strings.
- **Realistic Exploitation Scenario:** An Employee assigned a task edits the `Title` and `Description` to alter or erase the manager's instructions, or submits an arbitrary `Status` string that breaks KPI calculations (`t.Status == "Completed"` / `"Pending"` / `"In Progress"`).
- **Recommended Fix:**
  1. Use a dedicated ViewModel (`EditTaskViewModel`) and enforce role-based field updates server-side: when `User.IsInRole("Employee")` (and not Admin/Manager), update **only** `existingTask.Status`, keeping `existingTask.Title` and `existingTask.Description` unchanged (and mark those fields `readonly` in the view for Employees).
  2. Validate `Status` against an explicit server-side allowlist (`Pending`, `In Progress`, `Completed`) or an `enum`.

---

### Finding 4 — Missing CSRF Protection (`[ValidateAntiForgeryToken]`) on State-Changing Actions & GET Logout
- **Severity:** **High**
- **Affected Controllers & Actions:**
  - `EmployeeController.Create` (`POST`, `:84-101`), `Edit` (`POST`, `:136-155`), `EditTask` (`POST`, `:214-250`)
  - `AssignTaskController.CreateEmplyeeTask` (`POST`, `:76-101`)
  - `DepartmentController.Create` (`POST`, `:87-97`), `Edit` (`POST`, `:57-71`)
  - `ManagerController.Create` (`POST`, `:81-100`)
  - `UserController.Login` (`POST`, `:40-73`), `Register` (`POST`, `:83-158`), `Logout` (`GET`, `:163-167`)
- **Exact File & Line:** Listed above across 5 controllers.
- **Explanation:** Only `EmployeeController.Delete` (`:255`) and `DepartmentController.Delete` (`:106`) enforce `[ValidateAntiForgeryToken]`. All AJAX forms (`Employee/Create`, `Employee/Edit`, `Manager/Create`, `Department/Create`, `AssignTask/CreateEmplyeeTask`) and standard forms (`Employee/EditTask`, `Department/Edit`, `User/Login`, `User/Register`) lack server-side anti-forgery verification. `UserController.Logout` accepts `GET` requests.
- **Realistic Exploitation Scenario:** If a logged-in Admin or Manager visits a malicious third-party website, that site can submit a forged cross-site POST request to create a new Manager/Employee, edit an Employee's salary/manager assignment, or assign/modify tasks using the victim's session cookie (subject to browser `SameSite` defaults, which do not protect against all cross-site scenarios or older/misconfigured clients). Any `<img>` tag pointing to `/User/Logout` can force-logout authenticated users.
- **Recommended Fix:** Register `AutoValidateAntiforgeryTokenAttribute` globally in `Program.cs` (`builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));`), include `@Html.AntiForgeryToken()` in all forms (and send the `RequestVerificationToken` header in AJAX calls), and change `UserController.Logout` to `[HttpPost]` with `[ValidateAntiForgeryToken]`.

---

### Finding 5 — Mass Assignment / Over-Posting via Direct EF Core Entity Model Binding
- **Severity:** **High**
- **Affected Controllers & Actions:**
  - `EmployeeController.Create(Employee emp)` (`:86`), `Edit(Employee emp, int id)` (`:138`), `EditTask(AssignTask task)` (`:216`)
  - `ManagerController.Create(Employee manager)` (`:83`)
  - `AssignTaskController.CreateEmplyeeTask(AssignTask Task)` (`:78`)
  - `DepartmentController.Create(Department dept)` (`:88`), `Edit(Department dept)` (`:58`)
- **Exact File & Line:** See above.
- **Explanation:** Every create/update POST action binds directly to EF Core domain entities (`Employee`, `AssignTask`, `Department`) instead of ViewModels/DTOs. Because `_context.*.Update(entity)` marks all columns modified, any omitted property is overwritten with its CLR default unless manually restored (this exact pattern previously caused `Employee.UserId` to be wiped to `NULL` on every employee edit), and any extra property included in the POST body (such as `Employee.EmployeeId`, `Employee.ManagerId` on `Manager/Create`, `AssignTask.Status` on `CreateEmplyeeTask`, or `AssignTask.AssignTaskId`) is bound by ASP.NET Core's model binder.
- **Realistic Exploitation Scenario:** A Manager posting to `AssignTask/CreateEmplyeeTask` can override the hidden `Status` field to `"Completed"` or inject an existing `AssignTaskId`. An Admin form submission or crafted request to `Manager/Create` can bind `ManagerId` or `ImagePath` unexpectedly.
- **Recommended Fix:** Replace direct entity parameters in all POST actions with explicit ViewModels/DTOs containing only the fields that role is allowed to submit, and map them onto the tracked entity fetched from the database.

---

### Finding 6 — `ConfigureApplicationCookie` Registered Before `AddIdentity` (Broken Login & AccessDenied Paths)
- **Severity:** **High**
- **Affected File & Line:** `task/Program.cs:78-87`
- **Explanation:** `builder.Services.ConfigureApplicationCookie(...)` (`:78-82`) sets `LoginPath = "/User/Login"` and `AccessDeniedPath = "/Home/AccessDenied"`. However, `builder.Services.AddIdentity<User, IdentityRole>()` is called **afterward** (`:85-87`). Internally, `AddIdentity` configures `IdentityConstants.ApplicationScheme` cookie options with the default paths `/Account/Login` and `/Account/AccessDenied`, overwriting the earlier configuration. Neither `/Account/Login` nor `/Account/AccessDenied` exists in this application.
- **Realistic Exploitation Scenario:** Unauthenticated users hitting a protected URL or authenticated users receiving a `403 Forbid` (such as a Manager accessing `/Employee/Index`) are redirected to `/Account/Login` or `/Account/AccessDenied` (404) instead of `/User/Login` or `/Home/AccessDenied`.
- **Recommended Fix:** Move `builder.Services.ConfigureApplicationCookie(...)` to **after** `builder.Services.AddIdentity<User, IdentityRole>(...)`.

---

### Finding 7 — Weak Password Policy & Predictable Auto-Generated User Passwords
- **Severity:** **Medium**
- **Affected Files & Lines:** `task/Program.cs:92-99`, `BLL/Services/EmployeeService.cs:137-138`, `BLL/Services/ManagerService.cs:135-136`
- **Explanation:**
  1. `IdentityOptions` weakens password requirements to `RequiredLength = 3`, `RequireLowercase = false`, `RequireUppercase = false`, `RequireNonAlphanumeric = false` (only `RequireDigit = true`), permitting passwords like `"111"`.
  2. `EmployeeService.CreateEmployeeWithUser` and `ManagerService.CreateManagerWithUser` generate deterministic credentials: `{FirstName}@Employee.com` / `{FirstName}@12345` and `{FirstName}@Manager.com` / `{FirstName}@12345`, with no forced password change on first login (and no password-change feature exists).
- **Realistic Exploitation Scenario:** Any employee who knows a colleague's or manager's first name (visible on `MyProfile` / `Manager/MyProfile`) can immediately log into their account using `{FirstName}@Manager.com` and `{FirstName}@12345`, achieving horizontal or vertical privilege escalation.
- **Recommended Fix:** Enforce a strong password policy (minimum 10–12 characters, mixed complexity), generate cryptographically random temporary passwords (or email invite/reset links), and implement a mandatory change-password workflow.

---

### Finding 8 — Broken Server-Side Deletion Guard on `DepartmentController.Delete`
- **Severity:** **Medium**
- **Affected Controller & Repository:** `DepartmentController.Delete`, `DepartmentRepository.GetDepartmentById`
- **Exact File & Line:** `task/Controllers/DepartmentController.cs:107-123`; `DAL/Repositories/DepartmentRepository.cs:31-34`
- **Explanation:** `DepartmentController.Delete` checks `if (dept == null || (dept.Employees?.Any() ?? false))` to prevent deleting departments with assigned employees. However, `DepartmentRepository.GetDepartmentById` does not `.Include(d => d.Employees)`, so `dept.Employees` is always empty.
- **Realistic Exploitation Scenario:** An Admin bypassing the disabled UI button via a direct POST to `/Department/Delete/{id}` bypasses the controller's guard and triggers an unhandled/logged FK constraint violation (or cascade deletion depending on DB schema configuration).
- **Recommended Fix:** Add `.Include(d => d.Employees)` in `DepartmentRepository.GetDepartmentById` (or add an explicit `HasEmployees(int departmentId)` query in `IDepartmentRepository`).

---

### Finding 9 — Unsafe File Name Handling in `FileHelper.UploadImage`
- **Severity:** **Medium**
- **Affected Helper:** `FileHelper.UploadImage`
- **Exact File & Line:** `BLL/Helpers/FileHelper.cs:14-44`
- **Explanation:** `FileName = $"{Guid.NewGuid()}_{file.FileName}"` (`:30`) uses the raw client-supplied `file.FileName` without calling `Path.GetFileName(...)` or sanitizing characters. Also, only the file extension is checked (`.jpg`, `.png`, `.jpeg`) without verifying file magic bytes/content.
- **Realistic Exploitation Scenario:** A crafted `FileName` containing path separators or special characters could cause unexpected path resolution or broken/malicious file paths under `wwwroot/Files/Images`.
- **Recommended Fix:** Generate a purely random filename using only the validated extension (e.g., `$"{Guid.NewGuid():N}{extension.ToLowerInvariant()}"`), validate image magic bytes, and never trust `file.FileName`.

---

### Finding 10 — Exception Detail Disclosure & Misordered `ErrorHandlingMiddleware`
- **Severity:** **Medium**
- **Affected Middleware & Startup:** `ErrorHandlingMiddleware`, `Program.cs`
- **Exact File & Line:** `task/Middleware/ErrorHandlingMiddleware.cs:72-76, 86-103`; `task/Program.cs:133-140`
- **Explanation:**
  1. `HandleExceptionAsync` (`:93`) returns `detail = ex.Message` in JSON responses unconditionally (even in Production), leaking internal exception/SQL details.
  2. `ErrorHandlingMiddleware` is registered **after** `UseRouting()`, `UseAuthentication()`, and `UseAuthorization()` (`Program.cs:133-140`). When it catches a 401/403/404/500 and sets `context.Request.Path = "/Home/Error"` followed by `await _next(context)`, routing has already completed, so the request does not re-route cleanly to `HomeController.Error`.
- **Realistic Exploitation Scenario:** Sending `Accept: application/json` to any endpoint that triggers an exception exposes internal exception messages (table names, column names, stack context).
- **Recommended Fix:** Move `ErrorHandlingMiddleware` **before** `UseRouting()` (or use built-in `app.UseStatusCodePagesWithReExecute("/Home/Error")` + `app.UseExceptionHandler("/Home/Error")`), and omit `ex.Message` from responses outside Development.

---

### Finding 11 — Account Enumeration & Disabled Lockout on `UserController.Login`
- **Severity:** **Medium**
- **Affected Controller & Action:** `UserController.Login` (`POST /User/Login`)
- **Exact File & Line:** `task/Controllers/UserController.cs:51-63`
- **Explanation:** `Login` returns distinct error messages `"User not found"` (`:54`) vs `"Invalid password"` (`:61`), enabling user/email enumeration. Additionally, `CheckPasswordSignInAsync(user, _Password, false)` (`:58`) passes `lockoutOnFailure: false`, disabling Identity's brute-force lockout protection.
- **Realistic Exploitation Scenario:** An attacker can enumerate valid employee/manager/admin emails and perform unlimited online password-guessing attempts without triggering account lockout.
- **Recommended Fix:** Return a generic `"Invalid email or password"` message for both cases, enable `lockoutOnFailure: true`, and configure Identity lockout options (`MaxFailedAccessAttempts`, `DefaultLockoutTimeSpan`).

---

### Finding 12 — Incomplete Type/Lifecycle Guards on `EmployeeController.Delete` & `AssignTaskController.CreateEmplyeeTask`
- **Severity:** **Low**
- **Affected Controllers & Services:** `EmployeeController.Delete` (`:257-268`), `EmployeeService.DeleteEmployee` (`:236-260`), `AssignTaskController.CreateEmplyeeTask` (`:51-101`)
- **Exact File & Line:** `task/Controllers/EmployeeController.cs:257-268`; `BLL/Services/EmployeeService.cs:236-260`; `task/Controllers/AssignTaskController.cs:51-101`
- **Explanation:**
  1. Deleting an employee via `EmployeeController.Delete` removes the `Employees` row, **but leaves the linked `AspNetUsers` Identity account active** — a terminated employee can still log in and hold their `Employee` role cookie.
  2. `EmployeeController.Delete` and `EmployeeController.Edit` do not check `!emp.IsManager`, so an Admin can directly edit/delete a Manager via `/Employee/Edit/{managerId}` or `/Employee/Delete`.
  3. `AssignTaskController.CreateEmplyeeTask` allows an Admin to assign tasks to a Manager (`IsManager == true`) since it does not check `!emp.IsManager`.
- **Realistic Exploitation Scenario:** After an Admin deletes an employee, the former employee can still authenticate into the portal using their existing credentials.
- **Recommended Fix:** In `DeleteEmployee`, also delete or lock out/disable the associated `AspNetUsers` record (and invalidate their security stamp). Explicitly enforce `!emp.IsManager` where only non-manager employees are intended.

---

### Finding 13 — Unauthenticated Access to `HomeController` & `NavigationContextService` Scope
- **Severity:** **Low**
- **Affected Files & Lines:** `task/Controllers/HomeController.cs:7-46`, `task/Services/NavigationContextService.cs:25-69`
- **Explanation:** `HomeController` has no `[Authorize]` attribute, exposing `Home/Index` and `Home/Privacy` to unauthenticated visitors (which may be intentional as a landing page, though the hero banner states `"Internal Portal"`). Also, `NavigationContextService` only validates controller/action route keys, not entity IDs or ownership — which is safe as long as controllers always enforce ownership on the target route, as `EmployeeController.Tasks`/`EditTask` and `AssignTaskController.CreateEmplyeeTask` currently do.
- **Recommended Fix:** Decide whether `Home/Index` should remain public or require `[Authorize]`. Keep ownership enforcement strictly in controllers/authorization handlers rather than relying on `NavigationContextService`.

---

## Section 7 — Expected vs Actual Permissions

### 1. Correctly Implemented Permissions
- **Admin full access** to Employees, Managers (view/create/view direct reports), Departments, All Tasks, and Activity Logs is enforced server-side via `[Authorize(Roles = "Admin")]`.
- **Manager direct-report isolation** is enforced server-side on:
  - `Manager/MyProfile` (queries only `e.UserId == userId && e.IsManager == true` and its `Employees` navigation).
  - `Employee/Tasks/{id}` (`CanAccessEmployeeTasks` checks `targetEmployee.ManagerId == currentManager.EmployeeId`).
  - `Employee/EditTask/{id}` GET & POST (`CanAccessEmployeeTasks` + pins `task.EmployeeId = existingTask.EmployeeId`).
  - `AssignTask/CreateEmplyeeTask/{id}` GET & POST (checks `emp.ManagerId == currentManager.EmployeeId`, returns `Forbid()`).
- **Employee self-only isolation** is enforced server-side on:
  - `Employee/MyProfile` (looks up employee solely by `_userManager.GetUserId(User)` — no route ID parameter).
  - `Employee/Tasks/{id}` and `Employee/EditTask/{id}` GET & POST (`CanAccessEmployeeTasks` checks `targetEmployee.UserId == userId`).
- **Role-based isolation of sensitive modules**: Managers and Employees are blocked server-side (`403`) from `ActivityLog/*`, `Department/*`, `AssignTask/Index`, `Manager/Index`, `Manager/ViewEmployees`, `Manager/Create`, and `Employee/Index|Create|Edit|Delete|ViewDepartment`.

### 2. Missing Permissions / Unimplemented Features
- **Delete Tasks**: Implemented in `DAL` (`AssignTaskRepository.DeleteTask`) but missing from `IAssignTaskService`, `AssignTaskService`, and `AssignTaskController`.
- **Edit / Delete Manager**: No endpoints in `ManagerController` (Delete Manager link in `Manager/Index.cshtml` is disabled; `ManagerRepository.DeleteManager` is commented out).
- **Self-Service Profile Management / Password Change**: Neither Admin, Manager, nor Employee can edit their own profile or change their password.
- **Admin Dashboard / Profile**: Admin has no dedicated `MyProfile` or executive KPI dashboard (uses `Home/Index` landing page + per-module mini-stats).

### 3. Excessive Permissions
- **Anonymous users** can self-register as `Manager` or `Employee` via `POST /User/Register` (`UserController.cs:84-158`).
- **Anonymous users** are given hardcoded Admin/Manager/Employee credentials in `Views/User/Login.cshtml`.
- **Employees** can modify task `Title` and `Description` (not only `Status`) on `Employee/EditTask`.
- **Deleted Employees** retain active `AspNetUsers` credentials after their `Employees` record is deleted.

### 4. Inconsistent Permissions
- **Post-Login Landing Page**: `NavigationContextService.GetRoleDefaultUrl` defines `/Manager/MyProfile` for Managers and `/Employee/MyProfile` for Employees, whereas `UserController.Login` redirects all roles to `/Home/Index` when `returnUrl` is empty, and `UserController.Register` redirects directly to `MyProfile`.
- **Anti-Forgery Enforcement**: Enforced only on `Employee/Delete` and `Department/Delete`, absent on all other POST actions.
- **Employee `Tasks` Route**: Accessible to `Employee` via direct URL (`/Employee/Tasks/{ownId}`) and listed in `NavigationContextService.EmployeeAllowedRoutes`, yet never linked in the Employee UI.
- **Admin `Employee/Edit` & `Employee/Delete`**: UI lists only non-managers (`IsManager == false`), but the controller actions accept any `EmployeeId` (including Managers).

### 5. Unclear Business Rules Requiring Human Decisions
1. **Should Employees be allowed to edit Task `Title` and `Description`, or ONLY `Status`?** (UI button says `"Update Status"`, but `EditTask` permits full edits.)
2. **Should public self-registration (`/User/Register`) exist at all?** (Admins already provision Employees and Managers with Identity accounts; public registration currently conflicts with the required `DepartmentId` and `Salary` fields.)
3. **Should Managers be allowed to view their own Department details or only their direct reports?** (Currently `DepartmentController` and `Employee/ViewDepartment` are Admin-only, and `Manager/MyProfile` fails to load direct reports' `Department` and `User` navigation properties.)
4. **Should Admins or Managers be able to delete tasks, and should Admins be able to edit/delete Managers?**
5. **Should `Home/Index` and `Home/Privacy` remain public or require authentication?**

---

## Section 8 — Recommendations

### Priority 1 — Immediate Security Fixes (Critical / High)
1. **Lock Down `UserController.Register`**: Remove public `Manager` self-registration immediately (restrict registration to `Admin` or disable `Register` entirely if accounts are Admin-provisioned). Validate all inputs before calling `UserManager.CreateAsync`.
2. **Remove Hardcoded Credentials from `Views/User/Login.cshtml`**: Strip all `data-email`/`data-password` attributes and pre-filled `value="..."` credentials; externalize seeded Admin credentials to User Secrets / environment variables.
3. **Fix `Program.cs` Cookie Configuration Order**: Move `builder.Services.ConfigureApplicationCookie(...)` **after** `builder.Services.AddIdentity<User, IdentityRole>(...)` so `/User/Login` and `/Home/AccessDenied` work as intended.
4. **Enforce Global CSRF Protection**: Add `AutoValidateAntiforgeryTokenAttribute` globally in `Program.cs`, send anti-forgery tokens in all AJAX POST requests, and convert `UserController.Logout` to `[HttpPost]`.
5. **Restrict `EmployeeController.EditTask` for Employees**: Use a ViewModel, allow Employees to update **only** `Status`, and validate `Status` against an explicit allowlist/enum.
6. **Eliminate Over-Posting**: Replace direct EF Core entity binding in all POST actions with dedicated ViewModels/DTOs.

### Priority 2 — Authorization Architecture Improvements
7. **Migrate to ASP.NET Core Policy & Resource-Based Authorization (`IAuthorizationHandler`)**: Replace scattered `CanAccessEmployeeTasks` and inline `AssignTaskController` checks with reusable `IAuthorizationHandler` policies (e.g., `CanManageEmployeeTasks`, `CanUpdateTaskStatus`) so authorization rules are centralized, unit-testable, and consistent.
8. **Harden Identity & Account Lifecycle**:
   - Strengthen password policy in `Program.cs` (min length ≥ 10, mixed character classes).
   - Stop generating predictable `{FirstName}@12345` passwords; issue random temporary passwords + forced password reset.
   - Enable `lockoutOnFailure: true` and use generic login failure messages.
   - When deleting an Employee, also disable/delete the linked `AspNetUsers` record and refresh its security stamp.
9. **Fix `DepartmentController.Delete` & `FileHelper.UploadImage`**: Include `Employees` in `DepartmentRepository.GetDepartmentById` (or query `Any()` in SQL) before deletion; sanitize/replace uploaded filenames with pure GUID + validated extension + magic-byte verification.
10. **Fix `ErrorHandlingMiddleware`**: Register it before `UseRouting()` (or adopt built-in `UseStatusCodePagesWithReExecute`) and stop returning `ex.Message` in JSON responses outside Development.

### Priority 3 — UI Consistency Improvements
11. **Fix `ManagerRepository.GetManagerByUserId`**: Chain `.ThenInclude(e => e.Department)` and `.ThenInclude(e => e.User)` on `e.Employees` so `Views/Manager/MyProfile.cshtml` accurately displays each direct report's Email and Department.
12. **Align `Employee/MyProfile` Pagination**: Use the same `pageSize` in both `EmployeeController.MyProfile` and `Views/Employee/MyProfile.cshtml` (and move pagination slicing into the controller/query).
13. **Clean Up UI Mismatches**: Remove the unused `<form asp-action="Tasks" method="post">` in `Views/Employee/Tasks.cshtml`, make `Title`/`Description` read-only for Employees in `EditTask.cshtml`, and either implement Manager Edit/Delete or remove the disabled Delete Manager link in `Views/Manager/Index.cshtml`.
14. **Align Post-Login Redirects**: Consider redirecting authenticated users without a `returnUrl` to `NavigationContextService.GetRoleDefaultUrl(principal)` so Managers land directly on `/Manager/MyProfile` and Employees on `/Employee/MyProfile`.

### Priority 4 — Documentation Improvements
15. **Maintain an Authorization Contract**: Keep this `ROLE_PERMISSIONS_AUDIT.md` matrix updated whenever new controllers, actions, or roles are added, and document explicit business rules for Employee task-editing scope, task deletion, and Manager lifecycle management.
