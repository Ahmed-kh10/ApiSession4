# Luxe E-commerce Backend

> Backend API for the [Luxe E-commerce Frontend](https://github.com/Ahmed-kh10/Luxe-e-commerce-frontend) — a Next.js 16 storefront.

ASP.NET Core 8 Web API following Clean Architecture, powering a full e-commerce platform: product catalog, basket, orders, authentication, and Stripe payments.

## Tech Stack

- **Framework:** ASP.NET Core 8 Web API
- **Architecture:** Clean Architecture (API / Application / Domain / Infrastructure)
- **Database:** SQL Server (EF Core) — separate databases for catalog/orders and Identity
- **Caching:** Redis (basket storage + response caching with automatic invalidation)
- **Auth:** ASP.NET Identity + JWT, with role-based authorization (`Admin` role)
- **Payments:** Stripe

## Features

- Product catalog with filtering, sorting, and pagination
- Full product CRUD (admin-only, role-protected)
- Image upload for products
- Basket persistence via Redis
- JWT authentication with role claims
- Order creation and history, with admin-level order management
- Stripe PaymentIntent creation and webhook handling
- Response caching with automatic invalidation on writes

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (local or LocalDB)
- Redis (via WSL, Docker, or a native Windows build)

### Setup

1. Clone the repo and open `E_Commerce.slnx` (or the `.sln` file) in Visual Studio.

2. Copy `appsettings.json` to `appsettings.Development.json` and fill in real values:
```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=YourDb;Trusted_Connection=True;TrustServerCertificate=True;",
       "RedisConnection": "127.0.0.1:6379",
       "IdentityConnection": "Server=.;Database=YourIdentityDb;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "JWT": {
       "Secretkey": "your-own-32+-char-secret-here"
     },
     "Stripe": {
       "SecretKey": "sk_test_your_key_here"
     }
   }
```

3. Make sure Redis is running:
```bash
   redis-cli ping   # should return PONG
```

4. Run the API (migrations and seed data apply automatically on startup):
```bash
   dotnet run --project E_Commerce.API
```

5. Swagger UI available at `https://localhost:7156/swagger`.

### Creating an Admin User

1. Register a normal account via `POST /api/Authentication/register`.
2. In SQL Server, find the "Admin" role's `Id` in the `Roles` table (or create one if it doesn't exist).
3. Insert a row into `UserRoles` linking your new user's `Id` to the Admin role's `Id`.
4. Log in again to get a token with the `Admin` role claim.

## Known Limitations

- The public product listing endpoint caps `PageSize` at 10 (a deliberate limit) — clients needing the full catalog (like the admin dashboard) must paginate through all pages.
- Stripe webhook testing locally requires the Stripe CLI (not covered here).
