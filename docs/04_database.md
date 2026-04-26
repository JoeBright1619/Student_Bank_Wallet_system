# Student Bank Wallet API — Database Design

> **Document Type:** Database Design  
> **Version:** 1.0.0

---

## 1. Database Overview

| Property | Value |
|---|---|
| Database Engine | SQL Server (Production) / SQLite (Development) |
| ORM | Entity Framework Core 10 |
| Migration Tool | `dotnet ef migrations` |
| Schema Pattern | Code-First (models define the schema) |

---

## 2. Entity-Relationship Diagram (ERD)

```
┌──────────────────────────────┐
│           Students           │
├──────────────────────────────┤
│ StudentId (PK)  VARCHAR(20)  │
│ Name            VARCHAR(100) │
│ Email           VARCHAR(150) │
│ PinHash         VARCHAR(255) │
│ FailedAttempts  INT          │
│ IsLocked        BIT          │
│ CreatedAt       DATETIME     │
└──────────────┬───────────────┘
               │ 1
               │
               │ 1
┌──────────────▼───────────────┐
│            Wallets           │
├──────────────────────────────┤
│ WalletId   (PK) GUID         │
│ StudentId  (FK) VARCHAR(20)  │◄─── One-to-One with Students
│ Balance         DECIMAL(18,2)│
│ CreatedAt       DATETIME     │
│ UpdatedAt       DATETIME     │
└──────────────┬───────────────┘
               │ 1
               │
               │ Many
┌──────────────▼───────────────┐
│          Transactions        │
├──────────────────────────────┤
│ TransactionId (PK) GUID      │
│ WalletId      (FK) GUID      │◄─── Many-to-One with Wallets
│ Type              VARCHAR(20)│
│ Amount            DECIMAL    │
│ Description       VARCHAR    │
│ RelatedStudentId  VARCHAR(20)│  ← For transfers: the other party
│ BalanceAfter      DECIMAL    │
│ CreatedAt         DATETIME   │
└──────────────────────────────┘
```

---

## 3. Table Definitions

### 3.1 `Students` Table

Stores all registered students and their authentication credentials.

```sql
CREATE TABLE Students (
    StudentId       VARCHAR(20)   NOT NULL PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(150) NOT NULL UNIQUE,
    PinHash         VARCHAR(255)  NOT NULL,
    FailedAttempts  INT           NOT NULL DEFAULT 0,
    IsLocked        BIT           NOT NULL DEFAULT 0,
    CreatedAt       DATETIME2     NOT NULL DEFAULT GETUTCDATE()
);
```

| Column | Type | Constraints | Description |
|---|---|---|---|
| `StudentId` | `VARCHAR(20)` | PK, NOT NULL | University-issued student number (e.g., STU001) |
| `Name` | `NVARCHAR(100)` | NOT NULL | Full name |
| `Email` | `NVARCHAR(150)` | UNIQUE | Contact email |
| `PinHash` | `VARCHAR(255)` | NOT NULL | BCrypt hash of the 4-digit PIN |
| `FailedAttempts` | `INT` | DEFAULT 0 | Count of consecutive failed logins |
| `IsLocked` | `BIT` | DEFAULT 0 | `1` = account locked, `0` = active |
| `CreatedAt` | `DATETIME2` | DEFAULT UTC | Record creation timestamp |

---

### 3.2 `Wallets` Table

Each student has exactly one wallet. Stores the current balance.

```sql
CREATE TABLE Wallets (
    WalletId    UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    StudentId   VARCHAR(20)      NOT NULL UNIQUE,
    Balance     DECIMAL(18, 2)   NOT NULL DEFAULT 0.00,
    CreatedAt   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT FK_Wallets_Students FOREIGN KEY (StudentId)
        REFERENCES Students(StudentId)
);
```

| Column | Type | Constraints | Description |
|---|---|---|---|
| `WalletId` | `UNIQUEIDENTIFIER` | PK, DEFAULT NEWID() | Auto-generated wallet GUID |
| `StudentId` | `VARCHAR(20)` | FK → Students, UNIQUE | Links to the owning student (1:1) |
| `Balance` | `DECIMAL(18,2)` | DEFAULT 0.00 | Current wallet balance |
| `CreatedAt` | `DATETIME2` | DEFAULT UTC | When the wallet was created |
| `UpdatedAt` | `DATETIME2` | DEFAULT UTC | Last balance update time |

---

### 3.3 `Transactions` Table

Immutable ledger of all financial events. Records are **never updated or deleted**.

```sql
CREATE TABLE Transactions (
    TransactionId     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    WalletId          UNIQUEIDENTIFIER NOT NULL,
    Type              VARCHAR(20)      NOT NULL,
    Amount            DECIMAL(18, 2)   NOT NULL,
    Description       NVARCHAR(255)    NULL,
    RelatedStudentId  VARCHAR(20)      NULL,
    BalanceAfter      DECIMAL(18, 2)   NOT NULL,
    CreatedAt         DATETIME2        NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT FK_Transactions_Wallets FOREIGN KEY (WalletId)
        REFERENCES Wallets(WalletId),

    CONSTRAINT CHK_Transaction_Type CHECK (
        Type IN ('Deposit', 'Payment', 'TransferOut', 'TransferIn')
    )
);
```

| Column | Type | Constraints | Description |
|---|---|---|---|
| `TransactionId` | `UNIQUEIDENTIFIER` | PK, DEFAULT NEWID() | Auto-generated transaction GUID |
| `WalletId` | `UNIQUEIDENTIFIER` | FK → Wallets | The wallet this transaction belongs to |
| `Type` | `VARCHAR(20)` | CHECK constraint | `Deposit`, `Payment`, `TransferOut`, `TransferIn` |
| `Amount` | `DECIMAL(18,2)` | NOT NULL | Always positive; direction implied by `Type` |
| `Description` | `NVARCHAR(255)` | Nullable | Service name for payments; note for transfers |
| `RelatedStudentId` | `VARCHAR(20)` | Nullable | The other party in a transfer |
| `BalanceAfter` | `DECIMAL(18,2)` | NOT NULL | Snapshot of balance after this transaction |
| `CreatedAt` | `DATETIME2` | DEFAULT UTC | Immutable timestamp |

---

## 4. C# Model Definitions

### `Student.cs`
```csharp
public class Student
{
    [Key]
    public string StudentId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PinHash { get; set; } = string.Empty;

    public int FailedAttempts { get; set; } = 0;

    public bool IsLocked { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Wallet? Wallet { get; set; }
}
```

### `Wallet.cs`
```csharp
public class Wallet
{
    [Key]
    public Guid WalletId { get; set; } = Guid.NewGuid();

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; } = 0.00m;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Student? Student { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
```

### `Transaction.cs`
```csharp
public class Transaction
{
    [Key]
    public Guid TransactionId { get; set; } = Guid.NewGuid();

    [Required]
    public Guid WalletId { get; set; }

    [Required, MaxLength(20)]
    public string Type { get; set; } = string.Empty; // Deposit | Payment | TransferOut | TransferIn

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(255)]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string? RelatedStudentId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BalanceAfter { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Wallet? Wallet { get; set; }
}
```

---

## 5. DbContext Configuration

```csharp
// Data/AppDbContext.cs
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Student → Wallet: One-to-One
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Wallet)
            .WithOne(w => w.Student)
            .HasForeignKey<Wallet>(w => w.StudentId);

        // Wallet → Transactions: One-to-Many
        modelBuilder.Entity<Wallet>()
            .HasMany(w => w.Transactions)
            .WithOne(t => t.Wallet)
            .HasForeignKey(t => t.WalletId);

        // Unique index on Student email
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();

        // Unique index: one wallet per student
        modelBuilder.Entity<Wallet>()
            .HasIndex(w => w.StudentId)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
```

---

## 6. Relationships Summary

| Relationship | From | To | Type |
|---|---|---|---|
| Student ↔ Wallet | `Students.StudentId` | `Wallets.StudentId` | One-to-One |
| Wallet ↔ Transaction | `Wallets.WalletId` | `Transactions.WalletId` | One-to-Many |

---

## 7. Transaction Types Reference

| Type | Trigger | Effect on Balance |
|---|---|---|
| `Deposit` | Student tops up wallet | Balance **increases** |
| `Payment` | Student pays a service | Balance **decreases** |
| `TransferOut` | Student sends money | Balance **decreases** |
| `TransferIn` | Student receives money | Balance **increases** |

> **Note:** For a transfer, TWO records are created:
> - One `TransferOut` on the sender's wallet
> - One `TransferIn` on the receiver's wallet
> Both use `RelatedStudentId` to reference the other party.

---

## 8. Data Integrity Rules

| Rule | Enforcement |
|---|---|
| Balance ≥ 0 | Checked in `TransactionService` before any deduction |
| No duplicate student emails | `UNIQUE` index on `Students.Email` |
| One wallet per student | `UNIQUE` index on `Wallets.StudentId` |
| Valid transaction types | `CHECK` constraint on `Transactions.Type` |
| Transactions are immutable | No `UPDATE`/`DELETE` operations in `TransactionRepository` |
| Transfer atomicity | EF Core `DbContext.SaveChangesAsync()` wraps both wallet updates in a single DB transaction |

---

## 9. EF Core Migrations

```bash
# Add initial migration
dotnet ef migrations add InitialCreate --project backend --startup-project backend

# Apply to database
dotnet ef database update --project backend --startup-project backend

# View migration SQL (optional)
dotnet ef migrations script --project backend --startup-project backend
```
