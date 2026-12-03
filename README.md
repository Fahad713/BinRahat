# Bin Rahat

The online store for Bin Rahat: clothing, watches and accessories, priced in PKR, with JazzCash, Easypaisa and cash on delivery.

Built with ASP.NET Core MVC (.NET 10), SQL Server, Entity Framework Core, ASP.NET Identity and AutoMapper.

## Run it locally

You need the .NET 10 SDK and SQL Server LocalDB (installed with Visual Studio, or on its own).

```powershell
cd src/BinRahat.Web
dotnet user-secrets set "SeedAdmin:Password" "<choose an admin password>"
dotnet run --launch-profile https
```

On first start the app creates the `BinRahat` database, applies migrations, and adds the roles (Admin, Manager, Support, Customer), the admin account (`admin@binrahat.local` by default), the default store settings and the starting categories.

- Store: https://localhost:7222
- Style guide: https://localhost:7222/style-guide
- Admin: https://localhost:7222/admin

Run the tests with `dotnet test` from the repository root.

## Project structure

```
src/BinRahat.Web
├── Controllers/            Thin controllers: validate, map with AutoMapper, call a service
├── Areas/Admin/            Admin panel (Admin role only)
├── Views/                  Razor views, shared layout, header/footer view components
├── ViewComponents/         Site header and footer
├── Models/
│   ├── Entities/           Database tables (all inherit BaseEntity)
│   ├── DTOs/<Entity>/      Data transfer objects, one folder per entity
│   ├── ViewModels/         What each page shows
│   ├── Options/            Typed settings (Email, Sms, Payments, SeedAdmin)
│   └── Enums/
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/     One EF configuration per table
│   ├── Interceptors/       Audit columns + soft delete
│   ├── Migrations/
│   └── Seed/
├── Mapping/                AutoMapper profiles
├── Services/               Business logic (interfaces in Services/Interfaces)
└── Repositories/           Generic repository + one repository per entity (interfaces in Repositories/Interfaces)
tests/BinRahat.Tests        Repository, service, mapping and payment tests
```

## Code rules

- Request flow: **View → Controller → Service → Repository → DbContext → Database**. No business logic in controllers.
- Objects are copied only with **AutoMapper** (entities ↔ DTOs ↔ ViewModels).
- Every service and repository has an **interface** and is registered for **dependency injection**. Repositories named `I{Entity}Repository` / `{Entity}Repository` are registered automatically.
- Every table has `IsActive`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`. They are filled automatically on save.
- **Nothing is ever deleted.** Delete sets `IsActive = false` (even `context.Remove(...)` becomes a soft delete).
- The generic repository offers **Get, Post, Put, Patch, Delete**:
  - **Put** replaces every column of the row.
  - **Patch** changes only the fields that were sent (patch DTOs use nullable fields; null means "not sent").
  - **Delete** is a soft delete; **Restore** switches a row back on.
- `CategoryService` is the reference example of the whole flow.

## Services

| Service | What it does | Status |
| --- | --- | --- |
| `IEmailService` | Email over SMTP (Gmail first) | Logs only until `Email:Enabled` and credentials are set |
| `INotificationService` | One entry point for email and SMS; logs every message in `NotificationLogs` | Ready |
| `ISmsSender` | `LogOnly` (development) or `HttpGateway` (any Pakistani SMS gateway with an HTTP API) | Pick a gateway, then set `Sms:*` |
| `IPaymentService` | Chooses the gateway, records each attempt in `PaymentTransactions` | Ready |
| `IPaymentGateway` | Cash on delivery, JazzCash, Easypaisa | Sandbox shells; tested end to end in phase 4 |

Adding a bank later (Meezan, UBL): add a `PaymentMethod` value, a class implementing `IPaymentGateway`, its settings, and one line in `ServiceCollectionExtensions`.

## Secrets

Never put passwords or keys in `appsettings.json`. Use user-secrets locally:

```powershell
dotnet user-secrets set "Email:Username" "<gmail address>"
dotnet user-secrets set "Email:Password" "<Google app password>"
dotnet user-secrets set "Payments:JazzCash:MerchantId" "<id>"
dotnet user-secrets set "Payments:JazzCash:Password" "<password>"
dotnet user-secrets set "Payments:JazzCash:IntegritySalt" "<salt>"
dotnet user-secrets set "Payments:Easypaisa:StoreId" "<store id>"
dotnet user-secrets set "Payments:Easypaisa:HashKey" "<hash key>"
dotnet user-secrets set "AutoMapper:LicenseKey" "<free community licence key>"
```

These can also be entered in the admin under **Settings → Payments** and **Settings → Email and SMS**. Values saved there are stored in the database (passwords and keys encrypted with ASP.NET Data Protection) and override the configuration files straight away, without a restart. Leave a field empty to use the configuration file value.

## Admin (phase 5)

`/admin` is for staff. Roles: **Admin** (everything, including settings and staff), **Manager** (catalog, orders, customers, marketing, content) and **Support** (orders, customers, review approval). Add staff under **Staff and roles**.

Simple tables (brands, attributes, slides, testimonials, blog, pages, FAQ, discount codes) share `CrudService` / `CrudControllerBase`: each table only adds its rules and a list view; the add/edit form is drawn from the form view model's attributes (`Areas/Admin/Views/Shared/EditorTemplates/Object.cshtml`). Uploaded images go to `wwwroot/uploads` (not in git).

## Content, SEO and speed (phase 6)

- **Pages**: About (`/about`), policies (`/pages/shipping`, `/pages/returns`, `/pages/privacy`, `/pages/terms`), FAQ (`/faq`), Contact (`/contact`, messages land in **Admin → Messages**) and the Journal (`/journal`). Starter text is added on first start only where a page is missing; edit everything in the admin. Contact details and social links start as placeholders (Settings → Store and shipping): replace them before going live.
- **SEO**: set `Site:BaseUrl` to the live domain (e.g. `https://binrahat.pk`). It is used for canonical links, Open Graph, structured data (Organization, WebSite, Product, BlogPosting, FAQPage, breadcrumbs), `/sitemap.xml` and `/robots.txt`. `Site:AllowIndexing=false` keeps a staging copy out of search engines.
- **Images**: uploads are turned upright, shrunk to 2000 px at most and saved as WebP (SkiaSharp), usually several times smaller. On a Linux server also add the `SkiaSharp.NativeAssets.Linux.NoDependencies` package.
