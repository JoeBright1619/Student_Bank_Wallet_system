# Student Bank Wallet System

A university digital wallet platform built as a practical assignment.  
Students can deposit money, pay for services (cafeteria, printing, transport), and transfer funds to each other.

## Stack

| Layer | Technology |
|---|---|
| Backend API | ASP.NET Core Web API (.NET 10) |
| Database | SQL Server / SQLite (EF Core) |
| Frontend | React 18 + TypeScript + TailwindCSS (Vite) |

## Project Structure

```
Student_wallet_system/
├── AGENT_GUIDE.md   ← AI agent instructions (read this first)
├── docs/            ← Full documentation (overview, requirements, architecture, DB, setup)
├── backend/         ← ASP.NET Core Web API
└── frontend/        ← React + TypeScript + TailwindCSS
```

## Quick Start

### Backend
```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
# API:     https://localhost:7xxx
# Swagger: https://localhost:7xxx/swagger
```

### Frontend
```bash
cd frontend
npm install
npm run dev
# App: http://localhost:5173
```

## Documentation

See the [`docs/`](./docs/) folder for full implementation guides:

| Doc | Description |
|---|---|
| [01_overview.md](./docs/01_overview.md) | System goals and stakeholders |
| [02_requirements.md](./docs/02_requirements.md) | Full feature & API requirements |
| [03_architecture.md](./docs/03_architecture.md) | Backend architecture & folder layout |
| [04_database.md](./docs/04_database.md) | Database schema & EF Core models |
| [05_setup_guide.md](./docs/05_setup_guide.md) | Step-by-step backend setup |
| [06_frontend.md](./docs/06_frontend.md) | Frontend architecture & component guide |
