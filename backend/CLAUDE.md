# CLAUDE.md — rules for this codebase

This repo is a **Clean Architecture .NET 8 Web API** on **PostgreSQL (EF Core Code-First)**. Read `GUIDE.md` for the step-by-step recipes. This file is the non-negotiable rule set.

## Layers and what may reference what

| Project | Contains | May reference |
|---|---|---|
| `*.Domain` | entities, `IBaseRepository`, `IUnitOfWork`, `IDbInitializer`, exceptions, settings, `PagedList` | nothing (only EF/Identity abstractions) |
| `*.Application` | services, service interfaces, DTOs, validators, `ServiceResult` | Domain |
| `*.Infrastructure` | `AppDbContext`, `BaseRepository`, `UnitOfWork`, `DbInitializer`, **migrations**, Npgsql | Domain |
| `*.API` | controllers, middleware, `Program.cs`, JWT/Swagger/CORS setup | Application, Domain, Infrastructure (DI only) |

- Application must **never** reference Infrastructure or API. Domain references nobody.
- Only Infrastructure knows PostgreSQL/Npgsql. No provider-specific code elsewhere.
- Services use `IUnitOfWork`, **never** `AppDbContext`, never `HttpContext`.
- Entities never cross the API boundary: controllers accept and return DTOs / `ServiceResult<T>`.

## Patterns (copy the existing ones — don't invent alternatives)

- **Entity**: inherits `BaseEntity` (Id, IsActive, audit columns). Attributes for simple rules, Fluent API in `AppDbContext.OnModelCreating` for the rest.
- **Repository**: generic `IBaseRepository<T,DT>` exposed as one property per entity on `IUnitOfWork`. Add new entities there; do not create per-entity repository classes unless a query is too complex for the generic one.
- **DTOs**: one per use-case (`AddXDto`, `EditXDto`, `GetXDto`, `XFilterDto`). Mapping = `static ToEntity` / `static FromEntity` on the DTO. No AutoMapper.
- **Service**: constructor-injected `IUnitOfWork` + validators; returns `ServiceResult<T>` / `ServiceResultWithHeader<T>`; expected failures → `ServiceResult<T>.Fail("...")`, not exceptions.
- **Validation**: FluentValidation `AbstractValidator<Dto>`, executed inside the service before any DB access.
- **Controller**: `: BaseApiController`, `[Authorize]`, one line per action `=> ToActionResult(await service.X(...))`. Use `CurrentUserId` for audit fields.
- **Registration**: services in `ApplicationServiceRegistration`; infrastructure in `InfrastructureDI`; web concerns in `WebApplicationServices`. `Program.cs` stays tiny.
- **Errors**: unexpected exceptions go to `GlobalErrorHandlingMiddleware` (ProblemDetails). Don't add try/catch in controllers.

## PostgreSQL rules

- Dates: `DateTime.UtcNow` only. Never `DateTime.Now` / unspecified kinds (Npgsql throws).
- Money: `numeric(18,2)`. Never `double/float`.
- Every entity change ⇒ a migration in the same change: `dotnet ef migrations add <Name> --project src/<Proj>.Infrastructure --startup-project src/<Proj>.API --output-dir Migrations`. Read the generated `Up()` before keeping it.
- Never edit an applied migration. Never delete migrations that were applied anywhere shared.
- `OnDelete(DeleteBehavior.Restrict)` for business relations; prefer `IsActive=false` over deleting referenced rows.
- Text search is case-sensitive in Postgres — normalise or use `EF.Functions.ILike`.

## Security rules

- No secrets in git: JWT key, DB passwords, seed-admin password come from user-secrets / environment variables. The app must fail to start if `JWT:Key` is missing/short.
- Login errors are generic ("Invalid email or password"). 500 responses never leak exception text outside Development.
- CORS: explicit origins in production.
- Authorization is opt-out: controllers are `[Authorize]` by default; only `AuthenticationController` is anonymous.

## Workflow rules

- Build and test before saying "done": `dotnet build`, `dotnet test`.
- New logic ⇒ new tests in `tests/` (`TestDb.NewUnitOfWork()` pattern).
- Don't reformat unrelated files, don't upgrade packages as a side effect, don't rename existing conventions.
- Commit migrations together with the entity/DbContext change that caused them.
- If a request conflicts with these rules, say so and propose the compliant alternative instead of silently deviating.

## Pharmaplast-specific rules

- **Public endpoints are the exception to "authorize by default".** They live only in `CatalogController` (read-only catalogue), `SiteController` (read-only page sections and published posts),
  `InquiryController` (quote/contact forms, rate-limited, honeypot) and `AuthenticationController` (login, rate-limited), each `[AllowAnonymous]`.
  Every other controller is `[Authorize(Roles = RoleNames.Staff)]`. Do not add anonymous actions anywhere else.
- Public DTOs (`DTOs/Catalog`) expose only active products and visible categories. Visibility rules live in `CatalogService` only.
- Content is bilingual by field pairs (`Name`/`ArName`, `Content`/`ArContent`). The frontend falls back to English when Arabic is empty.
- Product HTML is sanitised by the frontend (DOMPurify) before rendering; uploads are checked by magic bytes, never by extension.
- Routes are prefixed `api/` (`BaseApiController`). Images are served from `Storage:RootPath` at `/uploads`.
