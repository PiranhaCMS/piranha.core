# Test-Infrastructure Readiness — Piranha CMS (piranha.core)

> Human-readable companion to the machine-readable sibling `.aura/artifacts/codebase-intelligence/test-infrastructure.json`. That file conforms to `references/test-infrastructure.schema.json` (`schema_version: "1.0"`) and is the authoritative parse target for consumers; this report is the human narrative.
>
> **Advisory only.** This assessment recommends an "improve testing first" workstream; it never blocks or gates transformation.

- **Project state:** brownfield
- **Generated:** 2026-12-04T12:10:00Z

## 1. Coverage tool

- **Present:** yes
- **Tool:** coverlet (`coverlet.msbuild` 6.0.2 + `coverlet.collector` 6.0.2). CI uploads lcov to Coveralls.
- **Coverage level:** not obtainable locally; no `coverage/` report exists.
- **Evidence:**
  - `test/Piranha.Tests/Piranha.Tests.csproj` and `test/Piranha.Manager.Tests/Piranha.Manager.Tests.csproj` reference coverlet.
  - `.github/workflows/dotnet.yml` runs `dotnet test -f net9.0 … /p:CollectCoverage=true /p:CoverletOutputFormat="json,lcov"` and then the Coveralls action.
  - `test.sh` runs the same coverage command.

## 2. Coverage gaps

- **Unprotected behavior (summary):** tests cover `core/Piranha` services and the EF Core data layer on SQLite (`test/Piranha.Tests`, 937 tests). The largest untested areas:
  - The **Manager**: API controllers, Manager-side services and the Vue UI, covered by 1 test.
  - **ASP.NET Core integration** (`core/Piranha.AspNetCore`, `.Hosting`, `core/Piranha.WebApi`): no test project.
  - **Identity** (`identity/*`): 1 test.
  - The **SQL Server / MySQL / PostgreSQL providers** and their migrations.
  - **Azure Blob storage.**
  - The **Manager front-end** (44 `.vue` files, no JS test runner).
- **Referenced coverage-gap report:** none. No characterization run exists.
- **Evidence:**
  - `test/Piranha.Tests/Piranha.Tests.csproj` ProjectReferences: Piranha, AttributeBuilder, ImageSharp, Local.FileStorage, Data.EF and Data.EF.SQLite only.
  - Test counts from `dotnet test` on 2026-12-04.
  - `core/Piranha.Manager/package.json` declares no test runner.

## 3. Fragility

| Type | Description | Evidence (`file:line`) |
|------|-------------|------------------------|
| concurrency | All DB-backed test classes share one SQLite file and the `uploads/` folder. 18 classes are serialized in the `Integration tests` collection, but `App`, `Blocks`, `Fields`, `MediaMgr`, `MemCache` and `Sitemaps` run outside it while `parallelizeTestCollections` is `true`. The first local run failed `CommentTestsMemoryCache` tests (1 ms each, consistent with a fixture failure); three reruns passed 937/937. | `test/Piranha.Tests/BaseTestsAsync.cs:38`, `test/Piranha.Tests/BaseTests.cs:57`, `test/Piranha.Tests/BaseTests.cs:22`, `test/Piranha.Tests/xunit.runner.json:4`, `test/Piranha.Tests/Blocks.cs:18`, `test/Piranha.Tests/App.cs:17`, `test/Piranha.Tests/Services/CommentTests.cs:20-21` |
| time | `DateFieldConversions` reads `DateTime.Now`. Low risk, since it doesn't depend on clock progression. | `test/Piranha.Tests/Fields.cs:250` |

## 4. Runtime profile

- **Measured:** yes, on the .NET 10.0.14 runtime with `DOTNET_ROLL_FORWARD=Major`. That is the only runtime installed; the projects target net8.0/net9.0 and CI uses SDK 9.0.x.
- **"Integration" wall-clock:** 61 s (937 tests, `test/Piranha.Tests`, mostly SQLite-backed). Test tiers are not separated in this repo.
- **"Unit" wall-clock:** 7 s (2 tests: `test/Piranha.Manager.Tests` and `test/Piranha.AspNetCore.Identity.Tests`).
- **Slow hotspots:** none attributable. Per-test durations sum to a few seconds; per-class fixture seeding (`InitializeAsync`) takes most of the 58 s, and xUnit does not attribute it to individual tests.
- **Scoped commands:**
  - integration: `dotnet test test/Piranha.Tests -f net9.0 -s build/tests.runsettings --filter "FullyQualifiedName~Piranha.Tests.Services.PageTests"`
  - unit: `dotnet test test/Piranha.Manager.Tests -f net9.0 --filter "FullyQualifiedName~<ClassName>"`
  - These are advisory hints, never a gate.
- **Evidence:** `dotnet test <project> -f net9.0 --no-build -s build/tests.runsettings`, run on 2026-12-04.

## 5. Prioritized remediation ("improve testing first")

| Rank | Priority | Item | Dimension | Evidence |
|------|----------|------|-----------|----------|
| 1 | high | Isolate the shared SQLite DB and `uploads/` per collection, or move every DB-backed class into `Integration tests` | fragility | `BaseTestsAsync.cs:38`, `xunit.runner.json:4`, first-run failure |
| 2 | high | Add tests for the Manager service/controller layer (1 test today) | coverage_gaps | `test/Piranha.Manager.Tests` total 1; `risk-areas.md` Manager `PageService` |
| 3 | medium | Produce a local coverage baseline (coverlet already wired) | coverage_tool | `.github/workflows/dotnet.yml` |
| 4 | medium | Add a test project for `Piranha.AspNetCore` / Hosting / WebApi | coverage_gaps | no test project references them |
| 5 | medium | Provision or document net8.0/net9.0 runtimes for local runs | runtime_profile | `dotnet --list-runtimes` shows 10.0.14 only |
| 6 | low | Use a fixed date in `DateFieldConversions` | fragility | `Fields.cs:250` |

> This is a recommended ordering, never a gate. `skill:strategy-selection` keeps its own per-component testability gate.
