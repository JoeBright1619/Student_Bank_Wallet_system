# Student Bank Wallet API — Setup Guide

> **Document Type:** Developer Setup Guide  
> **Version:** 1.0.0

---

## Prerequisites

Before you begin, ensure the following are installed on your machine:

| Tool | Version | Download |
|---|---|
| .NET SDK | 10.0+ | https://dotnet.microsoft.com/download |
| SQL Server | 2019+ | https://www.microsoft.com/en-us/sql-server |
| SQL Server Management Studio (SSMS) | Any | https://aka.ms/ssms (optional) |
| **Node.js** | **20 LTS+** | **https://nodejs.org** |
| Visual Studio / VS Code | Latest | https://code.visualstudio.com |
| EF Core CLI Tools | 10.0+ | `dotnet tool install -g dotnet-ef` |
| Git | Any | https://git-scm.com |
| Postman or Bruno | Any | https://www.postman.com (optional) |

> **Node.js is required** for the React frontend. If you only need the backend API, you can skip it.

> **Tip:** You can use **SQLite** instead of SQL Server for development — no server installation required. See [Step 4b](#4b-option-b-sqlite-for-development).

---

## Step 1 — Clone the Repository

```bash
git clone <your-repository-url>
cd Student_wallet_system
```

---

## Step 2 — Install Required NuGet Packages

Navigate to the backend project directory and install all required packages:

```bash
cd backend
```

### 2.1 Entity Framework Core

```bash
# EF Core for SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# OR EF Core for SQLite (development-only alternative)
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# EF Core Design (required for migrations)
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### 2.2 Authentication & Security

```bash
# JWT Bearer Token support
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

# BCrypt for PIN hashing
dotnet add package BCrypt.Net-Next
```

### 2.3 Swagger / API Documentation

```bash
# Swagger UI (Swashbuckle)
dotnet add package Swashbuckle.AspNetCore
```

### Verify all packages are installed
```bash
dotnet restore
```

Your `backend.csproj` should now include these references:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.x.x" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.x.x" />
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.x.x" />
  <PackageReference Include="BCrypt.Net-Next" Version="4.x.x" />
  <PackageReference Include="Swashbuckle.AspNetCore" Version="6.x.x" />
</ItemGroup>
```

---

## Step 3 — Create the Project Folder Structure

Run these commands from the `backend/` directory to create the required folders:

```bash
# PowerShell / Windows
mkdir Controllers, Models, DTOs, Services, Repositories, Data, Helpers, Middleware

# Create sub-folders
mkdir DTOs\Auth, DTOs\Wallet, DTOs\Transaction, DTOs\Reports
mkdir Services\Interfaces
mkdir Repositories\Interfaces
mkdir Data\Migrations
```

> **Reference:** See [03_architecture.md](./03_architecture.md) for the complete folder layout.

---

## Step 4a — Configure the Database (SQL Server)

### 4a.1 Create the Database

Open **SQL Server Management Studio** or use the command line:

```sql
-- Run this in SSMS or sqlcmd
CREATE DATABASE StudentWalletDb;
```

### 4a.2 Update `appsettings.json`

Open `backend/appsettings.json` and add the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentWalletDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "StudentWalletApi",
    "Audience": "StudentWalletUsers",
    "ExpiryMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> ⚠️ **Security Warning:** Never commit your `SecretKey` to source control. Use environment variables or User Secrets in production. See [Step 8](#step-8--environment-specific-configuration).

---

## Step 4b — Option B: SQLite (for Development)

If you don't have SQL Server installed, use SQLite:

### 4b.1 Install SQLite package (if not already done)
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

### 4b.2 Update `appsettings.Development.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=student_wallet.db"
  }
}
```

### 4b.3 Register SQLite in `Program.cs` (conditionally)
```csharp
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}
```

---

## Step 5 — Create the DbContext

Create the file `Data/AppDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One Student → One Wallet
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Wallet)
            .WithOne(w => w.Student)
            .HasForeignKey<Wallet>(w => w.StudentId);

        // One Wallet → Many Transactions
        modelBuilder.Entity<Wallet>()
            .HasMany(w => w.Transactions)
            .WithOne(t => t.Wallet)
            .HasForeignKey(t => t.WalletId);

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email).IsUnique();

        modelBuilder.Entity<Wallet>()
            .HasIndex(w => w.StudentId).IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
```

---

## Step 6 — Configure `Program.cs`

Replace the contents of `backend/Program.cs` with the full configuration:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using backend.Data;
using backend.Services;
using backend.Services.Interfaces;
using backend.Repositories;
using backend.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ── Database ────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Authentication (JWT) ─────────────────────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

// ── Dependency Injection ─────────────────────────────────
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IReportService, ReportService>();

// ── Swagger ───────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Student Wallet API", Version = "v1" });

    // JWT support in Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter your JWT token. Example: Bearer eyJhbGci..."
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── CORS (for React frontend) ────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ── Middleware Pipeline ──────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");   // ← must be before UseAuthentication
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

---

## Step 7 — Run EF Core Migrations

From the `backend/` directory, run:

```bash
# Install EF Core CLI tools (once, globally)
dotnet tool install --global dotnet-ef

# Create the initial migration
dotnet ef migrations add InitialCreate

# Apply migration to the database
dotnet ef database update
```

Verify the migration succeeded by checking that the database now contains the `Students`, `Wallets`, and `Transactions` tables.

---

## Step 8 — Environment-Specific Configuration

### Using .NET User Secrets (Recommended for Development)

Never store secrets in `appsettings.json` if you commit to Git. Use .NET User Secrets instead:

```bash
# Initialize user secrets
dotnet user-secrets init

# Set the JWT secret key
dotnet user-secrets set "JwtSettings:SecretKey" "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"

# Set the connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=StudentWalletDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Environment Variables (for Production / CI/CD)

```bash
# Windows PowerShell
$env:ConnectionStrings__DefaultConnection = "Server=prod-server;Database=StudentWalletDb;..."
$env:JwtSettings__SecretKey = "ProductionSecretKey..."
```

---

## Step 9 — Run the Application

```bash
cd backend
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7xxx
      Now listening on: http://localhost:5xxx
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Access Swagger UI

Open your browser and navigate to:
```
https://localhost:7xxx/swagger
```

You should see the **Student Wallet API** Swagger documentation page with all endpoints listed.

---

## Step 10 — Testing the API

### 10.1 Register a Student

```http
POST /api/auth/register
Content-Type: application/json

{
  "studentId": "STU001",
  "name": "John Doe",
  "email": "john.doe@university.ac.za",
  "pin": "1234"
}
```

### 10.2 Login and Get JWT Token

```http
POST /api/auth/login
Content-Type: application/json

{
  "studentId": "STU001",
  "pin": "1234"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR...",
    "expiresAt": "2026-04-26T21:00:00Z"
  }
}
```

### 10.3 Use the Token in Subsequent Requests

Add the JWT to the `Authorization` header:

```http
GET /api/wallet/balance
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR...
```

### 10.4 Deposit Money

```http
POST /api/transactions/deposit
Authorization: Bearer <token>
Content-Type: application/json

{
  "amount": 500.00
}
```

### 10.5 Pay for a Service

```http
POST /api/transactions/pay
Authorization: Bearer <token>
Content-Type: application/json

{
  "serviceName": "Cafeteria",
  "amount": 45.00
}
```

### 10.6 Transfer Money

```http
POST /api/transactions/transfer
Authorization: Bearer <token>
Content-Type: application/json

{
  "receiverStudentId": "STU002",
  "amount": 100.00,
  "description": "Lunch split"
}
```

---

## Common Issues & Troubleshooting

| Issue | Cause | Fix |
|---|---|---|
| `SqlException: Cannot open database` | DB not created or wrong connection string | Verify connection string; run `dotnet ef database update` |
| `401 Unauthorized` on protected endpoints | Missing or expired JWT | Login again and use the new token |
| `System.MissingMethodException` on migration | Package version mismatch | Ensure all EF Core packages match .NET version (e.g., all `10.x.x`) |
| `dotnet ef: command not found` | EF CLI not installed | Run `dotnet tool install --global dotnet-ef` |
| Swagger not loading | App not in Development mode | Set `ASPNETCORE_ENVIRONMENT=Development` or check `launchSettings.json` |
| BCrypt hash fails | `BCrypt.Net-Next` not installed | Run `dotnet add package BCrypt.Net-Next` |
| CORS error in browser | Missing CORS policy or wrong origin | Ensure `UseCors("FrontendPolicy")` is in `Program.cs` and origin matches Vite port |
| Frontend `401` despite having a token | Token not attached to request | Check Axios interceptor in `axiosClient.ts` |

---

## Quick Reference — Useful Commands

```bash
# Run the application
dotnet run

# Run with hot-reload
dotnet watch run

# Add a new migration
dotnet ef migrations add <MigrationName>

# Apply all pending migrations
dotnet ef database update

# Rollback to a specific migration
dotnet ef database update <PreviousMigrationName>

# Remove the last migration (if not applied)
dotnet ef migrations remove

# List all migrations
dotnet ef migrations list

# Build without running
dotnet build

# Restore packages
dotnet restore
```

---

## Project Structure Quick Reference

```
backend/
├── Controllers/        ← HTTP Endpoints
├── Models/             ← Database Entities
├── DTOs/               ← Request & Response shapes
├── Services/           ← Business Logic
├── Repositories/       ← Data Access
├── Data/               ← DbContext + Migrations
├── Helpers/            ← JWT, BCrypt, ApiResponse utilities
├── Middleware/         ← Global error handling
├── Program.cs          ← Entry point & DI setup
└── appsettings.json    ← Configuration
```

> **Backend done? Next:** Set up the React frontend by following [06_frontend.md](./06_frontend.md).

> **AI Agent:** See [AGENT_GUIDE.md](../AGENT_GUIDE.md) at the project root for token-efficient file navigation.
