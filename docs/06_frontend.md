# Student Bank Wallet — Frontend Architecture

> **Document Type:** Frontend Design & Implementation Guide  
> **Stack:** React 18 + TypeScript 5 + TailwindCSS v4 + Vite  
> **Version:** 1.0.0

---

## 1. Why TailwindCSS over Bootstrap?

| Feature | TailwindCSS ✅ | Bootstrap ❌ |
|---|---|---|
| Philosophy | Utility-first (compose styles in JSX) | Pre-built component classes |
| Bundle size | Tree-shakeable — ships only what you use | Larger default bundle |
| Customisation | Full control via config file | Limited without overrides |
| TypeScript integration | Seamless — no extra TS types needed | Can conflict with custom TS types |
| Dark mode | Built-in `dark:` variant | Requires manual setup |
| Modern design | Pairs with any design system | Opinionated Bootstrap aesthetic |
| React usage | Industry standard with React in 2025+ | Becoming legacy for React projects |

**Decision: TailwindCSS** — better suited for a custom financial dashboard UI with full design control.

---

## 2. Project Setup

### 2.1 Scaffold the Vite + React + TypeScript App

From the project root (`Student_wallet_system/`):

```bash
npm create vite@latest frontend -- --template react-ts
cd frontend
npm install
```

### 2.2 Install TailwindCSS

```bash
npm install -D tailwindcss @tailwindcss/postcss autoprefixer
```

Create `postcss.config.js`:

```js
export default {
  plugins: {
    '@tailwindcss/postcss': {},
    autoprefixer: {},
  },
}
```

Add to `src/index.css`:

```css
@import "tailwindcss";

@import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap');
```

Optional: define design tokens in `src/index.css` using Tailwind v4's `@theme` directive:

```css
@theme {
  --color-primary-50: #eef2ff;
  --color-primary-100: #e0e7ff;
  --color-primary-500: #6366f1;
  --color-primary-600: #4f46e5;
  --color-primary-700: #4338ca;
  --color-primary-900: #312e81;
  --color-success: #22c55e;
  --color-danger: #ef4444;
  --color-warning: #f59e0b;
}
```

### 2.3 Install Additional Dependencies

```bash
# Routing
npm install react-router-dom

# HTTP client
npm install axios

# Form handling + validation
npm install react-hook-form zod @hookform/resolvers

# Type definitions
npm install -D @types/node
```

---

## 3. Application Pages & Routes

| Route | Page Component | Auth Required | Description |
|---|---|---|---|
| `/login` | `LoginPage` | ❌ | Student ID + PIN login form |
| `/register` | `RegisterPage` | ❌ | New student wallet registration |
| `/dashboard` | `DashboardPage` | ✅ | Balance card + quick-action buttons |
| `/deposit` | `DepositPage` | ✅ | Amount input form |
| `/pay` | `PayPage` | ✅ | Service selector + amount |
| `/transfer` | `TransferPage` | ✅ | Receiver ID + amount |
| `/history` | `HistoryPage` | ✅ | Paginated transaction table |
| `/reports` | `ReportsPage` | ✅ | Daily summary + totals charts |
| `/` | Redirect → `/dashboard` | ✅ | Root redirect |

---

## 4. Router Setup (`App.tsx`)

```tsx
// src/App.tsx
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { AuthProvider } from './context/AuthContext'
import ProtectedRoute from './guards/ProtectedRoute'

import LoginPage      from './pages/LoginPage'
import RegisterPage   from './pages/RegisterPage'
import DashboardPage  from './pages/DashboardPage'
import DepositPage    from './pages/DepositPage'
import PayPage        from './pages/PayPage'
import TransferPage   from './pages/TransferPage'
import HistoryPage    from './pages/HistoryPage'
import ReportsPage    from './pages/ReportsPage'

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          {/* Public routes */}
          <Route path="/login"    element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />

          {/* Protected routes */}
          <Route element={<ProtectedRoute />}>
            <Route path="/"          element={<Navigate to="/dashboard" replace />} />
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/deposit"   element={<DepositPage />} />
            <Route path="/pay"       element={<PayPage />} />
            <Route path="/transfer"  element={<TransferPage />} />
            <Route path="/history"   element={<HistoryPage />} />
            <Route path="/reports"   element={<ReportsPage />} />
          </Route>

          {/* Catch-all */}
          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}
```

---

## 5. Authentication Context (`AuthContext.tsx`)

```tsx
// src/context/AuthContext.tsx
import { createContext, useContext, useReducer, ReactNode } from 'react'

interface AuthState {
  token: string | null
  studentId: string | null
  name: string | null
  isAuthenticated: boolean
}

type AuthAction =
  | { type: 'LOGIN'; payload: { token: string; studentId: string; name: string } }
  | { type: 'LOGOUT' }

const initialState: AuthState = {
  token: localStorage.getItem('wallet_token'),
  studentId: localStorage.getItem('wallet_studentId'),
  name: localStorage.getItem('wallet_name'),
  isAuthenticated: !!localStorage.getItem('wallet_token'),
}

function authReducer(state: AuthState, action: AuthAction): AuthState {
  switch (action.type) {
    case 'LOGIN':
      localStorage.setItem('wallet_token', action.payload.token)
      localStorage.setItem('wallet_studentId', action.payload.studentId)
      localStorage.setItem('wallet_name', action.payload.name)
      return { ...action.payload, isAuthenticated: true }
    case 'LOGOUT':
      localStorage.removeItem('wallet_token')
      localStorage.removeItem('wallet_studentId')
      localStorage.removeItem('wallet_name')
      return { token: null, studentId: null, name: null, isAuthenticated: false }
    default:
      return state
  }
}

const AuthContext = createContext<{
  state: AuthState
  dispatch: React.Dispatch<AuthAction>
} | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, dispatch] = useReducer(authReducer, initialState)
  return <AuthContext.Provider value={{ state, dispatch }}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
```

---

## 6. Axios API Client (`api/axiosClient.ts`)

```ts
// src/api/axiosClient.ts
import axios from 'axios'

const axiosClient = axios.create({
  baseURL: 'https://localhost:7xxx/api',  // ← update port to match your backend
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request interceptor: attach JWT token from localStorage
axiosClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('wallet_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Response interceptor: handle 401 globally
axiosClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('wallet_token')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default axiosClient
```

---

## 7. API Service Modules

### `api/authApi.ts`
```ts
import axiosClient from './axiosClient'
import type { LoginRequest, LoginResponse, RegisterRequest } from '../types/auth.types'

export const authApi = {
  login: (data: LoginRequest) =>
    axiosClient.post<LoginResponse>('/auth/login', data),

  register: (data: RegisterRequest) =>
    axiosClient.post('/auth/register', data),
}
```

### `api/walletApi.ts`
```ts
import axiosClient from './axiosClient'
import type { WalletBalance, WalletProfile } from '../types/wallet.types'

export const walletApi = {
  getBalance: () =>
    axiosClient.get<WalletBalance>('/wallet/balance'),

  getProfile: () =>
    axiosClient.get<WalletProfile>('/wallet/profile'),
}
```

### `api/transactionApi.ts`
```ts
import axiosClient from './axiosClient'
import type { DepositRequest, PaymentRequest, TransferRequest, TransactionResponse } from '../types/transaction.types'

export const transactionApi = {
  deposit: (data: DepositRequest) =>
    axiosClient.post<TransactionResponse>('/transactions/deposit', data),

  pay: (data: PaymentRequest) =>
    axiosClient.post<TransactionResponse>('/transactions/pay', data),

  transfer: (data: TransferRequest) =>
    axiosClient.post<TransactionResponse>('/transactions/transfer', data),
}
```

### `api/reportApi.ts`
```ts
import axiosClient from './axiosClient'
import type { DailySummary, Totals } from '../types/api.types'

export const reportApi = {
  getHistory:      () => axiosClient.get<TransactionResponse[]>('/reports/history'),
  getDailySummary: () => axiosClient.get<DailySummary[]>('/reports/daily-summary'),
  getTotals:       () => axiosClient.get<Totals>('/reports/totals'),
}
```

---

## 8. TypeScript Type Definitions

### `types/auth.types.ts`
```ts
export interface LoginRequest {
  studentId: string
  pin: string
}

export interface RegisterRequest {
  studentId: string
  name: string
  email: string
  pin: string
}

export interface LoginResponse {
  token: string
  expiresAt: string
  studentId: string
  name: string
}
```

### `types/transaction.types.ts`
```ts
export type TransactionType = 'Deposit' | 'Payment' | 'TransferOut' | 'TransferIn'

export interface TransactionResponse {
  transactionId: string
  type: TransactionType
  amount: number
  description: string | null
  relatedStudentId: string | null
  balanceAfter: number
  createdAt: string
}

export interface DepositRequest  { amount: number }
export interface PaymentRequest  { serviceName: string; amount: number }
export interface TransferRequest { receiverStudentId: string; amount: number; description?: string }
```

---

## 9. Route Guard (`guards/ProtectedRoute.tsx`)

```tsx
// src/guards/ProtectedRoute.tsx
import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function ProtectedRoute() {
  const { state } = useAuth()
  return state.isAuthenticated ? <Outlet /> : <Navigate to="/login" replace />
}
```

---

## 10. Page Descriptions

### `LoginPage.tsx`
- Form with `studentId` (text) and `pin` (password) fields
- Zod schema: `studentId` min 3 chars, `pin` exactly 4 digits
- On success: dispatches `LOGIN` action, redirects to `/dashboard`
- On locked account: displays red banner with "Account locked" message

### `DashboardPage.tsx`
- Shows balance card with current wallet balance (large, prominent)
- 4 quick-action cards: Deposit, Pay, Transfer, History
- Recent 5 transactions inline (fetched from `/reports/history`)

### `DepositPage.tsx`
- Single amount input with Zod validation (must be > 0)
- Success toast on completion with updated balance shown

### `PayPage.tsx`
- Dropdown for service: `Cafeteria | Printing | Transport`
- Amount input
- Shows current balance before confirmation

### `TransferPage.tsx`
- Receiver Student ID input
- Amount input
- Optional description field
- Shows confirmation step before submitting

### `HistoryPage.tsx`
- Full paginated table of all transactions
- Colour-coded rows: green for incoming, red for outgoing
- Shows transaction type badge (Deposit / Payment / Transfer)

### `ReportsPage.tsx`
- Summary cards: Total Deposited, Total Spent, Net Balance
- Daily summary list (date → in/out totals)

---

## 11. Utility Helpers (`utils/formatters.ts`)

```ts
// src/utils/formatters.ts

export function formatCurrency(amount: number): string {
  return new Intl.NumberFormat('en-ZA', {
    style: 'currency',
    currency: 'ZAR',
  }).format(amount)
}

export function formatDate(isoString: string): string {
  return new Intl.DateTimeFormat('en-ZA', {
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(new Date(isoString))
}

export function getTransactionColor(type: string): string {
  switch (type) {
    case 'Deposit':
    case 'TransferIn':
      return 'text-green-600'
    case 'Payment':
    case 'TransferOut':
      return 'text-red-600'
    default:
      return 'text-gray-600'
  }
}
```

---

## 12. Vite Proxy Configuration (Recommended)

To avoid CORS issues during development, configure Vite to proxy API requests:

```ts
// vite.config.ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'https://localhost:7xxx',   // ← update to your backend port
        changeOrigin: true,
        secure: false,   // allow self-signed certs in dev
      },
    },
  },
})
```

> **Note:** With the Vite proxy, update `axiosClient.ts` base URL to just `/api` instead of `https://localhost:7xxx/api`.

---

## 13. Development Workflow

```bash
# 1. Start backend (from /backend)
cd backend
dotnet run

# 2. Start frontend (from /frontend, separate terminal)
cd frontend
npm run dev

# Frontend: http://localhost:5173
# Backend:  https://localhost:7xxx
# Swagger:  https://localhost:7xxx/swagger
```

---

## 14. Frontend Checklist

- [ ] Vite + React + TypeScript project created
- [ ] TailwindCSS installed and configured
- [ ] React Router installed and routes defined in `App.tsx`
- [ ] `AuthContext` implemented with `useReducer`
- [ ] Axios client created with request/response interceptors
- [ ] API modules created (`authApi`, `walletApi`, `transactionApi`, `reportApi`)
- [ ] TypeScript types defined in `types/`
- [ ] `ProtectedRoute` guard implemented
- [ ] All 8 pages scaffolded and wired to API
- [ ] Form validation with Zod schemas
- [ ] `formatCurrency` and `formatDate` utilities added
- [ ] Vite proxy configured (or backend CORS policy enabled)
- [ ] Responsive layout tested on mobile and desktop
