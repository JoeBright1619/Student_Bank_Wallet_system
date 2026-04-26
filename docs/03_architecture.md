# Student Bank Wallet API — System Architecture

> **Document Type:** Architecture Design  
> **Version:** 1.0.0

> This document covers the **backend** architecture. For the frontend architecture, see [06_frontend.md](./06_frontend.md).

---

## 1. Architectural Pattern

This system follows **Clean Architecture** (also known as Layered Architecture) with a clear separation of concerns:

```
┌─────────────────────────────────────────────────┐
│             Presentation Layer                   │
│          (Controllers / DTOs)                    │
├─────────────────────────────────────────────────┤
│              Business Logic Layer                │
│               (Services)                        │
├─────────────────────────────────────────────────┤
│               Data Access Layer                 │
│         (Repositories / EF Core)                │
├─────────────────────────────────────────────────┤
│                  Database                       │
│          (SQL Server / SQLite)                   │
└─────────────────────────────────────────────────┘
```

### Why Clean Architecture?
- **Separation of concerns** — each layer has a single responsibility.
- **Testability** — services can be unit-tested in isolation using mocks.
- **Extensibility** — new features (e.g., new payment services) can be added without modifying core logic.
- **Maintainability** — changes in one layer don't cascade to others.

---

## 2. Folder Structure

```
Student_wallet_system/
│
├── AGENT_GUIDE.md                 ← AI agent navigation guide (start here)
│
├── docs/                          ← Documentation
│   ├── 01_overview.md
│   ├── 02_requirements.md
│   ├── 03_architecture.md
│   ├── 04_database.md
│   ├── 05_setup_guide.md
│   └── 06_frontend.md
│
├── backend/                       ← ASP.NET Core Web API
│   ├── backend.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Controllers/
│   ├── Models/
│   ├── DTOs/
│   ├── Services/
│   ├── Repositories/
│   ├── Data/
│   ├── Helpers/
│   └── Middleware/
│
└── frontend/                      ← React + TypeScript + TailwindCSS
    ├── package.json
    ├── vite.config.ts
    ├── postcss.config.js
    ├── tsconfig.json
    ├── index.html
    └── src/
        ├── main.tsx               ← Vite entry point
        ├── App.tsx                ← Router setup
        ├── api/                   ← Axios API client layer
        │   ├── axiosClient.ts
        │   ├── authApi.ts
        │   ├── walletApi.ts
        │   ├── transactionApi.ts
        │   └── reportApi.ts
        ├── context/               ← Global state (AuthContext)
        │   └── AuthContext.tsx
        ├── hooks/                 ← Custom React hooks
        │   ├── useAuth.ts
        │   └── useWallet.ts
        ├── pages/                 ← Route-level page components
        │   ├── LoginPage.tsx
        │   ├── RegisterPage.tsx
        │   ├── DashboardPage.tsx
        │   ├── DepositPage.tsx
        │   ├── PayPage.tsx
        │   ├── TransferPage.tsx
        │   ├── HistoryPage.tsx
        │   └── ReportsPage.tsx
        ├── components/            ← Reusable UI components
        │   ├── layout/
        │   │   ├── Navbar.tsx
        │   │   └── Sidebar.tsx
        │   ├── shared/
        │   │   ├── Button.tsx
        │   │   ├── InputField.tsx
        │   │   ├── Card.tsx
        │   │   ├── Badge.tsx
        │   │   └── LoadingSpinner.tsx
        │   └── transactions/
        │       └── TransactionRow.tsx
        ├── guards/                ← Route protection
        │   └── ProtectedRoute.tsx
        ├── types/                 ← TypeScript interfaces & types
        │   ├── auth.types.ts
        │   ├── wallet.types.ts
        │   ├── transaction.types.ts
        │   └── api.types.ts
        └── utils/                 ← Helpers (formatCurrency, formatDate)
            └── formatters.ts
```
    │
    ├── Controllers/               ← HTTP request handlers (Presentation)
    │   ├── AuthController.cs
    │   ├── WalletController.cs
    │   ├── TransactionController.cs
    │   └── ReportController.cs
    │
    ├── Models/                    ← Domain entities (database tables)
    │   ├── Student.cs
    │   ├── Wallet.cs
    │   └── Transaction.cs
    │
    ├── DTOs/                      ← Data Transfer Objects (request/response shapes)
    │   ├── Auth/
    │   │   ├── LoginRequestDto.cs
    │   │   ├── RegisterRequestDto.cs
    │   │   └── LoginResponseDto.cs
    │   ├── Wallet/
    │   │   ├── WalletBalanceDto.cs
    │   │   └── WalletProfileDto.cs
    │   ├── Transaction/
    │   │   ├── DepositRequestDto.cs
    │   │   ├── PaymentRequestDto.cs
    │   │   ├── TransferRequestDto.cs
    │   │   └── TransactionResponseDto.cs
    │   └── Reports/
    │       ├── DailySummaryDto.cs
    │       └── TotalsDto.cs
    │
    ├── Services/                  ← Business logic layer (interfaces + implementations)
    │   ├── Interfaces/
    │   │   ├── IAuthService.cs
    │   │   ├── IWalletService.cs
    │   │   ├── ITransactionService.cs
    │   │   └── IReportService.cs
    │   ├── AuthService.cs
    │   ├── WalletService.cs
    │   ├── TransactionService.cs
    │   └── ReportService.cs
    │
    ├── Repositories/              ← Data access layer (interfaces + implementations)
    │   ├── Interfaces/
    │   │   ├── IStudentRepository.cs
    │   │   ├── IWalletRepository.cs
    │   │   └── ITransactionRepository.cs
    │   ├── StudentRepository.cs
    │   ├── WalletRepository.cs
    │   └── TransactionRepository.cs
    │
    ├── Data/                      ← EF Core DbContext and migrations
    │   ├── AppDbContext.cs
    │   └── Migrations/
    │
    ├── Helpers/                   ← Utility classes
    │   ├── JwtHelper.cs
    │   ├── PinHasher.cs
    │   └── ApiResponse.cs
    │
    └── Middleware/                ← Custom middleware
        └── ExceptionMiddleware.cs
```

---

## 3. Component Descriptions

### 3.1 Controllers (Presentation Layer)
Responsible for receiving HTTP requests, validating input DTOs, calling the appropriate service, and returning HTTP responses. Controllers must **not** contain business logic.

| Controller | Responsibility |
|---|---|
| `AuthController` | Login, Register |
| `WalletController` | Balance check, Profile view |
| `TransactionController` | Deposit, Pay, Transfer |
| `ReportController` | History, Daily summary, Totals |

### 3.2 Services (Business Logic Layer)
Contain all domain rules (e.g., "balance cannot go below zero", "account locks after 3 failures"). Services call repositories for data access and return DTOs to controllers.

| Service | Responsibility |
|---|---|
| `AuthService` | PIN validation, JWT generation, lockout logic |
| `WalletService` | Balance retrieval, profile queries |
| `TransactionService` | Deposit, payment, transfer with rule enforcement |
| `ReportService` | Aggregation queries for reporting |

### 3.3 Repositories (Data Access Layer)
Abstraction over Entity Framework Core. Repositories handle all direct database queries. This allows the service layer to be tested without a real database.

| Repository | Responsibility |
|---|---|
| `StudentRepository` | Find student by ID, update lockout status |
| `WalletRepository` | Get balance, update balance |
| `TransactionRepository` | Create transaction, query history |

### 3.4 Models (Domain Entities)
C# classes that map to database tables via EF Core.

### 3.5 DTOs (Data Transfer Objects)
Separate classes for request payloads (input) and response payloads (output). DTOs prevent over-posting attacks and decouple API shape from database schema.

### 3.6 Helpers
- `JwtHelper` — Generates and validates JWT Bearer Tokens.
- `PinHasher` — BCrypt hashing and verification of student PINs.
- `ApiResponse<T>` — Standardised API response envelope.

### 3.7 Middleware
- `ExceptionMiddleware` — Catches unhandled exceptions globally and returns a consistent error response.

---

## 4. Request Flow (End-to-End)

### Example: Student makes a service payment

```
1. Client sends:
   POST /api/transactions/pay
   Authorization: Bearer <JWT>
   Body: { "serviceName": "Cafeteria", "amount": 45.00 }

2. TransactionController.Pay()
   └── Validates request DTO
   └── Extracts Student ID from JWT claims
   └── Calls TransactionService.PayAsync()

3. TransactionService.PayAsync()
   └── Calls WalletRepository.GetByStudentIdAsync()
   └── Checks: balance >= amount (Business Rule BR-01)
   └── If insufficient → throws InsufficientFundsException
   └── Deducts amount from balance
   └── Calls WalletRepository.UpdateBalanceAsync()
   └── Creates Transaction record (type: Payment)
   └── Calls TransactionRepository.CreateAsync()
   └── Returns TransactionResponseDto

4. TransactionController returns:
   HTTP 200 OK
   {
     "success": true,
     "data": {
       "transactionId": "TXN-0002",
       "type": "Payment",
       "amount": -45.00,
       "description": "Cafeteria",
       "balanceAfter": 455.00,
       "timestamp": "2026-04-26T12:00:00Z"
     }
   }
```

---

## 5. Security Architecture

```
┌──────────────────────────────────┐
│  Client (no token)               │
│  POST /api/auth/login            │
│  { studentId, pin }              │
└──────────────┬───────────────────┘
               │
               ▼
     ┌─────────────────────┐
     │  AuthService        │
     │  - Find student     │
     │  - Verify BCrypt    │
     │  - Check lockout    │
     │  - Issue JWT        │
     └────────┬────────────┘
              │  JWT Token (60 min expiry)
              ▼
┌──────────────────────────────────┐
│  Client (with token)             │
│  POST /api/transactions/deposit  │
│  Authorization: Bearer <token>   │
└──────────────┬───────────────────┘
               │
               ▼
     ┌────────────────────────┐
     │  JWT Middleware (ASP)  │
     │  - Validates signature │
     │  - Checks expiry       │
     │  - Extracts claims     │
     └────────┬───────────────┘
              │  ClaimsPrincipal
              ▼
     ┌─────────────────────┐
     │  Controller         │
     │  [Authorize] attr   │
     └─────────────────────┘
```

### PIN Security
- PINs are **never stored in plain text**.
- On registration: PIN is hashed with BCrypt and stored in the `Students` table.
- On login: the provided PIN is verified against the hash using `BCrypt.Verify()`.

### JWT Token
- Contains claims: `studentId`, `walletId`, `name`.
- Signed with a secret key from `appsettings.json`.
- Expires after **60 minutes**.

---

## 6. Error Handling Strategy

All errors are returned in a consistent envelope format:

```json
{
  "success": false,
  "message": "Insufficient balance. Your current balance is R455.00.",
  "errorCode": "INSUFFICIENT_FUNDS"
}
```

| Scenario | HTTP Status | Error Code |
|---|---|---|
| Wrong PIN | 401 | `INVALID_CREDENTIALS` |
| Account locked | 403 | `ACCOUNT_LOCKED` |
| Insufficient funds | 400 | `INSUFFICIENT_FUNDS` |
| Receiver not found | 404 | `RECEIVER_NOT_FOUND` |
| Invalid input | 422 | `VALIDATION_ERROR` |
| Server error | 500 | `INTERNAL_ERROR` |

---

## 7. Dependency Injection

All services and repositories are registered in `Program.cs` using ASP.NET Core's built-in DI container:

```csharp
// Repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IReportService, ReportService>();
```

---

## 8. API Versioning & Documentation

- **Swagger UI** is enabled in development mode at `/swagger`.
- All endpoints are annotated with XML comments and `[ProducesResponseType]` attributes.
- JWT authentication is configured in Swagger so protected endpoints can be tested directly.

---

## 9. CORS Configuration

For the React frontend (running on `localhost:5173`) to communicate with the API (on `localhost:7xxx`), CORS must be explicitly configured in `Program.cs`:

```csharp
// In Program.cs — add before builder.Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")  // Vite dev server
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// In the middleware pipeline — add before UseAuthentication()
app.UseCors("FrontendPolicy");
```

---

## 10. Frontend Architecture Summary

See [06_frontend.md](./06_frontend.md) for the complete frontend design including:
- Component tree and page layout
- Axios API client configuration
- AuthContext and token management
- Route guards and navigation flow
- TailwindCSS design system
