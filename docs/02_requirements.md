# Student Bank Wallet API — System Requirements

> **Document Type:** Requirements Specification  
> **Version:** 1.0.0

---

## 1. Functional Requirements

Functional requirements describe **what the system must do**.

---

### FR-01: Authentication & Security

| ID | Requirement |
|---|---|
| FR-01.1 | A student must be able to log in using their **Student ID** and **PIN**. |
| FR-01.2 | The system must **validate** the PIN against the stored (hashed) value. |
| FR-01.3 | The system must **lock the account** after **3 consecutive failed** login attempts. |
| FR-01.4 | A locked account must **not** allow any transactions. |
| FR-01.5 | On successful login, the system must return a **JWT Bearer Token** with an expiry. |
| FR-01.6 | All wallet and transaction endpoints must require a **valid, unexpired JWT token**. |

---

### FR-02: Wallet Account Management

| ID | Requirement |
|---|---|
| FR-02.1 | Each student must have exactly **one wallet account** linked to their profile. |
| FR-02.2 | A wallet must store: Wallet ID, Student ID, Name, and Balance. |
| FR-02.3 | A student must be able to **check their current balance**. |
| FR-02.4 | A student must be able to **view their profile** (name, student ID, wallet ID). |
| FR-02.5 | The initial wallet balance on registration must be **0.00**. |

---

### FR-03: Transactions — Deposit

| ID | Requirement |
|---|---|
| FR-03.1 | A student must be able to **deposit money** into their own wallet. |
| FR-03.2 | The deposit amount must be a **positive number greater than zero**. |
| FR-03.3 | After a successful deposit, the wallet **balance must be updated immediately**. |
| FR-03.4 | Every deposit must create an **immutable transaction record**. |

---

### FR-04: Transactions — Service Payment

| ID | Requirement |
|---|---|
| FR-04.1 | A student must be able to **pay for a university service** (cafeteria, printing, transport). |
| FR-04.2 | The system must **validate** that the student has a sufficient balance before processing. |
| FR-04.3 | If the balance is insufficient, the system must **reject the payment** with a clear error. |
| FR-04.4 | On success, the balance must be **deducted** and a transaction record created. |
| FR-04.5 | The payment record must capture the **service name** and the **amount**. |

---

### FR-05: Transactions — Transfer

| ID | Requirement |
|---|---|
| FR-05.1 | A student must be able to **transfer money** to another registered student. |
| FR-05.2 | The system must **validate that the receiver exists** before processing. |
| FR-05.3 | The system must **validate** that the sender has sufficient balance. |
| FR-05.4 | A transfer must **atomically** deduct from the sender and credit the receiver. |
| FR-05.5 | Both the sender and receiver must have **transaction records** created. |
| FR-05.6 | A student must **not** be able to transfer money to themselves. |

---

### FR-06: Transaction History & Reporting

| ID | Requirement |
|---|---|
| FR-06.1 | A student must be able to retrieve their **full transaction history**. |
| FR-06.2 | The system must provide a **daily transaction summary** (date-grouped totals). |
| FR-06.3 | The system must expose a **total deposits vs total payments** comparison endpoint. |
| FR-06.4 | Reports must be filterable by **student** and optionally by **date range**. |

---

### FR-07: Frontend User Interface (React + TypeScript)

| ID | Requirement |
|---|---|
| FR-07.1 | The frontend must provide a **Login page** where a student enters their Student ID and PIN. |
| FR-07.2 | The frontend must provide a **Register page** to create a new student wallet account. |
| FR-07.3 | After login, the student must be taken to a **Dashboard** showing their balance and quick-action buttons. |
| FR-07.4 | The frontend must provide a **Deposit form** with amount validation before submission. |
| FR-07.5 | The frontend must provide a **Pay form** with a service-name selector and amount field. |
| FR-07.6 | The frontend must provide a **Transfer form** with receiver Student ID and amount fields. |
| FR-07.7 | The frontend must display a **Transaction History** table with type, amount, description, and date. |
| FR-07.8 | The frontend must display a **Reports page** showing daily summaries and total deposits vs payments. |
| FR-07.9 | The frontend must **store the JWT token** in memory or `localStorage` and attach it to all API calls. |
| FR-07.10 | Protected routes must **redirect unauthenticated users** to the Login page. |
| FR-07.11 | The frontend must display **meaningful error messages** from API responses (e.g., insufficient funds). |
| FR-07.12 | The UI must be **responsive** and usable on both desktop and mobile screen sizes. |

---

## 2. Non-Functional Requirements

Non-functional requirements describe **how well the system performs**.

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Security | PINs must be **hashed** (BCrypt) before storage — never stored in plain text. |
| NFR-02 | Security | JWT tokens must expire after **60 minutes** of inactivity. |
| NFR-03 | Security | All communication must use **HTTPS** (TLS). |
| NFR-04 | Reliability | All financial operations (deposit, pay, transfer) must be wrapped in **database transactions** to prevent partial updates. |
| NFR-05 | Performance | All API responses must return within **500ms** under normal load. |
| NFR-06 | Maintainability | The system must follow **Clean Architecture** (Controllers → Services → Repositories). |
| NFR-07 | Testability | All service-layer methods must be testable via unit tests. |
| NFR-08 | Documentation | All endpoints must be documented via **Swagger / OpenAPI**. |
| NFR-09 | Scalability | The architecture must support adding new service types (FR-04) without changing core logic. |
| NFR-10 | Auditability | Transaction records must be **immutable** — no updates or deletes allowed after creation. |
| NFR-11 | Frontend | The React app must communicate with the API exclusively via **Axios** with a centralised API client. |
| NFR-12 | Frontend | The JWT token must be attached to every protected request via an **Axios request interceptor**. |
| NFR-13 | Frontend | All forms must perform **client-side validation** using Zod schemas before sending to the API. |
| NFR-14 | Frontend | The UI must use **TailwindCSS** utility classes — no inline styles or external CSS frameworks. |
| NFR-15 | Frontend | The app must enable **CORS** communication between `localhost:5173` (Vite) and `localhost:7xxx` (API). |

---

## 3. API Endpoint Requirements

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|---|---|---|---|
| `POST` | `/api/auth/login` | Login with Student ID + PIN, receive JWT | ❌ |
| `POST` | `/api/auth/register` | Register a new student wallet account | ❌ |

### Wallet Endpoints

| Method | Endpoint | Description | Auth Required |
|---|---|---|---|
| `GET` | `/api/wallet/balance` | Get own wallet balance | ✅ JWT |
| `GET` | `/api/wallet/profile` | Get student profile and wallet info | ✅ JWT |

### Transaction Endpoints

| Method | Endpoint | Description | Auth Required |
|---|---|---|---|
| `POST` | `/api/transactions/deposit` | Deposit money into own wallet | ✅ JWT |
| `POST` | `/api/transactions/pay` | Pay for a university service | ✅ JWT |
| `POST` | `/api/transactions/transfer` | Transfer money to another student | ✅ JWT |

### Reporting Endpoints

| Method | Endpoint | Description | Auth Required |
|---|---|---|---|
| `GET` | `/api/reports/history` | Get transaction history for authenticated student | ✅ JWT |
| `GET` | `/api/reports/daily-summary` | Get daily transaction summary | ✅ JWT |
| `GET` | `/api/reports/totals` | Get total deposits vs total payments | ✅ JWT |

---

## 4. Business Rules

| Rule | Description |
|---|---|
| BR-01 | Wallet balance can **never go below 0.00**. |
| BR-02 | A student account is **locked** after exactly 3 failed PIN attempts. |
| BR-03 | A locked student **cannot** log in or perform any operation. |
| BR-04 | Transfers can only be made to **existing, registered** students. |
| BR-05 | Self-transfers are **not permitted**. |
| BR-06 | Deposit, payment, and transfer amounts must be **> 0.00**. |
| BR-07 | Transaction records are **append-only** (no updates or deletes). |

---

## 5. Request & Response Contracts

### Login Request
```json
{
  "studentId": "STU001",
  "pin": "1234"
}
```

### Login Response
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR...",
  "expiresAt": "2026-04-26T21:00:00Z",
  "studentId": "STU001",
  "name": "John Doe"
}
```

### Deposit Request
```json
{
  "amount": 500.00
}
```

### Payment Request
```json
{
  "serviceName": "Cafeteria",
  "amount": 45.00
}
```

### Transfer Request
```json
{
  "receiverStudentId": "STU002",
  "amount": 100.00,
  "description": "Lunch payment"
}
```

### Transaction History Response
```json
[
  {
    "transactionId": "TXN-0001",
    "type": "Deposit",
    "amount": 500.00,
    "description": "Wallet top-up",
    "timestamp": "2026-04-26T10:00:00Z",
    "balanceAfter": 500.00
  },
  {
    "transactionId": "TXN-0002",
    "type": "Payment",
    "amount": -45.00,
    "description": "Cafeteria",
    "timestamp": "2026-04-26T12:00:00Z",
    "balanceAfter": 455.00
  }
]
```
