# Dependency Graph

_Generated 2026-12-04 at commit `90f9636b10f9e80b2bfaf7c45daa61d01d012f5a` by codebase-intelligence/scan (CRG-only mode)._
Machine-readable companion: `dependency-graph.json` (`module_edges` = project references from `*.csproj`; `edges` = CRG `IMPORTS_FROM`, `INHERITS` and resolved `CALLS` edges).

> **DI scoping note.** Method-level call edges only. Class-level DI wiring (`IServiceCollection` registrations, constructor injection of `IApi`, repositories and services) is not surfaced by CRG's static analysis. In this codebase most cross-project coupling flows through DI-injected interfaces (`IApi`, `I*Service`, `I*Repository`), so call edges under-report real coupling.

> **C# call-resolution note.** CRG produced 72,426 `CALLS` edges, but only 467 resolve to a qualified node. The rest are bare member names. Most come from EF Core fluent-API calls in `data/*/Migrations/**` (`HasColumnType`, `HasMaxLength`, `IsRequired`, …). Bare edges are counted in `dependency-graph.json` `omitted`, not listed. Use the project-reference graph and namespace imports below for coupling questions.

## Module graph (project references)

Derived from `<ProjectReference>` entries in each `.csproj`. Modules are project folders (`core/*`, `data/*`, `identity/*`, `test/*`, `examples/*`).

### Top inbound (most depended-on)

| Module | Inbound project refs | Role |
|---|---|---|
| `core/Piranha` | 18 | Core domain: models, services, repositories interfaces, `IApi`, runtime/hooks, cache |
| `core/Piranha.Manager` | 6 | Manager (admin) UI: Razor Pages area, API controllers, Vue assets |
| `data/Piranha.Data.EF` | 5 | EF Core data layer: `Db`, `IDb`, repositories, data entities, `DataModelMapper` |
| `identity/Piranha.AspNetCore.Identity` | 5 | ASP.NET Identity integration for the Manager |
| `core/Piranha.AttributeBuilder` | 3 | Attribute-based content-type builder |
| `core/Piranha.ImageSharp` | 3 | Image processor |
| `core/Piranha.Local.FileStorage` | 3 | Local media storage |
| `core/Piranha.Manager.LocalAuth` | 3 | Simple local auth for the Manager |
| `data/Piranha.Data.EF.SQLite` | 3 | SQLite provider (also used by tests) |
| `identity/Piranha.AspNetCore.Identity.SQLite` | 3 | SQLite Identity store |

### Top outbound (most dependencies)

| Module | Outbound project refs |
|---|---|
| `examples/RazorWeb` | 13 |
| `examples/MvcWeb` | 10 |
| `test/Piranha.Tests` | 6 |
| `identity/Piranha.AspNetCore.Identity` | 4 |
| `core/Piranha.Manager` | 3 |

Every `data/Piranha.Data.EF.<Provider>` project references `data/Piranha.Data.EF` and `core/Piranha`. Every `identity/Piranha.AspNetCore.Identity.<Provider>` project references `identity/Piranha.AspNetCore.Identity`.

### Cycles

- **Project graph:** none. MSBuild forbids project-reference cycles, and Tarjan SCC over `module_edges` found no component larger than one node.
- **Class inheritance:** no direct `A ⇄ B` `INHERITS` cycle.
- **Namespace level:** not computed. Several namespaces are declared by more than one project (`Piranha`, `Piranha.Repositories`, `Piranha.Services`, `Piranha.AspNetCore`, `Piranha.AspNetCore.Http`, `Piranha.Manager`), so a namespace→module mapping would be ambiguous.

## Namespace imports (CRG `IMPORTS_FROM`, excluding Migrations)

| Imported namespace | Importing files |
|---|---|
| `Piranha.Models` | 140 |
| `Piranha.Extend.Fields` | 51 |
| `Piranha.Extend` | 34 |
| `Piranha.Manager.Models` | 24 |
| `Piranha` | 22 |
| `Piranha.Repositories` | 20 |
| `Piranha.Services` | 19 |
| `Piranha.Cache` | 16 |
| `Piranha.AttributeBuilder` | 14 |
| `Piranha.AspNetCore.Services` | 12 |

## Inheritance hubs (CRG `INHERITS`, by base type)

| Base type | Inheritors | Notes |
|---|---|---|
| `Migration` | 100 | EF Core migrations across 4 providers + Identity |
| `Controller` | 19 | Manager API controllers, WebApi, examples |
| `BaseTestsAsync` | 19 | `test/Piranha.Tests` integration-test base |
| `PageModel` | 15 | Razor Pages (Manager, Identity, examples) |
| `ISerializer` | 14 | Field serializers (`core/Piranha/Extend/Serializers`) |
| `Block` | 12 | Built-in content blocks (`core/Piranha/Extend/Blocks`) |
| `ITranslatable` | 11 | Translatable data entities |
| `ISearchable` | 9 | Searchable fields |
| `ContentTypeBase` | 8 | Page/Post/Site/Content types |
| `IField` / `SimpleField<T>` | 7 / 6 | Field type hierarchy (`core/Piranha/Extend/Fields`) |
| `IModule` | 6 | Piranha modules (Manager, WebApi, TinyMCE, Data.EF, Identity, …) |

## Resolved call hubs (CRG `CALLS`, method in-degree summed per class)

| Class | File | Resolved call in-degree |
|---|---|---|
| `PiranhaUrlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 29 |
| `DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 26 |
| `MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 24 |
| `ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 19 |
| `ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 19 |
| `Config` | `core/Piranha/Config.cs` | 19 |
| `PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 17 |
| `PageService` | `core/Piranha/Services/Internal/PageService.cs` | 17 |
| `PageService` (Manager) | `core/Piranha.Manager/Services/PageService.cs` | 16 |
| `ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 15 |

These counts are mostly intra-file calls (the 467 resolved edges), so they show internal complexity more than cross-module coupling.
