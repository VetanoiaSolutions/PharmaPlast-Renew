# GUIDE — build a new backend from this template (written for Claude Code)

> **If you are Claude Code:** read this whole file, then `CLAUDE.md` (the rules), then do the steps in order.
> After every step run the "✅ Check" line. Do not skip a check. Do not invent a different structure.
>
> **If you are a human:** open the folder in Claude Code and paste the prompt in [section 12](#12-prompt-to-give-claude).

Stack: **.NET 8 · ASP.NET Core Web API · Clean Architecture (4 layers) · EF Core 8 Code-First · PostgreSQL (Npgsql) · ASP.NET Identity + JWT · FluentValidation · xUnit**

---

## 0. What you get

```
CleanArchTemplate/
├─ MyApp.sln
├─ GUIDE.md  CLAUDE.md  README.md          ← you are here
├─ docs/ARCHITECTURE.md                     ← why the layers look like this
├─ scripts/rename-project.ps1               ← renames MyApp -> your project name
├─ docker-compose.yml                       ← local PostgreSQL (+ optional API container)
├─ .config/dotnet-tools.json                ← pins dotnet-ef 8.0.17
├─ src/
│  ├─ MyApp.Domain/          entities, repository INTERFACES, exceptions, settings   (depends on nothing)
│  ├─ MyApp.Application/     services, DTOs, validators, ServiceResult               (depends on Domain)
│  ├─ MyApp.Infrastructure/  DbContext, repositories, UnitOfWork, Migrations, Npgsql (depends on Domain)
│  └─ MyApp.API/             controllers, middleware, Program.cs, JWT, Swagger       (depends on all)
└─ tests/MyApp.Tests/        xUnit service tests (EF InMemory, no Postgres needed)
```

Dependency rule (never break it):

```
API ──► Application ──► Domain ◄── Infrastructure
  └──────────────────────────────────►┘ (API references Infrastructure only to register DI)
```

Included sample feature (delete/replace it, see step 6): **Category** (simple CRUD) and **Product** (relation, decimal, paging, filters), plus **Authentication** (login → JWT) with roles `SuperAdmin`/`Admin`.

---

## 1. Prerequisites

| Need | Check |
|---|---|
| .NET 8 SDK (or newer SDK that can target net8.0) | `dotnet --list-sdks` |
| PostgreSQL 14+ — local install **or** Docker Desktop | `docker --version` or `psql --version` |
| dotnet-ef (pinned in the repo) | `dotnet tool restore` |

✅ Check: `dotnet --version` prints a version ≥ 8.0.

---

## 2. Create your project from the template

Pick a name in **PascalCase**, e.g. `Acme.Shop` or `Clinic`.

```powershell
# 1. copy the template to where the new project should live
Copy-Item D:\path\to\CleanArchTemplate D:\Work\AcmeShop -Recurse
cd D:\Work\AcmeShop

# 2. rename everything: folders, files, namespaces, .sln, docker names, DB names
./scripts/rename-project.ps1 -Name Acme.Shop

# 3. fresh git history (the template's history is not yours)
Remove-Item .git -Recurse -Force -ErrorAction SilentlyContinue
git init
```

What the script changes: every `MyApp` → `Acme.Shop` (file names, folder names, `namespace`, `using`, csproj references, `.sln`), every `myapp` → `acme_shop` (DB name, docker container/volume), and it generates a fresh `UserSecretsId`.

✅ Check: `dotnet build` succeeds, and `Select-String -Path . -Pattern "MyApp" -Recurse` finds nothing (except possibly inside `bin/obj`).

> The **old migration** (`InitialCreate`) is renamed together with the project and is still valid. You will **delete it and regenerate it** in step 5 after you remove the samples, so the first migration contains only your tables.

---

## 3. Configure (secrets never go in git)

Config lives in `src/<Name>.API/appsettings*.json`. Layering: `appsettings.json` → `appsettings.{ASPNETCORE_ENVIRONMENT}.json` → user-secrets → environment variables (later wins).

| Key | Dev | Production |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | in `appsettings.Development.json` (matches docker-compose) | env var `ConnectionStrings__DefaultConnection` |
| `JWT:Key` (≥ 32 chars, **app refuses to start otherwise**) | dev key in `appsettings.Development.json` | env var `JWT__Key` (generate: `openssl rand -base64 48`) |
| `JWT:Issuer` / `JWT:Audience` | `appsettings.json` | same |
| `SeedAdmin:Email` / `SeedAdmin:Password` | dev values in `appsettings.Development.json` | env vars `SeedAdmin__Email`, `SeedAdmin__Password`; **no password ⇒ no admin is seeded** |
| `Cors:AllowedOrigins` | empty = allow any (dev) | `appsettings.Production.json` — list your frontend origins |
| `Database:MigrateOnStartup` | `true` | `true` (or `false` if you run migrations in CI) |

Real secrets in dev (instead of editing the json): 

```powershell
cd src/<Name>.API
dotnet user-secrets set "JWT:Key" "<random 32+ chars>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=acme_shop_dev;Username=postgres;Password=..."
```

✅ Check: no real password/key appears in any committed `appsettings*.json`.

---

## 4. Start PostgreSQL

```powershell
docker compose up -d db        # starts postgres:16 on :5432, db acme_shop_dev, user/pass postgres/postgres
```

(No Docker? Install PostgreSQL and create the database named in your connection string.)

✅ Check: `docker compose ps` shows `db` as running/healthy.

---

## 5. Migrations (Code-First) — how the database is created

The database schema is **generated from the entities**. Nobody writes SQL tables by hand.

```powershell
# create a migration (run from the repo root; names the project folders explicitly)
dotnet ef migrations add InitialCreate `
    --project src/<Name>.Infrastructure `
    --startup-project src/<Name>.API `
    --output-dir Migrations

# apply it (the API also does this automatically at startup when Database:MigrateOnStartup = true)
dotnet ef database update --project src/<Name>.Infrastructure --startup-project src/<Name>.API
```

Rules:
- Migrations live **only** in `src/<Name>.Infrastructure/Migrations/`. Commit them.
- One migration per logical change, descriptive PascalCase name: `AddProductStock`, `AddOrderTables`.
- Never edit an already-applied migration; add a new one. To undo the **last unapplied** one: `dotnet ef migrations remove ...`.
- Review the generated `Up()` before committing (look for accidental `DropColumn`/`DropTable`).
- Production: either `Database:MigrateOnStartup=true`, or generate a script — `dotnet ef migrations script --idempotent ...` — and run it in your pipeline.

### PostgreSQL gotchas (already handled in the template — keep them handled)

1. **DateTime must be UTC.** Npgsql maps `DateTime` → `timestamp with time zone` and throws on `Kind=Local/Unspecified`. Always `DateTime.UtcNow`, never `DateTime.Now`. Convert to a local timezone only in the presentation/DTO layer.
2. **Money** = `numeric(18,2)` (`[Column(TypeName="numeric(18,2)")]` or `.HasPrecision(18,2)`). Never `float/double`.
3. **Identifiers are case-sensitive once quoted.** EF quotes everything, so keep PascalCase table/column names consistent and don't hand-write SQL with lowercase names. (If you prefer snake_case, add `EFCore.NamingConventions` + `.UseSnakeCaseNamingConvention()` in `InfrastructureDI` **before** the first migration.)
4. **`Contains` search is case-sensitive** in Postgres. For case-insensitive search use `EF.Functions.ILike(p.Name, $"%{search}%")` (Npgsql-specific; fine inside Infrastructure-agnostic code only if you accept the Npgsql dependency — otherwise `search.ToLower()` + `p.Name.ToLower().Contains(...)`).
5. **Unique indexes** are declared in `AppDbContext.OnModelCreating` (`HasIndex(...).IsUnique()`); services still check with `AnyAsync` first to return a friendly error instead of a DB exception.

---

## 6. Remove the sample feature (first thing you do on a real project)

Do this **before** the first real migration. Delete, then fix compile errors by following the references.

| Delete / edit | File |
|---|---|
| delete | `Domain/Entities/CatalogEntities/` (Category, Product) |
| delete | `Application/DTOs/Category/`, `Application/DTOs/Product/` |
| delete | `Application/Services/CategoryService.cs`, `ProductService.cs` |
| edit | `Application/IServices/IServices.cs` — remove `ICategoryService`, `IProductService` |
| edit | `Application/Validations/Validators.cs` — remove Category/Product validators |
| edit | `Application/ApplicationServiceRegistration.cs` — remove the 2 `AddScoped` lines |
| edit | `Domain/IRepository/IUnitOfWork.cs` and `Infrastructure/.../UnitOfWork.cs` — remove `Categories`, `Products` |
| edit | `Infrastructure/Persistence/AppDbContext.cs` — remove the 2 `DbSet`s and their Fluent config |
| delete | `API/Controllers/CategoryController.cs`, `ProductController.cs` |
| delete | `tests/.../CategoryServiceTests.cs` |
| delete | `Infrastructure/Migrations/*` (everything except `.gitkeep`) then run step 5 to create a clean `InitialCreate` |

Keep: Authentication, Identity, base repository, UnitOfWork, middleware, `ServiceResult`, `PagedList`, `TestDb`.

✅ Check: `dotnet build` ✔ → `dotnet ef migrations add InitialCreate ...` ✔ → `dotnet run --project src/<Name>.API` starts → Swagger at `/swagger` → `POST /Authentication/login` with the seeded admin returns a token.

---

## 7. Add a new feature — the recipe (do the steps in this order)

Example: feature **Order**. Replace names accordingly. Look at `Category`/`Product` as the working reference before you delete them (or in git history of the template).

1. **Entity** — `Domain/Entities/OrderEntities/Order.cs`, inherits `BaseEntity`. Use attributes (`[Required]`, `[MaxLength]`, `[ForeignKey]`), navigation props, `decimal` money with `numeric(18,2)`. Bilingual text = `Name` + `ArName`.
2. **Repository registration** — add `IBaseRepository<Order,int> Orders { get; }` to `IUnitOfWork`, and `Orders = new BaseRepository<Order,int>(_context);` + property in `UnitOfWork`.
3. **DbContext** — add `DbSet<Order> Orders` to `AppDbContext`; in `OnModelCreating` add indexes/relations that attributes can't express (`OnDelete(DeleteBehavior.Restrict)` for business data).
4. **Migration** — `dotnet ef migrations add AddOrders ...` → read the generated file → `dotnet ef database update ...`.
5. **DTOs** — `Application/DTOs/Order/`: `AddOrderDto` (with `static ToEntity`), `EditOrderDto`, `GetOrderDto` (with `static FromEntity`), `OrderFilterDto` for list endpoints.
6. **Validators** — one `AbstractValidator<Dto>` per input DTO in `Application/Validations/`.
7. **Service interface** — `IOrderService` in `Application/IServices/`. Every method returns `ServiceResult<T>` (or `ServiceResultWithHeader<T>` for paged lists).
8. **Service** — `OrderService` in `Application/Services/`. Constructor takes `IUnitOfWork` + validators. Validate → check rules (`AnyAsync`) → mutate → `CompleteAsync()`. Expected failures `return ServiceResult<T>.Fail("message")`. Multi-step writes that must be atomic: `BeginTransactionAsync` … `CommitTransactionAsync` (`RollbackTransactionAsync` in `catch`).
9. **Register** — one line in `ApplicationServiceRegistration.RegisterApplicationServices`.
10. **Controller** — `API/Controllers/OrderController.cs` : `BaseApiController`, `[Authorize]`, each action one line `=> ToActionResult(await service.X(...))`, pass `CurrentUserId` for audit fields. Role restriction: `[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]`.
11. **Tests** — `tests/<Name>.Tests/OrderServiceTests.cs` using `TestDb.NewUnitOfWork()`. Cover: success, validation failure, not-found, duplicate/business-rule failure, paging if any.
12. **Verify** — `dotnet build` → `dotnet test` → run the API → exercise the endpoints in Swagger (with the Bearer token).

Naming conventions (copy them):
- Entities singular PascalCase; DbSet plural; tables = DbSet names.
- Service methods: `AddX`, `EditX`, `GetXById`, `GetAllXs`, `GetXs(filter)` (paged), `DeleteX`.
- Controller actions have the same names as the service methods; route = `/{Controller}/{Action}`.
- Soft state: use `IsActive` instead of deleting rows that other data references.

---

## 8. Authentication & authorization (already wired)

- `POST /Authentication/login` `{ "email": "...", "password": "..." }` (email field also accepts the username) → `ServiceResult<LoginResponse>` containing `Token`, `Roles`, `ExpiresAtUtc`.
- Send `Authorization: Bearer <token>` on every other request. Swagger has an **Authorize** button — paste the token only.
- Roles are seeded in `DbInitializer.InitializeIdentityAsync` (`RoleNames` constants). Add a role = add a constant + add it to the seed array.
- Current user id inside a controller: `CurrentUserId` (claim `uid`). Pass it to services for `CreatedBy`/`ModifiedBy`; **services never read `HttpContext`**.
- Password policy is in `InfrastructureDI` (`AddIdentityCore` options).

---

## 9. Response contract (frontend relies on this — do not change per endpoint)

Success **and** business failure use the same envelope:

```json
{ "isSuccess": true,  "data": { ... }, "errorMessages": [] }
{ "isSuccess": false, "data": null,   "errorMessages": ["Category not found"] }
```

Paged lists add `paginationHeader { currentPage, totalPages, itemsPerPage, totalItems }`.
HTTP status: `200` when `isSuccess`, `400` when not, `401/403` auth, `404` unknown route / `NotFoundException`, `500` unexpected (`ProblemDetails`, details hidden outside Development).
Model-binding errors (bad JSON, wrong types) are converted to the same envelope by `ApiResponseFactory`.

---

## 10. Testing

```powershell
dotnet test
```

- Service tests use the **real** `UnitOfWork` on EF **InMemory** (`TestDb`) — fast, no Postgres.
- InMemory does not enforce FKs/unique indexes → that's why services check rules with `AnyAsync` and tests assert the friendly error.
- For anything that depends on real SQL behavior (ILike, transactions, constraints) write an integration test against a Postgres container (Testcontainers) — not included by default.

---

## 11. Deploy

```powershell
docker build -f src/<Name>.API/Dockerfile -t acme-shop-api .       # context = repo root
docker run -p 8080:8080 `
  -e ASPNETCORE_ENVIRONMENT=Production `
  -e ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..." `
  -e JWT__Key="<48+ random chars>" `
  -e SeedAdmin__Password="<strong password>" `
  acme-shop-api
```

Checklist: HTTPS terminated by the proxy/ingress · `Cors:AllowedOrigins` set · `JWT__Key` unique per environment · DB backups on · `Database:MigrateOnStartup` decided · Swagger is Development-only (see `Program.cs`).

---

## 12. Prompt to give Claude

Paste this in Claude Code, opened in the **template folder** (or its copy):

```text
Read GUIDE.md and CLAUDE.md in this folder completely.
Create a new backend project from this template named "<ProjectName>" in "<target folder>".
Follow GUIDE.md steps 1–6 exactly: copy, run scripts/rename-project.ps1, configure,
start PostgreSQL, remove the Category/Product sample, create a clean InitialCreate migration,
run the tests and boot the API, and confirm login works.
Then implement these features using the recipe in section 7:
  1. <feature 1 + fields + rules>
  2. <feature 2 ...>
After each feature: dotnet build, dotnet test, and tell me which endpoints were added.
Do not change the architecture, response envelope, or naming conventions.
```

---

## 13. Definition of done (for any task)

- [ ] `dotnet build` — 0 errors, no new warnings
- [ ] `dotnet test` — all green, new logic has tests
- [ ] Migration generated, reviewed, applied; committed together with the entity change
- [ ] New service registered in `ApplicationServiceRegistration`
- [ ] Controller is thin, `[Authorize]`d, uses `ToActionResult`
- [ ] No secret, connection string with a real password, or `DateTime.Now` was introduced
- [ ] Layer rules respected (see `CLAUDE.md`)
