# AGENT_GUIDE.md — Student Bank Wallet System

> **Purpose:** Token-efficient navigation guide for AI agents (Copilot, Cursor, Claude, Gemini, etc.)  
> **Rule:** Read ONLY the files relevant to your current task. Do not load the full codebase.

---

## Project at a Glance

```
Student_wallet_system/
├── AGENT_GUIDE.md          ← You are here
├── docs/                   ← All documentation
└── backend/                ← ASP.NET Core API (.NET 10)
└── frontend/               ← React + TypeScript + TailwindCSS (Vite)
```

**Backend runs on:** `https://localhost:7xxx`  
**Frontend runs on:** `http://localhost:5173`  
**Database:** SQL Server (prod) / SQLite (dev) via Entity Framework Core

---

## ⚠️ Commit Workflow — MANDATORY

> **Every AI agent working on this project MUST follow this workflow without exception.**

### The Rule

```
Implement one task  →  Provide commit message  →  STOP
                                                     ↓
                              User reviews changes in VS Code / Git
                                                     ↓
                              User runs:  git add . && git commit -m "..."
                                                     ↓
                              User says:  "continue"  →  Agent starts next task
```

**Do NOT proceed to the next task until the user explicitly says "continue" (or equivalent).**  
**Do NOT run `git add`, `git commit`, or `git push` yourself.** The user commits manually.

---

### Commit Message Format

All commit messages must follow the **Conventional Commits** standard:

```
<type>(<scope>): <short summary>

[optional body — explain WHY, not WHAT]

[optional footer — e.g. Closes #12, BREAKING CHANGE: ...]
```

#### Types

| Type | When to use |
|---|---|
| `feat` | A new feature or endpoint |
| `fix` | A bug fix |
| `refactor` | Code restructure with no behaviour change |
| `docs` | Documentation changes only |
| `chore` | Setup, config, dependencies, tooling |
| `test` | Adding or updating tests |
| `style` | Formatting, whitespace (no logic change) |

#### Scopes (use the relevant area)

| Scope | Meaning |
|---|---|
| `auth` | Authentication / login / JWT |
| `wallet` | Wallet balance and profile |
| `transactions` | Deposit, pay, transfer |
| `reports` | History, daily summary, totals |
| `db` | Database models, migrations, DbContext |
| `config` | `Program.cs`, `appsettings.json`, CORS, DI |
| `frontend` | Any React / TypeScript / TailwindCSS change |
| `docs` | Files in `docs/` or `AGENT_GUIDE.md` |

#### Examples

```
feat(auth): implement login endpoint with PIN validation and account lockout

- POST /api/auth/login validates Student ID + BCrypt PIN
- Increments FailedAttempts on wrong PIN; locks account at 3
- Returns signed JWT on success (60 min expiry)
```

```
feat(transactions): add deposit and payment endpoints

- POST /api/transactions/deposit — validates amount > 0, updates balance
- POST /api/transactions/pay — checks sufficient funds, deducts balance
- Both endpoints create immutable Transaction records
```

```
feat(frontend): scaffold Vite + React + TypeScript + TailwindCSS project

- Initialised with `npm create vite@latest`
- Configured TailwindCSS with custom primary colour palette
- Added Inter font via Google Fonts
```

```
fix(transactions): prevent negative balance on concurrent transfers

Wraps sender deduction and receiver credit in a single EF Core
SaveChangesAsync call to ensure atomicity.
```

```
chore(config): add CORS policy for React frontend on localhost:5173
```

```
docs(agent-guide): add commit workflow instructions
```

---

### After Each Task — Template to Copy

When you (the agent) finish a task, output this block and then stop:

```
---
✅ Task complete.

📝 Suggested commit message:

feat(scope): short summary of what was implemented

- Bullet point describing key change 1
- Bullet point describing key change 2
- Bullet point describing key change 3

---
Please review the changes, then run:

  git add .
  git commit -m "feat(scope): short summary of what was implemented"

Tell me "continue" when you're ready for the next task.
```

---

## Quick Lookup Table

Use this table to find the right file without reading everything.

| I want to know about... | Read this file |
|---|---|
| What this system does (overview, goals, stakeholders) | [`docs/01_overview.md`](./docs/01_overview.md) |
| What the system must do (feature list, rules, API contract) | [`docs/02_requirements.md`](./docs/02_requirements.md) |
| Backend folder structure, layers, request flow | [`docs/03_architecture.md`](./docs/03_architecture.md) |
| Database tables, C# models, relationships, ERD | [`docs/04_database.md`](./docs/04_database.md) |
| How to install, configure, and run the backend | [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) |
| Frontend pages, components, Axios setup, TailwindCSS | [`docs/06_frontend.md`](./docs/06_frontend.md) |
| API endpoints (full list with auth requirements) | [`docs/02_requirements.md`](./docs/02_requirements.md) § 3 |
| Business rules (no negative balance, lockout, etc.) | [`docs/02_requirements.md`](./docs/02_requirements.md) § 4 |
| Database schema (SQL) | [`docs/04_database.md`](./docs/04_database.md) § 3 |
| C# Entity models (`Student`, `Wallet`, `Transaction`) | [`docs/04_database.md`](./docs/04_database.md) § 4 |
| `AppDbContext` and EF Core relationships | [`docs/04_database.md`](./docs/04_database.md) § 5 |
| CORS configuration | [`docs/03_architecture.md`](./docs/03_architecture.md) § 9 |
| JWT setup in `Program.cs` | [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) § 6 |
| Frontend routing (`App.tsx`) | [`docs/06_frontend.md`](./docs/06_frontend.md) § 4 |
| AuthContext & token management | [`docs/06_frontend.md`](./docs/06_frontend.md) § 5 |
| Axios client & interceptors | [`docs/06_frontend.md`](./docs/06_frontend.md) § 6 |
| TypeScript types for the API | [`docs/06_frontend.md`](./docs/06_frontend.md) § 8 |
| How to run EF Core migrations | [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) § 7 |
| Troubleshooting common errors | [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) — Troubleshooting table |
| Vite proxy setup | [`docs/06_frontend.md`](./docs/06_frontend.md) § 12 |

---

## Task-Based Reading Guide

### "I need to implement a new API endpoint"
1. [`docs/02_requirements.md`](./docs/02_requirements.md) § 3 — Check API endpoint table
2. [`docs/03_architecture.md`](./docs/03_architecture.md) § 3 — Understand Controller → Service → Repository flow
3. [`docs/04_database.md`](./docs/04_database.md) § 4 — Check if you need a new model
4. Open the relevant `Controllers/`, `Services/`, `Repositories/` files in `backend/`

---

### "I need to add a new frontend page"
1. [`docs/06_frontend.md`](./docs/06_frontend.md) § 3 — Check the pages/routes table
2. [`docs/06_frontend.md`](./docs/06_frontend.md) § 4 — See how `App.tsx` router is structured
3. [`docs/06_frontend.md`](./docs/06_frontend.md) § 7 — Check which API module to call
4. Open `frontend/src/pages/` and `frontend/src/api/`

---

### "I need to modify the database schema"
1. [`docs/04_database.md`](./docs/04_database.md) § 3 — Review current table definitions
2. [`docs/04_database.md`](./docs/04_database.md) § 5 — Review `AppDbContext` config
3. Edit the relevant model in `backend/Models/`
4. Run `dotnet ef migrations add <Name>` then `dotnet ef database update`

---

### "I need to debug an authentication issue"
1. [`docs/03_architecture.md`](./docs/03_architecture.md) § 5 — Security architecture diagram
2. [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) § 6 — `Program.cs` JWT configuration
3. [`docs/06_frontend.md`](./docs/06_frontend.md) § 6 — Axios interceptor for token attachment
4. Check `backend/Helpers/JwtHelper.cs` and `backend/Services/AuthService.cs`

---

### "I need to fix a CORS error"
1. [`docs/03_architecture.md`](./docs/03_architecture.md) § 9 — CORS policy code
2. [`docs/06_frontend.md`](./docs/06_frontend.md) § 12 — Vite proxy alternative
3. Edit `backend/Program.cs` to add/update CORS policy

---

### "I need to understand a business rule"
1. [`docs/02_requirements.md`](./docs/02_requirements.md) § 4 — Business rules table (BR-01 to BR-07)
2. [`docs/02_requirements.md`](./docs/02_requirements.md) § 1 — Functional requirements (FR-01 to FR-07)
3. Find the enforcement point in `backend/Services/TransactionService.cs`

---

### "I need to set up the project from scratch"
1. [`docs/01_overview.md`](./docs/01_overview.md) — Understand what you're building
2. [`docs/05_setup_guide.md`](./docs/05_setup_guide.md) — Backend setup (Steps 1–10)
3. [`docs/06_frontend.md`](./docs/06_frontend.md) § 2 — Frontend setup
4. [`docs/06_frontend.md`](./docs/06_frontend.md) § 13 — Development workflow

---

## Backend Source File Map

> Read these only when implementing or debugging, not for orientation.

| File | Purpose |
|---|---|
| `backend/Program.cs` | App entry point — DI, middleware, JWT, CORS, Swagger |
| `backend/appsettings.json` | Connection string, JWT secret, logging config |
| `backend/Data/AppDbContext.cs` | EF Core DbContext — entity sets and relationships |
| `backend/Models/Student.cs` | Student entity — StudentId, Name, PinHash, IsLocked |
| `backend/Models/Wallet.cs` | Wallet entity — WalletId, Balance |
| `backend/Models/Transaction.cs` | Transaction entity — Type, Amount, BalanceAfter |
| `backend/Controllers/AuthController.cs` | POST /api/auth/login, POST /api/auth/register |
| `backend/Controllers/WalletController.cs` | GET /api/wallet/balance, GET /api/wallet/profile |
| `backend/Controllers/TransactionController.cs` | POST deposit / pay / transfer |
| `backend/Controllers/ReportController.cs` | GET history / daily-summary / totals |
| `backend/Services/AuthService.cs` | PIN verify, JWT issue, lockout logic |
| `backend/Services/TransactionService.cs` | Financial rules (no negative balance, atomic transfer) |
| `backend/Helpers/JwtHelper.cs` | Token generation and validation |
| `backend/Helpers/PinHasher.cs` | BCrypt hash and verify |

---

## Frontend Source File Map

> Read these only when implementing or debugging frontend features.

| File | Purpose |
|---|---|
| `frontend/src/App.tsx` | Router — all routes defined here |
| `frontend/src/api/axiosClient.ts` | Base Axios instance with JWT interceptor |
| `frontend/src/api/authApi.ts` | login(), register() |
| `frontend/src/api/walletApi.ts` | getBalance(), getProfile() |
| `frontend/src/api/transactionApi.ts` | deposit(), pay(), transfer() |
| `frontend/src/api/reportApi.ts` | getHistory(), getDailySummary(), getTotals() |
| `frontend/src/context/AuthContext.tsx` | Global auth state (token, studentId, name) |
| `frontend/src/guards/ProtectedRoute.tsx` | Redirects unauthenticated users to /login |
| `frontend/src/types/auth.types.ts` | LoginRequest, RegisterRequest, LoginResponse |
| `frontend/src/types/transaction.types.ts` | TransactionResponse, DepositRequest, etc. |
| `frontend/src/utils/formatters.ts` | formatCurrency(), formatDate(), getTransactionColor() |
| `frontend/src/pages/LoginPage.tsx` | Login form (Student ID + PIN) |
| `frontend/src/pages/DashboardPage.tsx` | Balance card + quick actions |
| `frontend/src/pages/TransferPage.tsx` | Transfer form with receiver validation |
| `frontend/src/pages/HistoryPage.tsx` | Full transaction history table |
| `frontend/src/pages/ReportsPage.tsx` | Analytics — totals + daily summary |
| `frontend/vite.config.ts` | Vite proxy to backend API |
| `frontend/postcss.config.js` | TailwindCSS v4 PostCSS plugin setup |
| `frontend/src/index.css` | TailwindCSS v4 import and design tokens |

---

## Key Constraints (Always Enforce)

| # | Rule | Where enforced |
|---|---|---|
| 1 | Balance can never go below **0.00** | `TransactionService.cs` |
| 2 | Account locks after **3 failed PIN attempts** | `AuthService.cs` |
| 3 | Self-transfers are **not allowed** | `TransactionService.cs` |
| 4 | Transfer requires **receiver to exist** | `StudentRepository.cs` |
| 5 | PINs stored as **BCrypt hash** only | `AuthService.cs` + `PinHasher.cs` |
| 6 | JWT expires after **60 minutes** | `JwtHelper.cs` + `appsettings.json` |
| 7 | Transactions are **append-only** (no update/delete) | `TransactionRepository.cs` |
| 8 | All financial ops wrapped in **DB transactions** | `TransactionService.cs` |

---

## Technology Versions

| Technology | Version |
|---|---|
| .NET / C# | 10 / 13 |
| Entity Framework Core | 10.x |
| ASP.NET Core | 10.x |
| React | 18.x |
| TypeScript | 5.x |
| TailwindCSS | 4.x |
| Vite | 5.x |
| Axios | 1.x |
| React Router | 6.x |
| React Hook Form | 7.x |
| Zod | 3.x |
