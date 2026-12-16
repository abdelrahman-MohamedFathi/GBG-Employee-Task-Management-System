# GBG Employee Task Management System — Full Visual Consistency & Light/Dark Theme Audit

**Audit Type:** Comprehensive Read-Only Visual Consistency, Design System & Light/Dark Theme QA Audit  
**Target Repository:** `c:\Users\t\source\repos\task` (ASP.NET Core MVC .NET 8)  
**Brand Identity:** GBG Crimson `#D4212F` (Hover `#B01B26`), Neutral Grey `#5A5A5B`, Font `Plus Jakarta Sans`  
**Audit Date:** 2026-12-16  
**Verification Methods:** Static CSS/JS/Razor audit across all 32 views and 4 CSS files + Live Visual QA on `https://localhost:7154` across Public, Admin, Manager, and Employee roles in Light Mode and Dark Mode (Desktop `1440×900` and Mobile `390×844`).

---

## Section 1 — Executive Summary

The GBG Employee Task Management System has a solid corporate design foundation in `task/wwwroot/css/site.css` (1,650 lines) with semantic CSS custom properties (`--bg-canvas`, `--bg-surface`, `--bg-subtle`, `--text-primary`, `--status-*`) and a clean Light/Dark theme persistence mechanism (`localStorage.getItem("theme")` toggled via `#darkModeToggle` in `task/wwwroot/js/site.js`).

However, the application **does not yet achieve a unified visual system across all screens**. Three distinct styling generations coexist in the repository:
1. **Tokenized Admin & Shell Views** (`_Layout.cshtml`, `_SidebarNav.cshtml`, `Department/Index`, `Manager/Index`, `AssignTask/Index`, `ActivityLog/Index`, `Home/Privacy`, `Home/AccessDenied`, `Home/Error`) — generally well-behaved in both themes.
2. **Inline-Styled Employee Views** (`Employee/Index`, `Create`, `Edit`, `MyProfile`, `Tasks`, `EditTask`, `ViewDepartment`) — duplicate ~150–300 lines of inline `<style>` per view using hardcoded dark banners (`#18181b → #26262b`) and dark table headers (`#18181b`) that remain dark in Light Mode.
3. **Legacy Rogue-Token Views** (`Manager/MyProfile`, `Manager/ViewEmployees`, `AssignTask/CreateEmplyeeTask`) — declare their own conflicting `:root` variables (`--brand-red: #D4212D` instead of `#D4212F`, `--card-bg-dark: #1e1e1e` instead of `#161619`), causing visual drift, broken live Dark Mode toggling on `Manager/MyProfile`, and invalid CSS (`border-solid:` in `CreateEmplyeeTask.cshtml:39`).

### Top Critical Issues Identified
1. **Home Screen Black Overlay in Light Mode (Observed & Static):** `Views/Home/Index.cshtml:25-31` applies a fixed dark gradient `.gbg-hero::before` (`rgba(13, 13, 15, 0.88)` → `rgba(24, 24, 27, 0.78)`) and dark feature cards (`rgba(22, 22, 25, 0.72)`) in **both** Light and Dark Mode. Separately, an unused orphan layout `Views/Shared/_LayoutHome.cshtml:23-26` contains `.page-overlay { background-color: rgba(0, 0, 0, 0.6); }` and a broken image path `GbgHOME.jpeg` (actual file is `GbgHOME.png`).
2. **Live Theme Toggle Defect on `Manager/MyProfile` (Observed):** Clicking `#darkModeToggle` from Light → Dark on `/Manager/MyProfile` leaves the sidebar, topbar buttons, and `.stat-card` panels white while switching brand/user text to light colors (**white-on-white invisible text**) until a full page reload.
3. **Bootstrap 5.3 `data-bs-theme` Never Synced (Observed & Static):** `site.js` toggles `.dark-mode` on `<html>` and `<body>`, but never sets `data-bs-theme="dark"`. As a result, Bootstrap utility classes (`.alert-info`, `.bg-light-subtle`, `.bg-secondary-subtle`, `.text-muted`, `.border`) retain Light Mode styling in Dark Mode — visibly producing a glaring light-cyan `.alert-info` box on `Employee/EditTask` in Dark Mode and low-contrast muted text on several screens.
4. **Auth Pages Permanently Dark (Observed & Static):** `Login` and `Register` use `_LayoutLogin.cshtml` + `auth.css`, which have no Light Mode support and ignore `localStorage.theme`.
5. **Broken Progress Bar & Select Styling (Observed):** `Employee/MyProfile` progress bar renders completely empty (`0px` height) at `33%` because `.custom-progress-bar` lacks `height: 100%` / `.progress-bar`; `EditTask` `<select>` breaks Bootstrap's chevron styling due to `.premium-select { background: ... }` shorthand overriding `background-image`.

---

## Section 2 — Existing Color System

### A. Global Design Tokens (`task/wwwroot/css/site.css:7-112`)

| Token | Light Mode (`:root`) | Dark Mode (`html.dark-mode, body.dark-mode`) | Role / Usage |
|---|---|---|---|
| `--gbg-red` | `#D4212F` | `#D4212F` *(inherited)* | Primary brand accent, CTA buttons, active indicator |
| `--gbg-red-hover` | `#B01B26` | `#B01B26` *(inherited)* | Primary hover state |
| `--gbg-red-text` | `#C81E2B` | `#FCA5A5` | Red text / links / active sidebar text |
| `--gbg-red-soft` | `rgba(212, 33, 47, 0.08)` | `rgba(212, 33, 47, 0.16)` | Soft red tint (active nav, chips, icon backgrounds) |
| `--gbg-red-border` | `rgba(212, 33, 47, 0.24)` | `rgba(212, 33, 47, 0.36)` | Subtle red borders |
| `--gbg-red-ring` | `rgba(212, 33, 47, 0.16)` | `rgba(212, 33, 47, 0.16)` *(inherited)* | Focus ring glow |
| `--gbg-grey` / `-hover` | `#5A5A5B` / `#474748` | *(inherited)* | Corporate neutral grey |
| `--bg-canvas` | `#F6F7F9` | `#0D0D0F` | Page background canvas *(note: `#0D0D0F` is near-black)* |
| `--bg-surface` | `#FFFFFF` | `#161619` | Primary card, modal, dropdown, footer surface |
| `--bg-subtle` | `#F9FAFB` | `#1D1D21` | Inputs, nested boxes, chips, user card |
| `--bg-hover` | `#F3F4F6` | `rgba(255, 255, 255, 0.05)` | Row & menu hover highlight |
| `--bg-sidebar` | `#FFFFFF` | `#131316` | Sidebar background |
| `--bg-topbar` | `rgba(255, 255, 255, 0.94)` | `rgba(22, 22, 25, 0.92)` | Sticky topbar with backdrop blur |
| `--border-color` | `#E5E7EB` | `rgba(255, 255, 255, 0.09)` | Default dividers & card borders |
| `--border-strong` | `#D1D5DB` | `rgba(255, 255, 255, 0.16)` | Input & secondary button borders |
| `--text-primary` | `#111827` | `#F3F4F6` | Headings & primary body copy |
| `--text-secondary` | `#4B5563` | `#D4D4D8` | Secondary labels & nav links |
| `--text-muted` | `#6B7280` | `#A1A1AA` | Metadata, hints, subtitles |
| `--status-success-*` | `#ECFDF5` / `#15803D` / `#BBF7D0` | `rgba(34,197,94,0.14)` / `#4ADE80` / `rgba(34,197,94,0.28)` | Completed / Success |
| `--status-info-*` | `#F4F4F5` / `#27272A` / `#D4D4D8` | `rgba(255,255,255,0.08)` / `#E4E4E7` / `rgba(255,255,255,0.18)` | In Progress / Info |
| `--status-warning-*` | `#FFFBEB` / `#B45309` / `#FDE68A` | `rgba(245,158,11,0.14)` / `#FBBF24` / `rgba(245,158,11,0.28)` | Pending / Warning |
| `--status-danger-*` | `#FEF2F2` / `#B91C1C` / `#FECACA` | `rgba(239,68,68,0.14)` / `#FCA5A5` / `rgba(239,68,68,0.28)` | Failed / Danger |

### B. Conflicting / Rogue Token Systems Discovered
1. **`task/wwwroot/css/auth.css:8-24`** (Login & Register): Redefines `--text-primary: #f3f4f6`, `--text-muted: #a1a1aa`, `--brand-red: #D4212F`, `--bg-dark-grad: radial-gradient(circle at 0% 0%, #1c1c1e 0%, #0b0b0c 100%)` — Dark-only, no Light Mode.
2. **`Manager/MyProfile.cshtml:10-17`, `Manager/ViewEmployees.cshtml:11-16`, `AssignTask/CreateEmplyeeTask.cshtml:15-23`**: Redefine `--brand-red: #D4212D` (off-brand hex vs `#D4212F`), `--card-bg-dark: #1e1e1e` (vs `#161619`), `#121212` table headers (vs `#111114`), and `#b01822` hover (vs `#B01B26`).

---

## Section 3 — Screen-by-Screen Audit

| Screen | Route | Role | Light Mode | Dark Mode | Issues |
|---|---|---|---|---|---|
| **Login** | `/User/Login` | Public | **Not Supported** (Always Dark) | Good | Ignores `localStorage.theme`; no Light Mode or theme toggle; permanently dark `auth.css`. |
| **Register** | `/User/Register` | Public | **Not Supported** (Always Dark) | Good | Same as Login; uses `.text-white-50` helper text. |
| **Home** | `/Home/Index` | Public / All | **Broken Overlay** | Good | `.gbg-hero::before` (`rgba(13,13,15,0.88)`) and `.gbg-hero-card` (`rgba(22,22,25,0.72)`) remain dark in Light Mode (1440×900 & 390×844). |
| **Privacy** | `/Home/Privacy` | Public / All | Fair | Good | `.admin-banner` stays dark charcoal (`#18181b → #26262b`) in Light Mode. |
| **Access Denied** | `/Home/AccessDenied` | All | Good | Good | Clean contrast and tokenized surfaces in both modes (verified live). |
| **Error** | `/Home/Error` | All | Good *(Static)* | Good *(Static)* | Uses `.gbg-card` and semantic tokens; `Views/Shared/Error.cshtml` is unstyled legacy fallback. |
| **Employees List** | `/Employee/Index` | Admin | Fair | Good | Dark `.emp-header-banner` & black `thead` (`#18181b`) in Light Mode; mobile (`390×844`) table clips horizontally; dark mobile drawer showed slight left clipping. |
| **Create Employee** | `/Employee/Create` | Admin | Fair | Fair | Dark `.create-header` in Light Mode; `<select>` elements show double down-arrow glyph; `.text-muted` hint text. |
| **Edit Employee** | `/Employee/Edit/{id}` | Admin | Fair *(Static)* | Fair *(Static)* | Same inline dark `.edit-header` (`#18181b → #26262b`) and `.premium-select` shorthand (`background: var(--bg-subtle)`) overriding Bootstrap select chevron. |
| **Employee Dept** | `/Employee/ViewDepartment/{id}` | Admin | Fair *(Static)* | Good *(Static)* | Dark `.dept-card-header` (`#18181b → #26262b`) in Light Mode. |
| **Managers List** | `/Manager/Index` | Admin | Fair | Good | Dark `.admin-banner` & black `thead` (`#18181b`) in Light Mode; disabled Delete button. |
| **Create Manager** | `/Manager/Create` | Admin | Fair *(Static)* | Good *(Static)* | Dark `.admin-banner` in Light Mode; uses `.gbg-form-card` tokens cleanly. |
| **Direct Reports** | `/Manager/ViewEmployees/{id}` | Admin | Fair | Poor | Rogue `:root` tokens (`#1e1e1e`, `#121212`); black `bg-dark` count badge in Light Mode; low-contrast `.text-muted` in Dark Mode; `€` currency instead of `EGP`. |
| **Departments List** | `/Department/Index` | Admin | Fair | Good | Dark `.admin-banner` & black `thead` in Light Mode; otherwise clean tokenized styling. |
| **Create / Edit Dept** | `/Department/Create`, `/Edit/{id}` | Admin | Fair *(Static)* | Good *(Static)* | Dark `.admin-banner` in Light Mode; clean `.gbg-form-card` tokens. |
| **All Tasks** | `/AssignTask/Index` | Admin | Fair | Good | Dark `.admin-banner` & black `thead` in Light Mode; `<select>` shows double arrow. |
| **Assign Task** | `/AssignTask/CreateEmplyeeTask/{id}` | Admin / Manager | Fair | Poor | Rogue `:root` tokens (`#D4212D`, `#1e1e1e`); invalid CSS `border-solid:` (`:39`); low-contrast `.text-muted` subtitle in Dark Mode; `color: #000000` on light focus. |
| **Activity Logs** | `/ActivityLog/Index` | Admin | Fair | Good | Dark `.admin-banner` & black `thead` in Light Mode; clean filter card & status badges in both modes. |
| **Manager Dashboard** | `/Manager/MyProfile` | Manager | Fair | **Broken on Live Toggle** | **Live toggle defect** (white sidebar/topbar/cards with invisible white text until reload); rogue `:root` tokens; dark header/thead in Light Mode; `.bg-light-subtle` KPI boxes rely on Bootstrap light defaults; blank `Email` column; `€` currency. |
| **Employee Tasks** | `/Employee/Tasks/{id}` | Admin / Manager / Employee | Fair | Fair | Dark `.tasks-header` & black `thead` in Light Mode; `.text-dark` on task title (relies on `site.css` override); long unbroken descriptions cause horizontal scrolling. |
| **Employee Profile** | `/Employee/MyProfile` | Employee | **Broken Progress Bar** | **Broken Progress Bar** | `Task Progress` bar (`33%`) renders **0px/empty** in both modes (missing `height: 100%` / `.progress-bar`); dark `.emp-profile-header` & black `thead` in Light Mode. |
| **Edit / Update Task** | `/Employee/EditTask/{id}` | Admin / Manager / Employee | Fair | **Broken Alert & Select** | Bright light-cyan Bootstrap `.alert-info` (`#cff4fc`) in Dark Mode; `.premium-select` breaks `<select>` caret onto 2nd line; low-contrast `bg-secondary-subtle` "Read-only" badge in Dark Mode; dark `.edittask-header` in Light Mode. |

---

## Section 4 — Hardcoded Colors

Classification:
- **Intentional Brand:** Deliberate GBG dark header/banner styling (note: still creates visual heaviness in Light Mode if not harmonized).
- **Should Adapt:** Component whose dark/light styling should follow the active theme.
- **Accidental Bug:** Hardcoded color or Bootstrap utility directly causing contrast failure or theme breakage.

| File & Line | Hardcoded Value / Class | Affected Screen(s) | Classification | Current Behavior |
|---|---|---|---|---|
| `task/Views/Home/Index.cshtml:29` | `linear-gradient(135deg, rgba(13,13,15,0.88) 0%, rgba(24,24,27,0.78) 58%, rgba(212,33,47,0.30) 100%)` | Home (`/Home/Index`) | **Accidental Bug** | Renders a heavy near-black overlay over the Home hero in Light Mode. |
| `task/Views/Home/Index.cshtml:102, 126, 132` | `rgba(22,22,25,0.72)`, `#ffffff`, `rgba(255,255,255,0.72)` | Home (`/Home/Index`) | **Should Adapt** | Feature cards stay dark charcoal in Light Mode. |
| `task/Views/Shared/_LayoutHome.cshtml:24` | `background-color: rgba(0, 0, 0, 0.6)` | Unused orphan layout | **Accidental Bug** | Legacy dark overlay + broken `GbgHOME.jpeg` filename (`:16`). |
| `task/wwwroot/css/site.css:1056` | `linear-gradient(135deg, #18181b 0%, #26262b 100%)` | All `.admin-banner` screens (`Manager/Index`, `Department/*`, `AssignTask/Index`, `ActivityLog/Index`, `Home/Privacy`) | **Intentional Brand** *(evaluate Light Mode adaptation)* | Always dark charcoal banner in both Light & Dark Mode. |
| `task/Views/Employee/{Index,Create,Edit,MyProfile,Tasks,EditTask,ViewDepartment}.cshtml` | `linear-gradient(135deg, #18181b 0%, #26262b 100%)` | All 7 Employee views | **Intentional Brand** *(duplicated 7× inline)* | Hardcoded dark headers duplicated per view instead of using shared tokens. |
| `task/wwwroot/css/site.css:1199, 1204` + `Employee/{Index,MyProfile,Tasks}.cshtml` | `#18181b` (Light), `#111114` (Dark) on `thead` | All data tables | **Should Adapt** | Heavy near-black table header bar in Light Mode; conflicts with `#1f1f1f`/`#121212` in Manager views. |
| `task/Views/Manager/MyProfile.cshtml:11-16, 21, 101, 106` | `#D4212D`, `#1e1e1e`, `#1f1f1f`, `#121212`, `#ff525e` | Manager Dashboard | **Accidental Bug** | Diverges from `site.css` tokens (`#D4212F`, `#161619`, `#111114`); breaks live theme toggle. |
| `task/Views/Manager/MyProfile.cshtml:289, 295, 301` | Bootstrap `bg-light-subtle`, `border`, `text-muted` | Manager Dashboard | **Accidental Bug** | Uses Light Mode Bootstrap variables in Dark Mode because `data-bs-theme="dark"` is never set. |
| `task/Views/Manager/ViewEmployees.cshtml:12-15, 43, 48, 152` | `#D4212D`, `#1e1e1e`, `#1f1f1f`, `#121212`, `bg-dark text-light` | Manager Direct Reports | **Should Adapt** | Hardcoded dark pill badge in Light Mode + off-system dark card/table colors. |
| `task/Views/AssignTask/CreateEmplyeeTask.cshtml:16-22, 39, 66, 71, 82, 98, 121-127` | `#D4212D`, `#1e1e1e`, `#000000`, `#cccccc`, `#b01822`, `border-solid:` | Assign Task | **Accidental Bug** | Invalid CSS `border-solid:`; off-brand reds; hardcoded `#000000` focus text; low-contrast `.text-muted` in Dark Mode. |
| `task/Views/Employee/EditTask.cshtml:207, 214, 222` | Bootstrap `alert-info`, `bg-secondary-subtle text-secondary` | Edit Task (Employee) | **Accidental Bug** | Renders bright light-cyan alert (`#cff4fc`) and dim gray badges in Dark Mode. |
| `task/Views/Employee/Index.cshtml:364` | `bg-white` on `.input-group-text` | Employees List | **Should Adapt** | Relies on a fragile `site.css:962` override (`!important`) for Dark Mode. |
| `task/Views/Employee/Tasks.cshtml:251` | `text-dark` on task title | Employee Tasks | **Should Adapt** | Relies on a fragile `site.css:943` override (`!important`) for Dark Mode. |
| `task/wwwroot/css/auth.css:15, 154, 255, 653` | `#1c1c1e → #0b0b0c`, `rgba(15,15,17,0.65)`, `rgba(10,10,12,0.4)` | Login & Register | **Should Adapt** | Permanently dark; zero Light Mode support. |
| `task/wwwroot/css/site.css:76` | `--bg-canvas: #0D0D0F` | All authenticated screens (Dark Mode) | **Should Adapt** | Near-pure-black canvas increases eye strain compared to a refined charcoal (`#111215`–`#141519`). |

---

## Section 5 — Home Overlay Investigation

### Exact Root Cause
1. **Active Layout:** `Views/_ViewStart.cshtml` sets `Layout = "_Layout";`, and `Views/Home/Index.cshtml` does **not** override `Layout`. Therefore, `/Home/Index` renders inside `_Layout.cshtml` (NOT `_LayoutHome.cshtml`).
2. **Primary Cause of the Black Overlay in Light Mode:** In `task/Views/Home/Index.cshtml:10-31`, the hero section renders `~/Files/Images/GbgHOME.png` with an unconditional pseudo-element overlay:
   ```css
   .gbg-hero::before {
       content: '';
       position: absolute;
       inset: 0;
       background: linear-gradient(135deg, rgba(13, 13, 15, 0.88) 0%, rgba(24, 24, 27, 0.78) 58%, rgba(212, 33, 47, 0.30) 100%);
       pointer-events: none;
   }
   ```
   Because there is **no `body.dark-mode` scoping**, this `88%`-opacity near-black scrim (plus `.gbg-hero-card` with `rgba(22, 22, 25, 0.72)` and white text at `:22, 60, 102, 126`) is applied identically in Light Mode and Dark Mode. Live screenshot `step_10_shot_2_public_home_light_1440x900.png` confirms a stark white sidebar/topbar/footer framing a near-black hero slab.
3. **Secondary Orphan File:** `task/Views/Shared/_LayoutHome.cshtml:13-27` is completely unused, contains `.page-overlay { background-color: rgba(0, 0, 0, 0.6); }`, lacks theme initialization scripts, and references `GbgHOME.jpeg` (broken — actual asset is `GbgHOME.png`).

### Recommended Fix
- **Light Mode (`.gbg-hero`):** Replace the dark scrim with a soft light frosted scrim (e.g., `linear-gradient(135deg, rgba(246, 247, 249, 0.90) 0%, rgba(255, 255, 255, 0.82) 60%, rgba(212, 33, 47, 0.10) 100%)`), switch hero typography to `var(--text-primary)` / `var(--text-secondary)`, and style `.gbg-hero-card` with `rgba(255, 255, 255, 0.88)` + `var(--border-color)` + subtle shadow so the background artwork remains subtly visible while achieving crisp WCAG AA contrast in Light Mode.
- **Dark Mode (`body.dark-mode .gbg-hero`):** Keep a refined dark charcoal scrim (`rgba(15, 16, 20, 0.82)` → `rgba(24, 24, 28, 0.74)`) with light typography and `rgba(22, 22, 26, 0.78)` cards.
- **Cleanup:** Remove or archive the unused `_LayoutHome.cshtml` and `_LayoutHome.cshtml.css` files so they cannot cause confusion or accidental reuse.

---

## Section 6 — Dark Mode Findings

1. **Live Toggle Failure on `/Manager/MyProfile` (Critical — Observed in `step_60_shot_2`):** Switching Light → Dark leaves sidebar, topbar buttons, and `.stat-card` containers white while flipping text to light colors (invisible brand & user email text) until reload. Caused by conflicting inline `:root` / `body.dark-mode` overrides in `Manager/MyProfile.cshtml:10-98` and CSS transition/repaint interaction.
2. **Bootstrap 5.3 Utilities Stuck in Light Mode (High — Observed in `step_91_shot_4` & Static):** `site.js` never sets `document.documentElement.setAttribute('data-bs-theme', isDark ? 'dark' : 'light')`. This leaves:
   - `.alert-info` on `Employee/EditTask` bright light-cyan (`#cff4fc`) in Dark Mode.
   - `.bg-secondary-subtle` / `.text-secondary` "Read-only" badges on `Employee/EditTask` dim/low-contrast.
   - `.text-muted` across `Manager/MyProfile`, `Manager/ViewEmployees`, `AssignTask/CreateEmplyeeTask`, `Employee/MyProfile`, and `_Layout` dropdown header inheriting Bootstrap's dark-gray `--bs-secondary-color` (`rgba(33, 37, 41, 0.75)`).
   - `.bg-light-subtle` KPI boxes on `Manager/MyProfile` relying on light defaults.
3. **Near-Black Canvas (`--bg-canvas: #0D0D0F`) & Low Card Elevation (Medium — Observed in `step_22_shot_2`):** `#0D0D0F` canvas vs `#161619` surface and `rgba(255, 255, 255, 0.09)` borders gives subtle separation but can feel overly dark/harsh on large displays; softening canvas to `#111216` and surface to `#181A20` with `rgba(255,255,255,0.11)` borders improves comfort.
4. **Invalid CSS Property in `AssignTask/CreateEmplyeeTask.cshtml:39` (Medium — Static):** `border-solid: 1px rgba(255, 255, 255, 0.05);` is ignored by browsers, leaving the form card borderless in Dark Mode.
5. **Inconsistent Dark Surfaces Across Views (Medium — Static & Observed):** `Manager/MyProfile`, `Manager/ViewEmployees`, and `CreateEmplyeeTask` use `#1e1e1e` cards and `#121212` table headers instead of `var(--bg-surface)` (`#161619`) and `#111114`.
6. **Dark Mobile Sidebar Drawer Clipping on `/Employee/Index` (Low — Observed in `step_22_shot_4`):** At `390×844` in Dark Mode, opening the drawer on `/Employee/Index` showed slight left edge clipping.

---

## Section 7 — Light Mode Findings

1. **Home Screen Dark Overlay & Dark Feature Cards (Critical — Observed in `step_10_shot_2`):** `.gbg-hero::before` and `.gbg-hero-card` stay dark in Light Mode (detailed in Section 5).
2. **Login & Register Permanently Dark (High — Observed in `step_8_shot_1`, `step_10_shot_1`):** `auth.css` has no Light Mode variant and no theme toggle, creating a jarring dark-to-light flash immediately after login for Light Mode users.
3. **Permanently Dark Page Banners Across All Modules (Medium — Observed in `step_22_shot_1`, `step_60_shot_1`, `step_84_shot_3`):** `.admin-banner`, `.emp-header-banner`, `.dashboard-header-card`, `.emp-profile-header`, `.tasks-header`, `.edittask-header`, `.create-header`, `.edit-header`, and `.dept-card-header` all use hardcoded `#18181b → #26262b` (or `#1f1f1f → #2b2b2b`) dark slabs in Light Mode. While arguably an intentional brand motif, it makes Light Mode feel heavily dark-accented; consider either a lighter crisp white/crimson-accented banner in Light Mode or documenting dark banners as an explicit brand constant and consolidating all 9 duplicate classes into `.admin-banner`.
4. **Pure Black Table Headers in Light Mode (Medium — Observed across all tables):** `.admin-table thead` (`#18181b`) and Manager `.premium-table thead` (`#1f1f1f`) render heavy black bars in Light Mode instead of a refined light-slate surface (`#F3F4F6` with `#374151` text and `#E5E7EB` bottom border).
5. **Hardcoded `bg-dark` Pill Badge (Low — Observed in `step_29_shot_8`):** `Manager/ViewEmployees.cshtml:152` uses `badge bg-dark text-light` in Light Mode instead of `.admin-chip-neutral` or `.admin-chip-count`.

---

## Section 8 — Shared Component Consistency

| Component | Current State | Inconsistencies Found |
|---|---|---|
| **Buttons** | 4 competing button families: `.gbg-btn-*`, `.admin-btn-*`, `.btn-brand-*` (Manager/AssignTask), and per-view `.btn-create`/`.btn-update`/`.btn-add-emp`/`.btn-back` | Hover reds vary (`#B01B26` vs `#b01822`); border-radius varies (`8px` vs `10px`); secondary buttons differ between outline-dark (`ViewEmployees`) and surface-bordered (`.gbg-btn-secondary`). |
| **Cards** | `.gbg-card`, `.admin-table-card`, `.gbg-form-card`, `.stat-card`, `.form-card`, `.premium-table-card`, `.premium-form-card` | 7 different card classes with inconsistent radii (`12px`, `14px`, `16px`, `18px`, `20px`) and conflicting dark surfaces (`#161619` vs `#1e1e1e`). |
| **Tables** | `.admin-table` vs `.premium-table` (redefined inline in 4 views) | Header colors differ (`#18181b`/`#111114` vs `#1f1f1f`/`#121212`); hover tint differs (`var(--bg-hover)` vs `rgba(212,33,45,0.02)`). |
| **Forms & Selects** | `.gbg-form-control` vs `.premium-input`/`.premium-select` vs raw `.form-control` | `.premium-select { background: var(--bg-subtle); }` in `EditTask.cshtml:86` and `Edit.cshtml:101` wipes Bootstrap's `background-image` SVG arrow, breaking `<select>` height/caret layout (observed in `step_91_shot_3`, `step_91_shot_4`). Double arrows observed on `Employee/Create` and `AssignTask/Index`. |
| **Alerts** | `.gbg-alert-*` (tokenized) vs Bootstrap `.alert-info` / `.alert-success` / `.alert-danger` | `EditTask.cshtml:207` and `CreateEmplyeeTask.cshtml:197-218` use raw Bootstrap `.alert-*` classes that do not adapt to Dark Mode. |
| **Progress Bars** | `.gbg-progress` (unused in views) vs `.custom-progress` (inline) | `Employee/MyProfile.cshtml:299-303` omits `.progress-bar` and `height: 100%` on `.custom-progress-bar`, rendering an **empty 0px bar** at `33%` (observed in `step_84_shot_3`, `step_84_shot_5`). |
| **Modals & Toasts** | `_AppModals.cshtml` + `site.css:850-897` | Well-tokenized; however `Employee/Index.cshtml:497` still uses native `window.confirm()` instead of `GBG.confirm()` / `data-confirm` used in `Department/Index`. |
| **Navigation & Topbar** | `_SidebarNav.cshtml` + `_Layout.cshtml` | Well-tokenized overall, except live toggle repaint failure when leaving `Manager/MyProfile` in Light → Dark transition. |
| **Currency & Data Formatting** | `EGP` in `Employee/Index`, `MyProfile`, `Department/Index`, `Manager/Index` vs `.ToString("C0")` (`€`) in `Manager/MyProfile` and `Manager/ViewEmployees` | Locale-dependent `€` symbol conflicts with `EGP` across the app (observed in `step_60_shot_2`, `step_29_shot_8`). |

---

## Section 9 — Accessibility & Readability (WCAG AA)

| Issue | Theme | Foreground / Background | Estimated Contrast | WCAG AA Status | Location |
|---|---|---|---|---|---|
| **Invisible Brand & User Email on Live Toggle** | Dark (Live Toggle) | `#F3F4F6` on `#FFFFFF` | ~1.1:1 | **FAIL (Critical)** | `/Manager/MyProfile` (`step_60_shot_2`) |
| **Bootstrap `.text-muted` on Dark Surfaces** | Dark | `rgba(33,37,41,0.75)` (~`#495057`) on `#161619` / `#1e1e1e` | ~1.8:1 – 2.2:1 | **FAIL (Normal Text < 4.5:1)** | `Manager/ViewEmployees`, `AssignTask/CreateEmplyeeTask`, `Manager/MyProfile`, `_Layout` dropdown |
| **Read-Only Badge (`bg-secondary-subtle text-secondary`)** | Dark | `#6C757D` on `#161619` / `#2B3035` | ~2.7:1 | **FAIL** | `Employee/EditTask.cshtml:214, 222` (`step_91_shot_4`) |
| **Bright Cyan `.alert-info` Glare** | Dark | `#055160` on `#CFF4FC` surrounded by `#0D0D0F` | High internal contrast, **severe eye strain** | Comfort Fail | `Employee/EditTask.cshtml:207` (`step_91_shot_4`) |
| **Auth Placeholder Text (`rgba(255,255,255,0.2)`)** | Dark | ~`#3D3D40` on `#131316` | ~1.6:1 | **FAIL** | `auth.css:328` (Login & Register) |
| **Empty Progress Bar Indicator** | Light & Dark | `0px` height fill | 0:1 (Invisible) | **FAIL (Non-text 3:1)** | `Employee/MyProfile.cshtml:299-303` (`step_84_shot_3`) |
| **Red Link Hover (`--gbg-red-hover` `#B01B26`) on Dark Surface** | Dark | `#B01B26` on `#161619` | ~3.3:1 | **FAIL for normal text** | `site.css:147-149` (dark mode lacks `--gbg-red-hover` override for links) |
| **Primary Text (`#111827` on `#FFFFFF` / `#F3F4F6` on `#161619`)** | Both | High readability | 17.7:1 / 16.4:1 | **PASS** | `site.css:29, 85` |

---

## Section 10 — Prioritized Fix Plan

### Priority 1 — Critical Theme Bugs
1. **Sync Bootstrap `data-bs-theme` with Theme Toggle:** In `_Layout.cshtml` (inline init script) and `site.js` (`applyTheme`), set `document.documentElement.setAttribute('data-bs-theme', isDark ? 'dark' : 'light')` AND override `.text-muted { color: var(--text-muted) !important; }` in `site.css`. This immediately fixes `.alert-info`, `.bg-light-subtle`, `.bg-secondary-subtle`, `.text-muted`, and `.border` in Dark Mode across the entire app.
2. **Fix Home Screen Light Mode Overlay (`Views/Home/Index.cshtml`):** Scope the dark `.gbg-hero::before` scrim and dark `.gbg-hero-card` to `body.dark-mode`, and provide a clean Light Mode frosted scrim + light cards with dark text. Delete unused `_LayoutHome.cshtml` / `_LayoutHome.cshtml.css`.
3. **Fix Live Theme Toggle & Rogue Tokens on `Manager/MyProfile.cshtml`:** Remove the inline `:root` block and hardcoded `#1e1e1e`/`#1f1f1f` rules; use `site.css` tokens (`--bg-surface`, `--bg-subtle`, `--border-color`, `--text-primary`, `--gbg-red`) so toggling Light ↔ Dark repaints cleanly without reload.
4. **Fix Employee Progress Bar (`Views/Employee/MyProfile.cshtml:300`):** Add `height: 100%;` to `.custom-progress-bar` (or switch to `site.css`'s `.gbg-progress` / `.gbg-progress-bar`).

### Priority 2 — Global Design System Improvements
5. **Eliminate All Inline `<style>` Duplication:** Migrate inline styles from `Employee/*`, `Manager/MyProfile`, `Manager/ViewEmployees`, and `AssignTask/CreateEmplyeeTask` into `site.css` shared primitives (`.admin-banner`, `.gbg-card`, `.gbg-form-card`, `.admin-table`, `.gbg-btn-*`).
6. **Soften Dark Mode Canvas & Standardize Borders:** Adjust `--bg-canvas` from `#0D0D0F` to `#111216` and `--bg-surface` to `#181A20` for reduced eye strain and clearer card hierarchy; add a Dark Mode `--gbg-red-link-hover: #FECACA`.
7. **Support Light Mode on Auth Pages (`auth.css` & `_LayoutLogin.cshtml`):** Read `localStorage.theme` on Login/Register and add a clean Light Mode palette (or subtle theme toggle) so Light Mode users have a seamless entry experience.

### Priority 3 — Component-Level Corrections
8. **Fix `<select>` Styling Across Forms:** Replace `background: var(--bg-subtle);` shorthand with `background-color: var(--bg-subtle);` in `EditTask.cshtml:86`, `Edit.cshtml:101`, and `Create.cshtml:98` so Bootstrap's `.form-select` chevron renders cleanly on one line without double arrows.
9. **Replace Raw Bootstrap Alerts with `.gbg-alert`:** Update `EditTask.cshtml:207` (`alert-info` → `gbg-alert gbg-alert-info`) and `CreateEmplyeeTask.cshtml:197-218` (`alert-success`/`alert-danger` → `gbg-alert-*`).
10. **Harmonize Light Mode Table Headers:** Use a soft light surface (`#F3F4F6` with `#374151` text) for `thead` in Light Mode and `#111114` in Dark Mode.

### Priority 4 — Screen-Specific Corrections
11. **Fix `AssignTask/CreateEmplyeeTask.cshtml:39`:** Fix invalid `border-solid:` typo to `border: 1px solid var(--border-color);` and remove hardcoded `#000000`/`#D4212D`.
12. **Fix `Manager/ViewEmployees.cshtml:152`:** Replace `badge bg-dark text-light` with `.admin-chip.admin-chip-neutral`.
13. **Fix `Employee/Tasks.cshtml:251` & `Employee/Index.cshtml:364`:** Remove hardcoded `text-dark` and `bg-white` classes in favor of CSS variables.

### Priority 5 — Optional Visual Refinements
14. **Standardize Currency Display:** Replace `.ToString("C0")` (`€`) in `Manager/MyProfile.cshtml:330` and `Manager/ViewEmployees.cshtml:203` with `.ToString("N0") EGP`.
15. **Unify Confirmation Dialogs:** Switch `Employee/Index.cshtml:497` from `window.confirm()` to the themed `data-confirm` / `GBG.confirm()` modal.
16. **Light-Mode Banner Option:** Evaluate whether `.admin-banner` should remain a dark brand strip in Light Mode or adopt a crisp light surface with a left `#D4212F` accent bar.

---

## Section 11 — Screenshot Evidence

All live screenshots were captured from `https://localhost:7154` and stored under:  
`C:\Users\t\.gemini\antigravity\brain\ff1f2a55-a2ab-491b-8503-808920822f21\browser_sandbox\screenshots\`

### Public / Anonymous
- **Login (1440×900):** `step_8_shot_1_public_login_dark_1440x900.png`
- **Register (1440×900):** `step_10_shot_1_public_register_dark_1440x900.png`
- **Home — Light & Dark (1440×900):** `step_10_shot_2_public_home_light_1440x900.png` *(verified: dark overlay in Light Mode)*, `step_10_shot_5_public_home_dark_1440x900.png`
- **Home — Light & Dark (390×844 Mobile):** `step_17_shot_2_public_home_light_390x844_clean.png`, `step_17_shot_1_public_home_dark_390x844_clean.png`

### Admin (`AdminTest@Admin.com`)
- **Employee/Index (1440×900 & 390×844):** `step_22_shot_1_admin_employee_index_light_1440x900.png`, `step_22_shot_2_admin_employee_index_dark_1440x900.png`, `step_29_shot_1_admin_employee_index_light_390x844.png`, `step_22_shot_3_admin_employee_index_dark_390x844.png`, `step_44_shot_12_admin_employee_index_light_drawer_390x844.png`, `step_22_shot_4_admin_employee_index_dark_drawer_390x844.png`
- **Employee/Create (1440×900):** `step_29_shot_3_admin_employee_create_light_1440x900.png`, `step_44_shot_1_admin_employee_create_dark_1440x900.png`
- **Manager/Index (1440×900):** `step_29_shot_5_admin_manager_index_light_1440x900.png`, `step_29_shot_6_admin_manager_index_dark_1440x900.png`
- **Manager/ViewEmployees/12 (1440×900):** `step_29_shot_7_admin_manager_viewemployees_12_light_1440x900.png`, `step_29_shot_8_admin_manager_viewemployees_12_dark_1440x900.png`
- **Department/Index (1440×900):** `step_44_shot_2_admin_department_index_light_1440x900.png`, `step_44_shot_3_admin_department_index_dark_1440x900.png`
- **AssignTask/Index (1440×900):** `step_44_shot_4_admin_assigntask_index_light_1440x900.png`, `step_44_shot_5_admin_assigntask_index_dark_1440x900.png`
- **AssignTask/CreateEmplyeeTask/19 (1440×900):** `step_44_shot_6_admin_assigntask_create_19_light_1440x900.png`, `step_44_shot_7_admin_assigntask_create_19_dark_1440x900.png`
- **ActivityLog/Index (1440×900):** `step_44_shot_8_admin_activitylog_index_light_1440x900.png`, `step_44_shot_9_admin_activitylog_index_dark_1440x900.png`
- **Home/Privacy (1440×900):** `step_44_shot_10_admin_home_privacy_light_1440x900.png`, `step_44_shot_11_admin_home_privacy_dark_1440x900.png`

### Manager (`Abdelrahman@Manager.com`)
- **Manager/MyProfile (1440×900):** `step_60_shot_1_manager_myprofile_light_1440x900.png`, `step_60_shot_2_manager_myprofile_dark_1440x900.png` *(verified: live toggle white-on-white defect)*, `step_68_shot_1_manager_myprofile_dark_390x844.png` *(reloaded Dark)*, `step_68_shot_2_manager_myprofile_light_390x844.png` *(reloaded Light)*
- **Manager/MyProfile (390×844 Mobile):** `step_79_shot_1_manager_myprofile_light_390x844.png`, `step_79_shot_2_manager_myprofile_drawer_light_390x844.png`, `step_84_shot_1_manager_myprofile_dark_390x844.png`
- **Employee/Tasks/14 (1440×900):** `step_68_shot_3_manager_employeetasks_light_1440x900.png`, `step_84_shot_2_manager_employeetasks_dark_1440x900.png`

### Employee (`Abdelrahman@Employee.com`)
- **Employee/MyProfile (1440×900 & 390×844):** `step_84_shot_3_employee_myprofile_light_1440x900.png` *(verified: empty 0px progress bar)*, `step_84_shot_4_employee_myprofile_dark_live_1440x900.png`, `step_84_shot_5_employee_myprofile_dark_1440x900.png`, `step_91_shot_2_employee_myprofile_light_390x844.png`, `step_91_shot_1_employee_myprofile_dark_390x844.png`
- **Employee/EditTask/1010 (1440×900):** `step_91_shot_3_employee_edittask_light_1440x900.png`, `step_91_shot_4_employee_edittask_dark_1440x900.png` *(verified: light-cyan `.alert-info` & broken `<select>` caret)*
- **Home/AccessDenied (1440×900):** `step_91_shot_6_employee_accessdenied_light_1440x900.png`, `step_91_shot_5_employee_accessdenied_dark_1440x900.png`

*(Screens marked `Static` in Section 3 — `Employee/Edit`, `Employee/ViewDepartment`, `Manager/Create`, `Department/Create`, `Department/Edit`, `Home/Error` — were audited via full CSS/Razor source inspection and were not individually screenshotted in the live session.)*
