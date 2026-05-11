# 🏪 Store Manager System

> A production-grade RESTful API for store and product management — built with **ASP.NET Core**, **Clean Architecture**, **CQRS**, and **Claims-based Authorization**.

<p align="left">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=flat-square&logo=dotnet" />
  <img src="https://img.shields.io/badge/EF_Core-ORM-512BD4?style=flat-square" />
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=flat-square&logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/Architecture-Clean-brightgreen?style=flat-square" />
  <img src="https://img.shields.io/badge/Pattern-CQRS_%2B_MediatR-blue?style=flat-square" />
  <img src="https://img.shields.io/badge/Auth-JWT_%2B_Claims-orange?style=flat-square" />
  <img src="https://img.shields.io/badge/Status-In_Progress-yellow?style=flat-square" />
</p>

---

## 📌 Overview

**Store Manager System** is a backend API designed to handle product and store operations with a focus on scalability and maintainability. Built using **Clean Architecture** with full **JWT authentication**, **claims-based authorization**, **CQRS pattern via MediatR**, **Soft Delete**, **Audit History**, and an **auto-seeded roles & permissions system**.

---

## ✨ Features

- 🔐 **JWT Authentication** — Login endpoint returning signed JWT with user id, email, full name, role, and permissions embedded as claims
- 🛡️ **Claims-Based Authorization** — One policy per permission, enforced via `[Authorize(Policy = "...")]` on every endpoint
- 👥 **Role Management** — Three roles (`ProjectManager`, `Supervisor`, `WarehouseManager`) with auto-seeded claims on startup
- 📦 **Product Management** — Create, soft-delete, change status, get all (with filtering & pagination), get by id
- 🔄 **Product Status History** — Every status change is recorded with old/new values and full audit trail
- 👤 **User Management** — Create users, get all (paginated), get by id — with role assignment
- 📊 **Statistics Dashboard** — Aggregated counts for products (by status), status changes, and users (active/inactive) — protected by `statistics:view`
- 🗑️ **Soft Delete** — Safe deletion with automatic query filter via EF Core global filter
- 🕵️ **Audit History** — `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy` tracked via EF Core interceptor
- ✅ **FluentValidation** — Request validation via MediatR pipeline behavior
- 🗃️ **DB View** — `vw_UsersWithRoles` view for users joined with their roles, mapped as a keyless entity
- 🌱 **Auto Seeder** — Roles, claims, and admin user seeded automatically on startup

---

## 🔐 Permissions Map

| Permission | ProjectManager | Supervisor | WarehouseManager |
|---|:---:|:---:|:---:|
| `products:view` | — | — | — |
| `products:create` | ✅ | ✅ | ✅ |
| `products:delete` | ✅ | ✅ | ✅ |
| `products:change-status` | ✅ | ✅ | ✅ |
| `productsHistories:view` | ✅ | ✅ | — |
| `users:view` | ✅ | — | — |
| `users:create` | ✅ | — | — |
| `statistics:view` | ✅ | ✅ | — |

---

## 🌐 API Endpoints

### Auth
| Method | Endpoint | Permission |
|---|---|---|
| `POST` | `/api/auth/login` | Public |

### Products
| Method | Endpoint | Permission |
|---|---|---|
| `GET` | `/api/products` | `products:view` |
| `GET` | `/api/products/{id}` | `products:view` |
| `POST` | `/api/products` | `products:create` |
| `DELETE` | `/api/products/{id}` | `products:delete` |
| `PATCH` | `/api/products/{id}/status` | `products:change-status` |

### Product Status History
| Method | Endpoint | Permission |
|---|---|---|
| `GET` | `/api/productstatushistory/product-status-histories` | `productsHistories:view` |

### Users
| Method | Endpoint | Permission |
|---|---|---|
| `GET` | `/api/user` | `users:view` |
| `GET` | `/api/user/{id}` | `users:view` |
| `POST` | `/api/user` | `users:create` |

### Roles
| Method | Endpoint | Permission |
|---|---|---|
| `GET` | `/api/roles` | — |
| `GET` | `/api/roles/{id}/claims` | — |

### Statistics
| Method | Endpoint | Permission |
|---|---|---|
| `GET` | `/api/statistics` | `statistics:view` |

---

## 🏗️ Architecture

```
StoreManager.Solution/
├── APIs/
│   └── StoreManager.APIs/            # Controllers, Program.cs
├── Application/
│   ├── StoreManager.Application/     # CQRS Handlers, Validators, Mapping
│   └── StoreManager.Application.Abstraction/  # Contracts (DTOs), Interfaces
├── Domain/
│   └── StoreManager.Domain/          # Entities, Enums, Constants (AppClaims, AppRoles)
├── Infrastructure/
│   ├── StoreManager.Infrastructure.Auth/         # JWT Token Generator
│   └── StoreManager.Infrastructure.Persistence/  # DbContext, Migrations, Seeders, Interceptors
└── Shared/
    └── Enums/                        # ProductStatus enum
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 10 |
| Language | C# |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Authentication | JWT Bearer + ASP.NET Identity |
| Authorization | Claims-based policies |
| Pattern | CQRS + MediatR |
| Validation | FluentValidation (pipeline behavior) |
| Mapping | AutoMapper |
| API Docs | Scalar (OpenAPI) |
| Architecture | Clean Architecture |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)

### Installation

```bash
# 1. Clone the repository
git clone https://github.com/Mariam-SM/StoreManager.Solution.git
cd StoreManager.Solution

# 2. Restore dependencies
dotnet restore

# 3. Update connection string in appsettings.json
#    "ConnectionStrings": { "DefaultConnection": "your-connection-string" }

# 4. Update JWT settings in appsettings.json
#    "JwtSettings": { "SecretKey": "...", "Issuer": "...", "Audience": "..." }

# 5. Apply migrations
dotnet ef database update --project Infrastructure/StoreManager.Infrastructure.Persistence --startup-project StoreManager/StoreManager.csproj

# 6. Run — roles, claims, and admin user are seeded automatically
dotnet run --project StoreManager/StoreManager.csproj
```

> API docs available at `/scalar/v1` in development.

---

## 🗺️ Roadmap

- [x] Clean Architecture setup
- [x] Domain entities & base classes (SoftDeleteEntity, AuditableEntity)
- [x] EF Core + SQL Server + Soft Delete global query filter
- [x] Audit interceptor (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
- [x] Product management — CRUD + filtering + pagination
- [x] Product status change + full history tracking
- [x] Roles & Claims constants + auto seeder
- [x] DB View — `vw_UsersWithRoles`
- [x] JWT Authentication — login endpoint + token generation
- [x] Claims-based authorization — one policy per permission
- [x] User management — create + get all + get by id
- [x] Role endpoints — get all roles + get role claims
- [x] FluentValidation pipeline behavior
- [ ] Statistics Dashboard — `GET /api/statistics` 
- [ ] Refresh Token
- [ ] Caching layer

---

## 👩‍💻 Author

**Mariam Sayed Mohammed** — .NET Backend Developer

[![LinkedIn](https://img.shields.io/badge/LinkedIn-mariam--sayedd-0077B5?style=flat-square&logo=linkedin)](https://linkedin.com/in/mariam-sayedd)
[![GitHub](https://img.shields.io/badge/GitHub-Mariam--SM-181717?style=flat-square&logo=github)](https://github.com/Mariam-SM)
[![Portfolio](https://img.shields.io/badge/Portfolio-mariam--sm.github.io-ff6b6b?style=flat-square)](https://mariam-sm.github.io/portfolio)

---

## 📄 License

This project is licensed under the MIT License.
