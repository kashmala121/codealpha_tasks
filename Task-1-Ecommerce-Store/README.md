# Luxe Cart — ASP.NET Core MVC E-Commerce Store

A full-stack e-commerce web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core Identity**, styled with **Bootstrap 5**.

> **This is Module 1 of the build: Project Foundation + Database Layer.**
> It contains the complete data model, database context, Identity setup, repository/service layers, and application startup. It is **not yet runnable end-to-end** — Controllers and Views (Module 2 onward) are what make pages render. See the **Build Roadmap** below for what's coming next and continue the conversation to receive each module.

---

## ✅ What's included in Module 1

| Layer | Files |
|---|---|
| **Domain Models** | `Models/ApplicationUser.cs`, `Category.cs`, `Product.cs`, `Cart.cs`, `Order.cs`, `Payment.cs`, `WishlistItem.cs`, `SiteContent.cs` (Testimonial, Newsletter, Contact) |
| **Database** | `Data/ApplicationDbContext.cs` (EF Core Code-First, Identity integration, relationships, indexes, cascade rules) |
| **Seeding** | `Data/DbSeeder.cs` — roles, default admin account, 6 categories, 14 demo products, testimonials |
| **Repository Pattern** | `Repositories/Interfaces` + `Repositories/Implementations` — `IGenericRepository<T>`, `IProductRepository` (search/filter/sort/paginate), `ICategoryRepository`, `IOrderRepository` (order numbers, revenue stats) |
| **Service Layer** | `Services/Interfaces` + `Services/Implementations` — `ICartService` (session-based guest cart + DB cart, auto-merge on login), `IProductService` (slug generation, CRUD), `IOrderService` (transactional order placement with stock deduction & rollback safety) |
| **ViewModels** | `CartViewModel`, `CheckoutViewModel` with full data-annotation validation |
| **App Startup** | `Program.cs` — Identity config (password policy, lockout), Session, DI registration, middleware pipeline, CSRF/antiforgery, logging |
| **Config** | `appsettings.json` (connection string + configurable tax rate / shipping rules) |

### Design decisions worth knowing
- **Repository + Service pattern**: Controllers will never touch `DbContext` directly — they call services, which call repositories. Keeps concerns separated and testable (SOLID: Dependency Inversion).
- **Guest + persistent cart**: Anonymous shoppers get a cart in `Session`; logging in automatically merges it into their SQL Server-backed `Cart`/`CartItem` rows (`ICartService.MergeGuestCartIntoUserCartAsync`).
- **Soft deletes for products**: Deleting a product sets `IsActive = false` instead of removing the row, so historical `OrderItems` stay valid.
- **Order placement is transactional**: stock validation, stock deduction, order + payment record creation, and cart clearing all happen inside one `DbContext` transaction — a failure anywhere rolls everything back.
- **Snapshotted order data**: `Order` stores the customer's name/address and each `OrderItem` stores the product name/price *at the time of purchase*, so later profile or catalog edits never corrupt historical orders.
- **SQL injection protection**: 100% EF Core LINQ (parameterized queries) — no raw SQL/string concatenation anywhere.

---

## 🗺️ Build Roadmap (upcoming modules)

1. ~~Project Foundation & Database Layer~~ ✅ **(this delivery)**
2. Identity/Account Controllers + Views (Register, Login, Logout, Profile, role seeding wire-up)
3. Storefront: Home, Shop, Product Details, Categories (with search/filter/sort/pagination)
4. Cart, Wishlist, Checkout, Order Success + Order History
5. Admin Panel: Dashboard (with charts), Manage Products (+ image upload), Manage Categories, Manage Orders, Manage Users
6. Static pages (About, Contact, Privacy Policy), 404/error handling, layout/navbar/footer, Bootstrap 5 theming, animations
7. Final polish pass: toast notifications, breadcrumbs, responsive QA, README completion

Just say **"continue with Module 2"** (or ask for any specific module) and I'll keep building on this exact codebase.

---

## 🛠️ Setup Instructions

### Prerequisites
- Visual Studio 2022 (17.8+) with the **ASP.NET and web development** workload
- .NET 8 SDK
- SQL Server (LocalDB, which ships with Visual Studio, works out of the box — or a full SQL Server instance)

### Steps
1. **Extract/clone** the project and open `EcommerceStore.sln` in Visual Studio 2022.
2. **Restore NuGet packages**: Visual Studio does this automatically on open, or run:
   ```
   dotnet restore
   ```
3. **Check the connection string** in `EcommerceStore/appsettings.json`. The default targets LocalDB:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EcommerceStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
   For full SQL Server / SQL auth, replace with something like:
   ```
   Server=YOUR_SERVER;Database=EcommerceStoreDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True
   ```
4. **Create the initial migration** (Package Manager Console → set Default Project to `EcommerceStore`):
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   Or via CLI from the `EcommerceStore` project folder:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
5. **Run the project** (F5). On first run, `DbSeeder` automatically:
   - Applies any pending migrations
   - Creates the `Admin` and `Customer` roles
   - Creates a default admin login: **admin@ecommercestore.com / Admin@12345** (change this immediately in any real deployment)
   - Seeds 6 categories, 14 demo products, and sample testimonials

> Once Module 2+ lands, running the project will actually show pages in the browser. Right now `dotnet build` will compile cleanly, but there's no `HomeController`/views yet to serve a homepage.

---

## 📁 Folder Structure

```
EcommerceStore/
├── EcommerceStore.sln
└── EcommerceStore/
    ├── Areas/Admin/              # Admin panel (Controllers + Views) — Module 5
    ├── Controllers/              # MVC controllers — Module 2+
    ├── Data/
    │   ├── ApplicationDbContext.cs
    │   └── DbSeeder.cs
    ├── Models/
    │   ├── ApplicationUser.cs, Category.cs, Product.cs, Cart.cs,
    │   │   Order.cs, Payment.cs, WishlistItem.cs, SiteContent.cs
    │   └── ViewModels/
    ├── Repositories/
    │   ├── Interfaces/
    │   └── Implementations/
    ├── Services/
    │   ├── Interfaces/
    │   └── Implementations/
    ├── Views/                    # Razor views — Module 3+
    ├── wwwroot/                  # CSS/JS/images — Module 6
    ├── appsettings.json
    ├── appsettings.Development.json
    └── Program.cs
```

## 🔒 Security Notes
- Passwords hashed via ASP.NET Core Identity's `PasswordHasher` (PBKDF2) — never stored in plain text.
- All data access goes through EF Core LINQ — parameterized under the hood, immune to SQL injection.
- Razor views auto-encode output (XSS protection); CSRF tokens will be enforced on every POST form from Module 2 onward via `[ValidateAntiForgeryToken]`.
- Role-based authorization (`[Authorize(Roles = "Admin")]`) will gate the Admin area entirely.

---
*Built as a portfolio-quality reference project — clean architecture, SOLID principles, and production coding standards throughout.*
