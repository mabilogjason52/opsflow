# OpsFlow — Inventory, Order & Analytics Platform

Full-stack portfolio project built with **ASP.NET Core 10 (C#)**, **Next.js (TypeScript)**, **SQL Server**, and **Upstash Redis**.

## Tech Stack
- **Backend:** ASP.NET Core 10 Web API, Clean Architecture, EF Core + Dapper, FluentValidation, JWT RBAC, Swagger
- **Frontend:** Next.js (App Router), TypeScript, Tailwind CSS (deployed on Vercel)
- **Database:** Azure SQL Server (CTEs, window functions, query optimization)
- **Caching:** Upstash Redis (cache-aside & Decorator pattern)
- **Design Patterns:** Strategy (pricing/discounts), Factory (report export), Decorator (Redis caching)

## Roadmap
- [x] Monorepo scaffold & Clean Architecture (.NET 10 + Next.js)
- [ ] Domain entities, EF Core migrations, SQL CTE analytics queries
- [ ] GoF patterns, JWT Auth + RBAC, Swagger/OpenAPI
- [ ] Redis caching layer & xUnit tests
- [ ] Next.js dashboard & typed API client
- [ ] Production deployment (Vercel + Railway/Azure + Azure SQL + Upstash)
