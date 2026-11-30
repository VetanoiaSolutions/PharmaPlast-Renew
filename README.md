# PharmaPlast-Renew

New Pharmaplast site replacing the WordPress/WooCommerce catalogue.

| Part | Folder | Stack |
|---|---|---|
| API | `backend/` | .NET 10, Clean Architecture, EF Core 10, PostgreSQL (Npgsql), ASP.NET Identity + JWT |
| Website + admin | `frontend/` | React 19, Vite, TypeScript, Tailwind CSS 4, TanStack Query, React Router, i18next (English + Arabic RTL) |
| WordPress import | `backend/tools/Pharmaplast.WpImporter` | Console tool: old WordPress DB (restored in Postgres) -> new schema + images |
| Images | `uploads/` (git-ignored) | Served by the API at `/uploads/...` |

The analysis of the **old WordPress site** (architecture, database-structure, security-review, ...) is kept locally and is deliberately **not** in git: it describes security issues of the live site. `old-site-pages.md` (page inventory) and `05-FRONTEND.md` are included.

## Run locally

1. **PostgreSQL** (data folder on D:, started by hand):
   ```powershell
   & "C:\Program Files\PostgreSQL\19\bin\pg_ctl.exe" -D D:\pharma-new\.local\pgdata -l D:\pharma-new\.local\pg.log start
   ```
   Passwords: `D:\pharma-new\.local\dev-credentials.txt` (git-ignored). The API reads its connection string and the seed admin password from .NET user-secrets.
2. **API** (http://localhost:5100, Swagger at `/swagger`): `dotnet run --project backend/src/Pharmaplast.API --launch-profile http`
   Migrations run on start-up; the first start creates the admin user.
3. **Website**: `cd frontend; npm install; npm run dev` -> http://localhost:5173 (admin: http://localhost:5173/admin)

Keep package caches off the full C: drive:
`$env:NUGET_PACKAGES='D:\.dev-cache\nuget'; $env:npm_config_cache='D:\.dev-cache\npm'`

## Re-import from WordPress

```powershell
./backend/scripts/import-wordpress.ps1 -PgPassword (Get-Content .local\pg-password.txt -Raw) -Reset
```
Source: database `pharmaweb` (restored from `ParmaWebBackup.sql` with `pg_restore`) and the LocalWP uploads folder.
`-Reset` replaces products, categories and media rows (quote requests and messages are kept). Report: `import-report.txt`.

## Images: how they work

- Every image is a `MediaFiles` row with a path relative to the uploads folder (`2025/06/espuma.png`) plus an optional smaller `ThumbPath` used on cards.
- Products have a main image (`Products.MainImageId`) and an ordered gallery (`ProductImages`); categories have one image.
- New images are uploaded in the admin (Media, or the picker on a product/category). The API checks the real file type (JPG, PNG, WebP, GIF; no SVG), max 10 MB, and stores it as `yyyy/MM/<name>-<random>.<ext>`.
- Storage is behind `IFileStorage` (`LocalFileStorage` today). Moving to Azure Blob/S3 = a new implementation registered in `InfrastructureDI`; the database keeps the same relative paths.
- Production: back up `uploads/` together with the database.

## Languages (Home page)

10 languages: English (source and fallback), Arabic (RTL), French, Polish, Italian, German, Portuguese, Russian, Czech, Spanish.
URLs carry the language (`/fr`, `/de`, ...). The switcher in the header keeps the visitor on the same page and saves the choice
in `localStorage` (`pp.lang`); `/` opens the saved language, else the browser's language, else English.

| What | Where |
|---|---|
| Language list (native names, direction) | `frontend/src/config/languages.ts` |
| Interface text | `frontend/src/i18n/en.ts`, `ar.ts`, `homeLocales.ts` (fr, pl, it, de, pt, ru, cs, es: Home page keys; other keys fall back to English) |
| Category / product / page-content text | English and Arabic columns in each table; other languages in the `Translations` table |
| Translation source files | `backend/seed/translations/<lang>.json` (keyed by the exact English text; `source.json` lists what the Home page shows) |

Reload the translation files without touching anything else (admin edits are kept):
```powershell
./backend/scripts/import-wordpress.ps1 -PgPassword (Get-Content .local\pg-password.txt -Raw) -TranslationsOnly
```
The public API takes `?lang=fr` on `/api/Catalog/categories`, `/api/Catalog/products` and `/api/Site/content/{page}`; any field without
a translation falls back to English. Arabic values from the files only fill Arabic columns that are still empty.
