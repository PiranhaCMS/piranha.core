# Technical Specification

## Language & Runtime

Languages, frameworks and build systems come from `.aura/artifacts/codebase-intelligence/classification.json`:

- **languages:** `csharp`, `javascript`, `vue`, `razor (cshtml)`, `scss`, `bash`
- **frameworks:** `dotnet (net8.0; net9.0 multi-target)`, `aspnetcore (MVC, Razor Pages, Web API)`, `entity-framework-core (SQLite, SQL Server, MySQL/Pomelo, PostgreSQL/Npgsql)`, `aspnetcore-identity`, `signalr`, `vue 2 (Manager UI, compiled via gulp)`, `xunit`
- **build_systems:** `msbuild / dotnet CLI (Piranha.sln, 27 .csproj)`, `npm + gulp (Manager and example front-end assets)`

| Component | Technology | Version |
|-----------|-----------|---------|
| Primary Language | C# | Latest for the SDK (no `LangVersion` pin); `ImplicitUsings` on (`Directory.Build.targets`); nullable reference types **not** enabled |
| Target frameworks | .NET | `net8.0;net9.0` (`Directory.Build.props`) |
| Package version | Piranha NuGet packages | 12.2.0 (`Directory.Build.props`) |
| CI SDK | .NET SDK | 9.0.x (`.github/workflows/dotnet.yml`, `dotnet_win.yml`) |
| Local SDK (this machine) | .NET SDK / runtime | SDK 10.0.403, runtime 10.0.14 only. Builds fine; tests need `DOTNET_ROLL_FORWARD=Major` or net8/net9 runtimes installed |
| Secondary Language | JavaScript + Vue single-file components | Vue 2.6.10 (`core/Piranha.Manager/package.json`) |
| Front-end build | Node.js + gulp | gulp ^4.0.2, sass ^1.69.3, babel ^7.8 |

## Frameworks & Libraries

### Backend

Where versions differ by framework, they are shown as net8.0 / net9.0.

| Library | Purpose | Version |
|---------|---------|---------|
| ASP.NET Core (MVC, Razor Pages, Razor runtime compilation) | Web hosting, Manager area, example sites | 8.0.0 / 9.0.2 (`core/Piranha.AspNetCore`) |
| Microsoft.AspNetCore.Mvc.NewtonsoftJson | Manager API JSON | 8.0.0 / 9.0.2 (`core/Piranha.Manager`) |
| Entity Framework Core | ORM | 8.0.0 / 9.0.0 (`data/Piranha.Data.EF*`) |
| Microsoft.EntityFrameworkCore.Sqlite / .SqlServer | Providers | 8.0.0 / 9.0.0 |
| Pomelo.EntityFrameworkCore.MySql | MySQL provider | 8.0.3 / 9.0.0 |
| Npgsql.EntityFrameworkCore.PostgreSQL | PostgreSQL provider | 8.0.11 / 9.0.4 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | Users/roles | 8.0.0 / 9.0.0 (`identity/Piranha.AspNetCore.Identity`) |
| Microsoft.Extensions.* (Caching, Configuration, DI abstractions) | Core abstractions | 8.0.0 / 9.0.2 (`core/Piranha`) |
| Newtonsoft.Json | Serialization | 13.0.3 |
| Markdig | Markdown rendering | 0.40.0 |
| SixLabors.ImageSharp | Image processing | 2.1.13 (`core/Piranha.ImageSharp`) |
| Azure.Storage.Blobs | Blob media storage | 12.18.0 (`core/Piranha.Azure.BlobStorage`) |
| X.Web.Sitemap | XML sitemaps | 2.10.1 |
| Microsoft.SourceLink.GitHub | Source link for packages | 1.1.1 (`Directory.Build.targets`) |

### Frontend (Manager)

| Library | Purpose | Version |
|---------|---------|---------|
| Vue | Manager UI components (`.vue` compiled by a custom gulp task into `assets/dist`) | 2.6.10 |
| Bootstrap | UI framework | 4.4.1 |
| jQuery / popper.js | DOM utilities | ^3.5.1 / 1.16.0 |
| @microsoft/signalr | Live preview (`Hubs/PreviewHub.cs`) | 10.0.0 |
| TinyMCE | Rich-text editor (vendored in `core/Piranha.Manager.TinyMCE/assets/tinymce`) | 5.6.2 |
| DOMPurify | HTML sanitization | 3.4.12 |
| Dropzone, select2, html5sortable, nestable2, simplemde, vuejs-datepicker | Uploads, selects, sorting, page tree, Markdown, dates | see `package.json` |
| Font Awesome | Icons | 5.8.1 |

## Data & Storage

| Store | Technology | Purpose |
|-------|-----------|---------|
| Primary DB | SQLite (examples, tests), SQL Server, MySQL or PostgreSQL via EF Core | Content, types, media metadata, params, comments |
| Identity DB | Same providers via `identity/*` | Users, roles, claims |
| Cache | `IMemoryCache` or `IDistributedCache` (`core/Piranha/Cache`) | Model cache; level set by `App.CacheLevel` |
| File Storage | Local file system (`uploads/`) or Azure Blob Storage | Media files |
| Search | `ISearch` abstraction (`core/Piranha/ISearch.cs`) | Pluggable content search (no engine bundled) |

## Infrastructure & Deployment

| Aspect | Technology |
|--------|-----------|
| Delivery | NuGet packages (`pack.sh` packs 22 projects) and `dotnet new` templates (`Piranha.Templates`, separate repo) |
| Container Runtime | None in this repo |
| CI/CD | GitHub Actions: `dotnet.yml` (Linux build/test + Coveralls), `dotnet_win.yml` (Windows build/test), `codeql-analysis.yml` (weekly + PR), `publish_to_nuget.yml` |
| Hosting | Any ASP.NET Core host, chosen by the consuming app. Examples: `examples/MvcWeb`, `examples/RazorWeb` |
| PR target (this testbed) | Fork `https://github.com/gurbuzali/piranha.core`. `origin` currently points to upstream; see Open Items in `user-project-description.md` |

## Development Tooling

| Tool | Purpose |
|------|---------|
| Package Manager | NuGet (dotnet restore); npm for Manager and example assets |
| Linter / Formatter | None configured: no `.editorconfig`, analyzers or `TreatWarningsAsErrors`. Style follows existing code (see `project-guidelines.md`) |
| Static analysis | GitHub CodeQL (`.github/workflows/codeql-analysis.yml`) |
| Test Framework | xUnit 2.7.0, xunit.runner.visualstudio 2.5.7, Microsoft.NET.Test.Sdk 17.9.0 |
| Coverage | coverlet.msbuild / coverlet.collector 6.0.2 → lcov → Coveralls (CI) |
| Build Tool | dotnet CLI / MSBuild (`Piranha.sln`); gulp (`core/Piranha.Manager/gulpfile.js`: `min:js`, `min:css`) |
| Task Runner | Shell scripts `test.sh`, `pack.sh` |

## Architecture Pattern

- **Pattern:** a modular monolith shipped as a library. A small core (`core/Piranha`) holds the models, service interfaces, repository interfaces, the `IApi` facade, runtime (hooks, fields, blocks, serializers) and cache. Pluggable packages depend on the core: data, Manager, AspNetCore, WebApi, Identity, storage and image processors. There are no project-reference cycles.
- **Layering:** `IApi` → `I*Service` (`core/Piranha/Services/Internal`) → `I*Repository` (implemented in `data/Piranha.Data.EF/Repositories`) → `IDb`/`Db` (EF Core `DbContext`). Domain models (`core/Piranha/Models`) are mapped to EF entities (`data/Piranha.Data.EF/Data`) by `DataModelMapper`.
- **API Style:** REST/JSON. Manager API under `manager/api/*` (authorized by permission policy, antiforgery-validated). Optional headless Web API under `api/*` (`core/Piranha.WebApi`).
- **Communication:** HTTP. SignalR for Manager live preview.
- **Composition:** ASP.NET Core DI through `builder.AddPiranha(options => …)` and `app.UsePiranha(…)` (see `examples/MvcWeb/Program.cs`). Each package registers via `options.Use*()` extensions.
- **Structural map:** `.aura/artifacts/codebase-intelligence/dependency-graph.md`:
  - Top inbound modules: `core/Piranha` (18 refs), `core/Piranha.Manager` (6), `data/Piranha.Data.EF` (5), `identity/Piranha.AspNetCore.Identity` (5).
  - No cycles.
  - Coupling flows mainly through DI-injected interfaces.

## Project Structure

```
Piranha.sln
Directory.Build.props / .targets   # shared TFMs, version, package metadata, SourceLink, ImplicitUsings
core/
  Piranha/                         # core: Models, Services, Repositories (interfaces), Extend (fields/blocks), Runtime, Cache, Security, IApi
  Piranha.AspNetCore[.Hosting]/    # routing, middleware, helpers, Razor/MVC integration
  Piranha.AttributeBuilder/        # content types from attributes
  Piranha.Manager/                 # admin UI: Areas/Manager (Razor Pages), Controllers (manager/api), Services, Hubs, assets/src (Vue) → assets/dist
  Piranha.Manager.LocalAuth/       # simple Manager login
  Piranha.Manager.Localization/    # .resx translations (Crowdin)
  Piranha.Manager.TinyMCE/         # TinyMCE editor integration (vendored TinyMCE 5)
  Piranha.WebApi/                  # headless REST API
  Piranha.ImageSharp/ Piranha.Local.FileStorage/ Piranha.Azure.BlobStorage/
data/
  Piranha.Data.EF/                 # Db, IDb, EF entities (Data/), repositories, DataModelMapper
  Piranha.Data.EF.{SQLite,SQLServer,MySql,PostgreSql}/   # provider DbContexts + Migrations
identity/
  Piranha.AspNetCore.Identity[.{SQLite,SQLServer,MySQL,PostgreSQL}]/
examples/MvcWeb, examples/RazorWeb # runnable sample sites (SQLite, seeded admin user)
test/
  Piranha.Tests/                   # 937 xUnit tests, SQLite-backed services + unit tests
  Piranha.Manager.Tests/           # 1 test
  Piranha.AspNetCore.Identity.Tests/ # 1 test
build/tests.runsettings            # sequential test execution
test.sh / pack.sh                  # test with coverage / pack NuGet packages
```

## Environment & Configuration

| Config Type | Location | Secrets? |
|-------------|----------|----------|
| Example app settings + connection strings | `examples/*/appsettings.json` (`ConnectionStrings:piranha = Filename=./piranha.db`, empty `blobstorage`) | No (placeholders only) |
| Piranha runtime config | `Config` / params stored in DB (`core/Piranha/Config.cs`) | No |
| Manager editor config | `examples/*/editorconfig.json` | No |
| Test settings | `build/tests.runsettings`, `test/Piranha.Tests/xunit.runner.json` | No |
| Signing / publishing | `sign.json`, GitHub Actions secrets (upstream) | Yes (CI secrets only) |

## External APIs & Services

| Service | Purpose | Auth Method |
|---------|---------|-------------|
| Azure Blob Storage | Optional media storage | Connection string |
| Coveralls | Coverage reporting in CI | `GITHUB_TOKEN` |
| NuGet.org | Package publishing (upstream workflow) | CI secret |

## Quality & Testing Strategy

- **Unit + integration tests:** xUnit. Integration tests must run on SQLite and seed and clean up their own data (`CONTRIBUTING.md`). New functionality needs tests in the matching test project.
- **Coverage:** coverlet in CI with Coveralls. Upstream's goal is that coverage goes up, or at least stays the same, with each commit (`CONTRIBUTING.md`). No numeric threshold is enforced.
- **Test health** (`.aura/artifacts/codebase-intelligence/test-infrastructure.md`, advisory):
  - 937 tests in `Piranha.Tests`, about 60 s.
  - The shared SQLite DB file causes intermittent first-run failures.
  - The Manager, AspNetCore/WebApi, Identity and non-SQLite providers are largely untested.
- **E2E Tests:** none.
- **Linting:** none enforced. CodeQL runs in CI.

## Security Considerations

- **Authentication:** ASP.NET Core Identity (`identity/*`) or simple LocalAuth for the Manager. The example sites seed `admin` / `password` (`README.md`), which must be changed in production.
- **Authorization:** permission-based policies (`core/Piranha/Security/Permissions.cs`, `core/Piranha.Manager/Permissions.cs`). Manager controllers use `[Authorize(Policy = Permission.Admin)]` plus per-action permission checks and `[AutoValidateAntiforgeryToken]`. The Web API checks `Permissions.*` through `IAuthorizationService`.
- **Data Protection:** HTML content is sanitized with DOMPurify in the Manager (recent upstream fixes #2163, #2164, #2165, #2167); #2166 removed the entered password from an error message.
- **Secrets Management:** connection strings come from app configuration. No secrets are committed (the example `blobstorage` string is empty).
- **Vulnerability reporting:** `SECURITY.md`: email `info@piranhacms.org`. Only 10.x is listed as supported, and that file has not been updated for 12.x.

## Codebase Intelligence

Structural map for brief, plan and review work. Generated in CRG-only mode at commit `90f9636b`; aura-sense was opted out.

- `.aura/artifacts/codebase-intelligence/component-inventory.md`: every class, interface, enum and function per module, with file, line range, `line_count` and `method_count`.
- `.aura/artifacts/codebase-intelligence/dependency-graph.md` (+ `.json`): project-reference module graph, namespace imports, inheritance hubs and resolved call hubs. Includes the DI scoping note.
- `.aura/artifacts/codebase-intelligence/risk-areas.md`: HIGH/MEDIUM hub classes such as the model↔entity pairs, `IApi`, `App`, `DataModelMapper`, `Config` and the large services and repositories.
- `.aura/artifacts/codebase-intelligence/tech-debt-map.md`: 12 debt candidates (5 high-coupling, 7 large-component).
- `.aura/artifacts/codebase-intelligence/test-infrastructure.md` (+ `.json`): advisory test-readiness assessment.
- `.aura/artifacts/codebase-intelligence/verification.md`: probe results (all PASS) and limitations.
