# Architecture

## Request flow

```
HTTP  ─►  GlobalErrorHandlingMiddleware ─► Authentication (JWT) ─► Authorization
      ─►  Controller (thin)           : binds DTO, reads CurrentUserId
      ─►  Service (Application)       : validate → business rules → mutate via IUnitOfWork
      ─►  IUnitOfWork / IBaseRepository (interfaces in Domain)
      ─►  UnitOfWork / BaseRepository (Infrastructure) ─► AppDbContext ─► PostgreSQL
      ◄─  ServiceResult<T>  ─►  200 {isSuccess:true,...}  or  400 {isSuccess:false,errorMessages:[...]}
```

## Why each piece exists

| Piece | Reason |
|---|---|
| Domain has no dependencies | Business model survives a change of DB/web framework |
| Interfaces in Domain, implementations in Infrastructure | Application is testable with any `IUnitOfWork` (the tests even swap the provider: InMemory instead of Npgsql) |
| `IUnitOfWork` | One `SaveChanges` per use-case + explicit transactions; services see repositories, not EF |
| Generic `BaseRepository<T,DT>` | CRUD/query/paging written once; `FindAllQueryable` escape hatch for complex projections |
| `ServiceResult<T>` | Business failures are values, not exceptions → one predictable envelope for the frontend |
| DTO `ToEntity`/`FromEntity` | Explicit, greppable mapping; no reflection/magic; entities never leak to the API |
| `BaseApiController.ToActionResult` | Single place deciding 200 vs 400 → controllers stay one-liners |
| FluentValidation | Validation rules separate from DTO shape, unit-testable, run before DB work |
| Migrations in Infrastructure | Schema history versioned with code; `MigrateOnStartup` keeps environments in sync |
| Extension-method DI per layer | `Program.cs` reads like a table of contents |

## Where do I put…?

| I need to… | Put it in |
|---|---|
| a new table | `Domain/Entities/<Area>Entities/` + `DbSet` in `AppDbContext` + migration |
| a business rule | the service method (`Application/Services`) |
| a reusable query | a service method; if it needs raw IQueryable use `FindAllQueryable`; if truly complex, a specialised repository in Infrastructure (interface in Domain) |
| an outbound integration (email, SMS, storage) | interface in `Application/IServices/<Area>`, implementation in `Infrastructure` (or Application if it has no infra dependency), register in DI |
| a setting | class in `Domain/Setting`, bind with `Configure<T>(config.GetSection("..."))` |
| a background job | new project/hosted service registered in API; call services, never repositories directly |
| seed data | `DbInitializer.InitializeDatabaseAsync` (idempotent, guarded with `AnyAsync`) |
| a cross-cutting HTTP concern | `API/MiddleWares` + `Use…` extension, order it in `Program.cs` |

## Known deliberate simplifications

- `IServices.cs` and `Validators.cs` group several types in one file only to keep the template small. In a real project use one file per type under a feature folder.
- Controllers return `400` for every `IsSuccess=false`; if you need `404`/`409`, add an error-code enum to `ServiceResult` and map it in `ToActionResult` (one place).
- Tests use EF InMemory; add Testcontainers-based integration tests for provider-specific behaviour.
