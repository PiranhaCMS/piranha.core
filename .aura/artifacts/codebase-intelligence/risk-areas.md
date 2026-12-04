# Risk Areas

_Generated 2026-12-04 at commit `90f9636b10f9e80b2bfaf7c45daa61d01d012f5a` by codebase-intelligence/scan (CRG-only mode, GitNexus disabled)._

## Method

Labels use heuristic thresholds over 558 first-party C# classes. Generated `Migrations/**`, `test/**` and `examples/**` are excluded.

| Signal | Source | HIGH threshold (P95) | MEDIUM threshold (P80) |
|---|---|---|---|
| **File fan-in**: distinct non-test `.cs`/`.cshtml` files that reference the type's simple name | CRG class nodes + token scan of tracked sources | ≥ 32 files | ≥ 10 files |
| **Resolved call in-degree**: CRG `CALLS` into the class's methods | CRG | ≥ 19 | — |
| **Inheritors**: CRG `INHERITS` edges targeting the type | CRG | ≥ 12 | — |

A class is HIGH if any signal reaches its P95. File fan-in is matched by **simple name**, so same-named types share a count. Examples: `Content`, `Page`, `Post`, `Media` and `Site` exist as a domain model (`core/Piranha/Models`), an EF entity (`data/Piranha.Data.EF/Data`) and a one-line localization marker (`core/Piranha.Manager.Localization`). The rows below name the type that carries the coupling.

> DI limitation (from `dependency-graph.md`): CRG does not see DI wiring. Coupling through injected `IApi` / `I*Service` / `I*Repository` interfaces appears only via the fan-in signal.

## HIGH

| Class | File | File fan-in | Call in-degree | Inheritors | Risk | _pedigree |
|---|---|---|---|---|---|---|
| `Content` (EF entity) / `Content` (model) | `data/Piranha.Data.EF/Data/Content.cs`, `core/Piranha/Models/Content.cs` | 108 | 0 | 3 | HIGH | crg+fan-in-heuristic |
| `Media` (EF entity / model) | `data/Piranha.Data.EF/Data/Media.cs`, `core/Piranha/Models/Media.cs` | 70 | 2 | 0 | HIGH | crg+fan-in-heuristic |
| `Page` (EF entity / model) | `data/Piranha.Data.EF/Data/Page.cs`, `core/Piranha/Models/Page.cs` | 68 | 0 | 17 | HIGH | crg+fan-in-heuristic |
| `App` | `core/Piranha/App.cs` | 65 | 9 | 0 | HIGH | crg+fan-in-heuristic |
| `Permission` | `core/Piranha.Manager/Permissions.cs`, `core/Piranha/Security/Permissions.cs` | 58 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `ManagerLocalizer` | `core/Piranha.Manager.Localization/ManagerLocalizer.cs` | 58 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `IApi` | `core/Piranha/IApi.cs` | 57 | 0 | 1 | HIGH | crg+fan-in-heuristic |
| `Category` (EF entity) | `data/Piranha.Data.EF/Data/Category.cs` | 50 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `User` (Identity entity) | `identity/Piranha.AspNetCore.Identity/Data/User.cs` | 49 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `Post` (EF entity / model) | `data/Piranha.Data.EF/Data/Post.cs`, `core/Piranha/Models/Post.cs` | 44 | 0 | 12 | HIGH | crg+fan-in-heuristic |
| `Block` | `core/Piranha/Extend/Block.cs` | 39 | 1 | 12 | HIGH | crg+fan-in-heuristic |
| `Utils` | `core/Piranha/Utils.cs` | 38 | 2 | 0 | HIGH | crg+fan-in-heuristic |
| `Permissions` (WebApi / Identity) | `core/Piranha.WebApi/Permissions.cs`, `identity/Piranha.AspNetCore.Identity/Permissions.cs` | 35 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `Site` (model / EF entity) | `core/Piranha/Models/Site.cs`, `data/Piranha.Data.EF/Data/Site.cs` | 32 | 0 | 0 | HIGH | crg+fan-in-heuristic |
| `Config` | `core/Piranha/Config.cs` | 22 | 19 | 0 | HIGH | crg (call in-degree) |
| `ISerializer` | `core/Piranha/Extend/ISerializer.cs` | 15 | 0 | 14 | HIGH | crg (inheritors) |
| `SimpleField` | `core/Piranha/Extend/Fields/SimpleField.cs` | 12 | 5 | 14 | HIGH | crg (inheritors) |
| `ContentService` (EF) | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 6 | 19 | 0 | HIGH | crg (call in-degree) |
| `DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 4 | 26 | 0 | HIGH | crg (call in-degree) |
| `MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 4 | 24 | 0 | HIGH | crg (call in-degree) |
| `ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 1 | 19 | 0 | HIGH | crg (call in-degree) |
| `PiranhaUrlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 0 | 29 | 0 | HIGH | crg (call in-degree) |

## MEDIUM (selected)

| Class | File | File fan-in | Call in-degree | Inheritors | Risk | _pedigree |
|---|---|---|---|---|---|---|
| `Module` (per package) | `core/Piranha.Manager/Module.cs`, `core/Piranha.WebApi/Module.cs`, `data/Piranha.Data.EF/Module.cs`, `identity/Piranha.AspNetCore.Identity/Module.cs` | 31 | 0 | 0 | MEDIUM | crg+fan-in-heuristic |
| `Comment` (model / EF entity) | `core/Piranha/Models/Comment.cs`, `data/Piranha.Data.EF/Data/Comment.cs` | 28 | 0 | 4 | MEDIUM | crg+fan-in-heuristic |
| `IDb` | `data/Piranha.Data.EF/IDb.cs` | 26 | 0 | 2 | MEDIUM | crg+fan-in-heuristic |
| `PostBase` / `PageBase` | `core/Piranha/Models/PostBase.cs`, `core/Piranha/Models/PageBase.cs` | 26 / 24 | 0 | 2 | MEDIUM | crg+fan-in-heuristic |
| `Field` | `core/Piranha/Extend/Field.cs` | 26 | 0 | 1 | MEDIUM | crg+fan-in-heuristic |
The full ranked list (37 HIGH and 80 MEDIUM rows out of 558, with same-named types counted separately) can be regenerated from the CRG graph with the method above.

`PageService` (fan-in 4, call in-degree 17) and `PageRepository` (fan-in 1, call in-degree 17) are **LOW** under these thresholds: they are reached through DI-injected interfaces that CRG cannot see. Their size makes them change-risky anyway; see *Large components*.

## Most-called methods (CRG `CALLS` in-degree)

| Method | Calls in | _pedigree |
|---|---|---|
| `Config.SetParam` (`core/Piranha/Config.cs`) | 19 | crg |
| `PiranhaUrlExtensions.Url` (`core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs`) | 17 | crg |
| `ContentFactory.InitFieldAsync` (`core/Piranha/Services/Internal/ContentFactory.cs`) | 11 | crg |
| `MediaTypeList.ContainsExtension` (`core/Piranha/Runtime/MediaManager.cs`) | 10 | crg |
| `ContentService.DeserializeValue` (`data/Piranha.Data.EF/Services/Internal/ContentService.cs`) | 9 | crg |
| `PageRepository.MovePages` (`data/Piranha.Data.EF/Repositories/PageRepository.cs`) | 9 | crg |
| `MediaService.GetPublicUrl` (`core/Piranha/Services/Internal/MediaService.cs`) | 9 | crg |
| `PiranhaUrlExtensions.AbsoluteUrlStart` (`core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs`) | 9 | crg |
| `DataModelMapper.Map` (`data/Piranha.Data.EF/Mapping/DataModelMapper.cs`) | 8 | crg |
| `PageService.GetById` (`core/Piranha.Manager/Services/PageService.cs`) | 8 | crg |

## Large components (from `component-inventory.md` `line_count` / `method_count`)

| Class | File | line_count | method_count |
|---|---|---|---|
| `PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 1076 | 19 |
| `PageService` | `core/Piranha/Services/Internal/PageService.cs` | 1072 | 20 |
| `PostService` | `core/Piranha/Services/Internal/PostService.cs` | 1014 | 22 |
| `Utils` | `core/Piranha/Utils.cs` | 977 | 15 |
| `PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 963 | 18 |
| `PageService` (Manager) | `core/Piranha.Manager/Services/PageService.cs` | 863 | 19 |
| `ContentService` (EF) | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 841 | 15 |
| `ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 706 | 15 |
| `PostService` (Manager) | `core/Piranha.Manager/Services/PostService.cs` | 680 | 7 |
| `MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 674 | 13 |
| `ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 601 | 11 |
| `ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 584 | 14 |
| `ContentService` (Manager) | `core/Piranha.Manager/Services/ContentService.cs` | 549 | 6 |
| `SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 543 | 10 |
| `Db` | `data/Piranha.Data.EF/Db.cs` | 535 | 3 |

## What this means for changes

- Changing the **domain model ↔ EF entity mapping** (`core/Piranha/Models/*`, `data/Piranha.Data.EF/Data/*`, `DataModelMapper`, `ContentService.DeserializeValue`) touches many files. Every schema change also needs migrations in all four providers (`data/Piranha.Data.EF.{SQLite,SQLServer,MySql,PostgreSql}/Migrations`).
- `IApi` and `App` are the composition roots consumers use. Treat signature changes there as breaking public NuGet API.
- The page/post service and repository pairs (`PageService`/`PageRepository`, `PostService`/`PostRepository`, plus the Manager-side `PageService`/`PostService`) are the largest classes and the core content workflow. Changes there need integration tests in `test/Piranha.Tests/Services`.
