# CleanArch + PostgreSQL Backend Template (.NET 8)

**قالب جاهز لبناء أي Backend API** بنفس الـ architecture والـ design patterns: Clean Architecture (4 طبقات) + Repository/UnitOfWork + Service/DTO pattern + EF Core **Code-First على PostgreSQL** + JWT + FluentValidation + xUnit.

> **للبدء:** افتح الفولدر ده في Claude Code وخليه يقرأ [`GUIDE.md`](GUIDE.md) — فيه الخطوات كلها بالترتيب، وفي آخره (section 12) برومبت جاهز تنسخه.

## Quick start (human version)

```powershell
./scripts/rename-project.ps1 -Name Acme.Shop      # rename MyApp → your name
docker compose up -d db                           # PostgreSQL
dotnet build ; dotnet test
dotnet run --project src/Acme.Shop.API            # Swagger: http://localhost:5100/swagger
# login: admin@example.com / Admin@12345 (development seed only)
```

| File | Purpose |
|---|---|
| [`GUIDE.md`](GUIDE.md) | Step-by-step: create project, configure, migrations, add features, deploy, **prompt for Claude** |
| [`CLAUDE.md`](CLAUDE.md) | Rules Claude must follow inside the codebase (layers, patterns, Postgres, security) |
| [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) | Request flow, rationale, "where do I put X?" |
| `scripts/rename-project.ps1` | Renames namespaces/folders/files/DB names |

Verified on creation: `dotnet build` ✔ · `dotnet test` 6/6 ✔ · `dotnet ef migrations add` (Npgsql) ✔.
