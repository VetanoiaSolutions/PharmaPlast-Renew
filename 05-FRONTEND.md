# <CODE> · <Project Name> — Frontend (<Web / Mobile>)

| Status | Frontend Lead | Version | Last updated |
|---|---|---|---|
| Draft / Active / Maintenance | <FE Lead> | 0.1 | YYYY-MM-DD |

> **How to use this document**
> - One file per frontend app, stored in its repo at `docs/05-FRONTEND.md`. A project with a web app and a mobile app has two copies, one in each repo.
> - **Inputs:**
>   - `02-BUSINESS-REQUIREMENTS.md` §7: stories and acceptance criteria. This is the definition of "done".
>   - `03-UIUX-DESIGN.md`: §6 design system, §7 screen inventory, §9 handoff, §10 UX copy, §13 design-first workflow.
>   - `04-BACKEND.md` §5: the API contract.
> - **We work design-first:** UI/UX finishes the screen in Figma, then we convert it to code with Claude (§16).
> - **Start a screen only when** its design is `Handed Off` and its endpoints are at least `Agreed`. If the backend isn't ready, build against mock data.
> - Update this document **in the same pull request** as the code it describes.
> - Delete the guidance in `<angle brackets>` as you fill each section.

---

## 1. Summary

| Item | Value |
|---|---|
| Platform | Web / Android / iOS / Admin |
| Framework | e.g. React 19 + Vite / Angular 21 / Flutter 3 |
| Language | TypeScript / Dart |
| Component library | <chosen per project, e.g. shadcn / Astryx / Angular Material / own> — decision logged as FD-01 |
| Figma library | <link to this project's Figma component library, linked via Code Connect> |
| State management | |
| API client | |
| Routing | |
| i18n | Arabic RTL / English |
| Minimum support | Browsers: · Android: · iOS: |

**Links**

| | |
|---|---|
| Repository | `vetanoia/<code>-web` or `<code>-mobile` |
| Figma | |
| API docs (Swagger) | |
| Environments | Dev: · Staging: · Production: |
| Store listing (mobile) | Google Play: · App Store: |

---

## 2. Getting Started

### 2.1 Prerequisites
<e.g. Node 22 + npm / Flutter SDK 3.x + Android Studio / Xcode.>

### 2.2 Configuration
**No keys or secret URLs in source code.** Values come from env files (`.env`, `--dart-define`) that git ignores. The repo holds `.env.example` with every key and a comment on each.

| Key | Purpose | Example |
|---|---|---|
| `API_BASE_URL` | Backend base URL | `https://<code>-staging…/api/v1` |
| `MAPS_KEY` | Google Maps (domain/app restricted) | Ask FE Lead |
| `USE_MOCKS` | Use mock data instead of the API | `true` / `false` |

### 2.3 Commands

| Task | Command |
|---|---|
| Install | |
| Run (dev) | |
| Lint | |
| Test | |
| Build | |

---

## 3. Architecture

### 3.1 Folder structure

| Folder | Responsibility |
|---|---|
| `src/app` / `lib/` | App entry, routing |
| `src/features/<module>` | One folder per module (`crm`, `inv`, …), matching BR module codes |
| `src/components` | Shared UI components (design system) |
| `src/api` | API client, endpoint definitions, types |
| `src/stores` | State |
| `src/i18n` | Translations |
| `src/mocks` | Mock data for endpoints not yet ready |

### 3.2 Key patterns
<How data flows from API → state → screen; how forms are built; where validation lives; how loading/error states are handled consistently.>

---

## 4. Screens & Routes

> One row per screen from the UI/UX Screen Inventory (`03-UIUX-DESIGN.md` §7). This is the frontend's progress tracker.

**Status:** `Not started` → `In progress` → `In review` → `Done` → `Design QA passed`

| Screen | Route | Component / file | Stories | Endpoints | Permission | Status |
|---|---|---|---|---|---|---|
| SCR-CRM-01 | `/clients` | `features/crm/ClientList` | US-CRM-01 | `GET /clients` | `clients.view` | Not started |

---

## 5. Design System Implementation

### 5.1 Tokens
<Same token names as Figma variables (`03-UIUX-DESIGN.md` §6.1). Where they are defined in code.>

| Figma variable | Code token | File |
|---|---|---|
| `color/primary` | `--color-primary` / `AppColors.primary` | |

### 5.2 Components

| Component | Figma | Code location | Status |
|---|---|---|---|
| Button | | | Exists / Needs build |

### 5.3 Rules
- No hard-coded colors, font sizes or spacing values. Tokens only.
- Reuse existing components before building new ones. A new shared component is agreed with the Design Lead.
- Every screen uses the shared empty, loading and error components so states look the same everywhere.

---

## 6. API Integration

| Item | How |
|---|---|
| Base client | <file; adds auth header, base URL, timeouts> |
| Auth | <token storage; refresh flow; on `401` → login> |
| Errors | Maps the standard error format (`04-BACKEND.md` §5.1) to UI: field errors on `400`, no-permission state on `403`, … |
| Types | <generated from Swagger / written by hand> |
| Mocks | <how to switch; mocks follow the agreed contract exactly> |
| Contract changes | Breaking changes are coordinated with the BE Lead (`04-BACKEND.md` §5.3) |

---

## 7. Permissions in the UI

- The UI **hides** actions the user can't perform and **guards** routes. The server still enforces every permission.
- Permissions come from <login response / `/me` endpoint>, not from the role name hard-coded in the UI.
- No hard-coded user IDs, tenant names or "if admin" shortcuts.

| Permission | Hides / guards |
|---|---|
| `clients.create` | "Add client" button, `/clients/new` route |

---

## 8. Language, RTL & Formatting

- All user-facing text comes from translation files. Keys and wording follow the UX Copy table (`03-UIUX-DESIGN.md` §10).
- Layout uses logical directions (start/end, not left/right) so it mirrors correctly in Arabic.
- Numbers, dates and currency use locale formatting: <rules, e.g. Western digits, `dd/MM/yyyy`, EGP with 2 decimals>.
- Phone numbers, plate numbers and codes stay LTR inside Arabic text.

---

## 9. Definition of Done (per screen)

A screen moves to `Done` only when:

- [ ] All acceptance criteria of its stories pass.
- [ ] All states are implemented: default, empty, loading, error, no permission.
- [ ] Matches the Figma design on every breakpoint in scope.
- [ ] Built only from library components and tokens; no one-off styling.
- [ ] Works in Arabic (RTL) and English with real-length text.
- [ ] Validation and messages match the UX copy.
- [ ] No console errors or warnings; lint passes.
- [ ] Keyboard focus and labels work (web); touch targets ≥ 44px (mobile).
- [ ] Reviewed in a PR by the FE Lead.
- [ ] The TaskVeta task moves to review, and a designer is asked for Design QA.

---

## 10. Performance

| Item | Target |
|---|---|
| First load (web) | e.g. < 3 s on 4G |
| Screen navigation | e.g. < 1 s |
| Large lists | Paginated or virtualized; never load everything |
| Images | Compressed, correct size, lazy-loaded |
| App size (mobile) | |

---

## 11. Testing

| Level | What | Tool |
|---|---|---|
| Unit | Utilities, formatting, store logic | |
| Component / widget | Shared components, complex forms | |
| End-to-end / flow | Main business flows from BR §7 | |
| Manual | Full regression before each release | Checklist in BR §11 |

---

## 12. Build, Release & Deployment

### 12.1 Web

| Env | URL | Deployed from | How |
|---|---|---|---|
| Staging | | `main` | |
| Production | | Release tag | |

### 12.2 Mobile store release checklist
- [ ] Version name and build number increased.
- [ ] API URL points to production; demo/mock mode off.
- [ ] Signed with the company's release key (stored securely, not in the repo).
- [ ] Tested on a real low-end Android device and a real iPhone.
- [ ] Store listing up to date: description (AR/EN), screenshots, icon.
- [ ] Privacy policy URL and data-safety form filled.
- [ ] Released to the internal/testing track first, then production.
- [ ] Release notes added to BR §11.

---

## 13. Repository Rules

- **Branches:** `main` is protected. Work in `feature/<CODE>-<task>-<desc>`, `fix/<CODE>-<task>-<desc>`.
- **Commits:** `<CODE>-<task>: <what changed>`, e.g. `GA-123: add client search by plate`.
- **Pull requests:** every change goes through a PR reviewed by the FE Lead. No direct pushes or GitHub web edits on `main`. Link the TaskVeta task and the screen code in the PR.
- **CI** runs on every PR: install, lint, type-check, tests, build.
- **`.gitignore`** covers build output, IDE folders, crash logs, `.env` files.
- **No stray files** in the repo: notes, reference images and screenshots go in docs or Figma.
- **This document** is updated in the same PR when setup, structure or conventions change.

---

## 14. Known Issues & Tech Debt

| ID | Issue | Impact | Severity | TaskVeta | Status |
|---|---|---|---|---|---|
| KI-01 | | | High / Med / Low | `<CODE>-…` | Open / Fixed |

---

## 15. Frontend Log

### 15.1 Decisions

| ID | Date | Decision | Why | Alternatives | Decided by |
|---|---|---|---|---|---|
| FD-01 | | e.g. Zustand for state, no React Query | | | FE Lead |

### 15.2 Open questions

| ID | Question | Who answers | Blocks | Status |
|---|---|---|---|---|
| FQ-01 | | Design / BE Lead / BR Owner | SCR-… | Open / Answered |

---

## 16. From Figma to Code with AI

### 16.1 How a screen is built

```
 1. Pick      Take a screen that is Handed Off (03-UIUX-DESIGN.md §7)
 2. Convert   Dev asks Claude to convert the Figma frame SCR-<MOD>-NN to code,
              using the project's library components (Code Connect) and tokens   → branch
 3. Wire      Dev connects the real API, permissions, validation and all states
 4. Review    PR reviewed by the FE Lead
 5. QA        Designer compares the build with Figma (Design QA)
```

**Design changes after handoff** are made in Figma first; then Claude applies them to code in a new PR. The UI is never changed in code only. Full rules: `03-UIUX-DESIGN.md` §13.

### 16.2 Rules for AI-generated code

| Rule | Why |
|---|---|
| **The developer owns every line**, whether written by hand or by AI. Read and understand it before opening the PR. | AI code can look right and be wrong inside |
| **Only library components and tokens.** No new one-off components, no hard-coded colors or sizes. | Keeps 14 projects consistent and maintainable |
| **The AI never merges.** Every change goes through a PR reviewed by the FE Lead. | Quality gate |
| **Business logic is checked by hand:** permissions, validation, money, stock, multi-step flows. | Highest-risk areas for AI mistakes |
| **No secrets or keys in prompts or generated code.** | Security |
| **Start with simple screens** (lists, forms, settings); complex screens get closer Lead supervision. | Build trust gradually |

### 16.3 Repo instructions for Claude (`CLAUDE.md`)
Every repo has a `CLAUDE.md` at its root, so Claude follows the same rules for everyone on the team. The frontend team writes it in the way that suits them.
