# OpsFlow — Inventory, Order & Analytics Platform

Full-stack portfolio project built with **ASP.NET Core 10 (C#)**, **Next.js (TypeScript)**, **SQL Server**, and **Upstash Redis**.

## Live Demo
- **Frontend (Vercel):** https://opsflow-rho-plum.vercel.app
- **Backend API Health (Railway Docker):** https://opsflow-production-fc8c8df4.up.railway.app/health

## Tech Stack
- **Backend:** ASP.NET Core 10 Web API, Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`), EF Core + Dapper, FluentValidation, JWT RBAC, Swagger
- **Frontend:** Next.js (App Router), TypeScript, Tailwind CSS (deployed on Vercel)
- **Database:** Azure SQL Server (recursive CTEs, window functions, covering indexes)
- **Caching:** Upstash Redis (cache-aside via GoF Decorator pattern)
- **Design Patterns:** Strategy (pricing/discounts), Factory (CSV/JSON report export), Decorator (distributed caching)
- **Testing:** xUnit unit tests for Strategy & Factory patterns

## Architecture
- `api/` — `.NET 10` Clean Architecture solution + multi-stage `Dockerfile` (deployed on **Railway**)
- `web/` — Next.js TypeScript dashboard with typed API client (deployed on **Vercel**)
- `sql/01_analytics_ctes.sql` — Recursive category tree CTE, monthly revenue window-function CTE, and covering indexes

## Roadmap
- [x] Monorepo scaffold & Clean Architecture (.NET 10 + Next.js)
- [x] Domain entities & SQL Server CTE analytics scripts
- [x] GoF patterns (Strategy, Factory, Decorator), JWT Auth, CORS & xUnit tests
- [x] Next.js dashboard & live Strategy pricing calculator
- [x] Live split deployment (Vercel + Railway Docker)
- [ ] Connect Azure SQL Server + run EF Core migrations & seed data
- [ ] Connect Upstash Redis for live distributed caching
- [ ] JWT Login page & live CTE analytics charts on the dashboard
