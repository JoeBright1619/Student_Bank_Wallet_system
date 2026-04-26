# Student Bank Wallet API — System Overview

> **Project Type:** Practical Assignment — Full-Stack Web Application  
> **Backend:** ASP.NET Core Web API (.NET 10) | Entity Framework Core | SQL Server / SQLite  
> **Frontend:** React 18 + TypeScript + TailwindCSS  
> **Version:** 1.0.0  
> **Last Updated:** April 2026

---

## 1. Introduction

The **Student Bank Wallet System** is a university-grade digital financial platform that allows students to manage money digitally — without the need for physical cash or a traditional bank card. It simulates a real-world ATM / mobile-banking experience through a RESTful Web API built with ASP.NET Core.

Students can:
- 💰 **Store money** (deposit funds into their wallet)
- 💳 **Pay for services** (cafeteria, printing, transport)
- 🔄 **Transfer money** to other registered students
- 📊 **View transaction history** and account statements

---

## 2. Problem Statement

Universities operate multiple payment points (cafeterias, libraries, transport) that currently rely on cash or separate card systems. This leads to:

| Problem | Impact |
|---|---|
| Cash handling delays | Slow service queues |
| No centralised records | Impossible to audit spending |
| Lost/stolen cards | Security risk |
| No spending analytics | Students cannot track budgets |

The Student Wallet API solves all these problems with a unified, secure, auditable digital wallet.

---

## 3. Goals & Objectives

### Primary Goals
1. Provide a **secure authentication** mechanism using Student ID + PIN.
2. Enable **wallet balance management** (deposit, pay, transfer).
3. Enforce **financial rules** (no negative balances, verified receivers).
4. Deliver **reporting endpoints** for per-student and system-wide summaries.

### Secondary Goals
- Account locking after repeated failed login attempts (fraud prevention).
- Immutable transaction logs for auditing.
- Clean, well-documented REST API consumable by any frontend or mobile client.

---

## 4. Scope

### In-Scope
- Student registration & login (PIN-based authentication)
- Wallet account management (balance check, profile view)
- Deposits, service payments, and peer-to-peer transfers
- Transaction history per student
- Daily summary and aggregate reporting
- Account lockout security mechanism
- **React + TypeScript frontend UI** consuming the Web API
- Dashboard, transaction forms, and reporting screens

### Out-of-Scope (for this version)
- Real payment gateway integration (e.g., Stripe, PayFast)
- Native mobile app (iOS / Android)
- Multi-currency support
- Loan / credit functionality

---

## 5. Key Stakeholders

| Stakeholder | Role |
|---|---|
| Students | Primary end-users — perform all wallet operations |
| University Admin | Monitor transactions, unlock accounts, view reports |
| Cashiers / Service Points | Receive payments via the API |
| Developers | Build and maintain the system |

---

## 6. Core Features Summary

```
Authentication
  └── Login with Student ID + PIN
  └── Account lockout after 3 failed attempts

Wallet Management
  └── Check balance
  └── View student profile

Transactions
  └── Deposit money
  └── Pay for services (cafeteria, printing, transport)
  └── Transfer to another student

Reporting
  └── Transaction history per student
  └── Daily transaction summary
  └── Total deposits vs total payments

Frontend UI (React)
  └── Login / Register pages
  └── Dashboard (balance, quick actions)
  └── Deposit, Pay, Transfer forms
  └── Transaction history table
  └── Reports / analytics page
```

---

## 7. Technology Stack

### Backend

| Layer | Technology |
|---|---|
| API Framework | ASP.NET Core Web API (.NET 10) |
| Language | C# 13 |
| ORM | Entity Framework Core 10 |
| Database | SQL Server (production) / SQLite (development) |
| Authentication | JWT Bearer Tokens (stateless) |
| API Documentation | Swagger / OpenAPI |
| Password Hashing | BCrypt.Net |

### Frontend

| Layer | Technology |
|---|---|
| Framework | React 18 |
| Language | TypeScript 5 |
| Styling | TailwindCSS v4 |
| Build Tool | Vite |
| HTTP Client | Axios |
| Routing | React Router v6 |
| State Management | React Context API + useReducer |
| Form Handling | React Hook Form + Zod |

---

## 8. High-Level System Flow

```
┌─────────────────────────────────────┐
│   React Frontend (Vite + TypeScript) │
│   http://localhost:5173              │
│                                     │
│  Login Page → Dashboard → Forms     │
└──────────────┬──────────────────────┘
               │  HTTP (Axios + JWT header)
               ▼
┌─────────────────────────────────────┐
│   ASP.NET Core Web API              │
│   https://localhost:7xxx            │
│                                     │
│  POST /api/auth/login               │
│  GET  /api/wallet/balance           │
│  POST /api/transactions/deposit     │
│  POST /api/transactions/pay         │
│  POST /api/transactions/transfer    │
│  GET  /api/reports/history          │
└──────────────┬──────────────────────┘
               │  Entity Framework Core
               ▼
┌─────────────────────────────────────┐
│   SQL Server / SQLite               │
│   Students, Wallets, Transactions   │
└─────────────────────────────────────┘
```

---

## 9. Document Index

| Document | Description |
|---|---|
| [01_overview.md](./01_overview.md) | This document — system purpose and goals |
| [02_requirements.md](./02_requirements.md) | Functional and non-functional requirements (backend + frontend) |
| [03_architecture.md](./03_architecture.md) | Backend system design, folder structure, API design |
| [04_database.md](./04_database.md) | Entity models, schema, and ERD |
| [05_setup_guide.md](./05_setup_guide.md) | Backend setup and run instructions |
| [06_frontend.md](./06_frontend.md) | Frontend architecture, pages, components, and setup guide |

> **AI Agent:** See [AGENT_GUIDE.md](../AGENT_GUIDE.md) at the project root for token-efficient file navigation guidance.
