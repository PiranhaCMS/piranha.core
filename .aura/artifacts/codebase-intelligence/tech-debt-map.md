# Tech Debt Map

_Generated 2026-12-04 at commit `90f9636b10f9e80b2bfaf7c45daa61d01d012f5a` by codebase-intelligence/scan (`mvp-only=false`, CRG-only mode)._

## Summary

This map lists 12 debt candidates derived only from this scan's artifacts: `risk-areas.md`, `dependency-graph.md` / `.json`, `component-inventory.md` and `classification.json`.

- **High coupling (5):** the domain-model ↔ EF-entity pair (`Content`/`Page`/`Post`/`Media`), the `IApi`/`App` composition roots, `DataModelMapper`, and `Config`.
- **Large components (7):** every service and repository class over 500 lines.
- **Limitations:**
  - CRG resolves only 467 of 72,426 C# call edges, and DI wiring is invisible to it, so call-based coupling is under-reported.
  - Fan-in is matched by simple type name.
  - No modernization target is defined, so no `framework-mismatch` items are emitted.

## Debt Items

```json
{
  "schema_version": "1.0",
  "items": [
    {
      "id": "DEBT-001",
      "title": "High coupling around the Content model/entity pair",
      "category": "high-coupling",
      "affected_component": "data/Piranha.Data.EF/Data/Content.cs::Content; core/Piranha/Models/Content.cs::Content",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "MEDIUM",
      "evidence": [
        "risk-areas.md lists Content as HIGH with file fan-in 108 (P95 threshold 32).",
        "Fan-in is matched by simple name, so it is shared between the domain model, the EF entity and a localization marker class."
      ],
      "suggested_remediation": "Before changing generic-content storage, map every consumer of the Content model and entity; keep model and entity changes in separate, test-backed steps.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, row Content" }
      ]
    },
    {
      "id": "DEBT-002",
      "title": "High coupling around Page/Post/Media model-entity pairs and their inheritance trees",
      "category": "high-coupling",
      "affected_component": "core/Piranha/Models/{Page,Post,Media}.cs; data/Piranha.Data.EF/Data/{Page,Post,Media}.cs",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "MEDIUM",
      "evidence": [
        "risk-areas.md: Media fan-in 70, Page fan-in 68 with 17 inheritors, Post fan-in 44 with 12 inheritors (all HIGH).",
        "dependency-graph.md: Piranha.Models is imported by 140 files."
      ],
      "suggested_remediation": "Treat page/post/media shape changes as cross-cutting: plan model, EF entity, DataModelMapper and four-provider migration changes together, with integration tests on SQLite.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, rows Media, Page, Post" },
        { "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md", "reference": "Namespace imports, Piranha.Models" }
      ]
    },
    {
      "id": "DEBT-003",
      "title": "IApi and App act as broad composition roots",
      "category": "high-coupling",
      "affected_component": "core/Piranha/IApi.cs::IApi; core/Piranha/App.cs::App",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md: IApi file fan-in 57 (HIGH); App file fan-in 65 and call in-degree 9 (HIGH).",
        "dependency-graph.md: core/Piranha has 18 inbound project references, the most of any module."
      ],
      "suggested_remediation": "Keep IApi/App signatures stable (public NuGet surface); add members additively and cover them with tests in test/Piranha.Tests.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, rows IApi, App" },
        { "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md", "reference": "Top inbound, core/Piranha" }
      ]
    },
    {
      "id": "DEBT-004",
      "title": "DataModelMapper concentrates model-to-entity mapping calls",
      "category": "high-coupling",
      "affected_component": "data/Piranha.Data.EF/Mapping/DataModelMapper.cs::DataModelMapper",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md: DataModelMapper has resolved call in-degree 26, the highest of any C# data-layer class (HIGH).",
        "risk-areas.md most-called methods: DataModelMapper.Map (8) and DataModelMapper.MapContentBase (7) are among the top called."
      ],
      "suggested_remediation": "Add mapping round-trip tests (see test/Piranha.Tests/DataModelMapperTests.cs) before changing mapping rules for any content type.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, row DataModelMapper; Most-called methods" }
      ]
    },
    {
      "id": "DEBT-005",
      "title": "Config is a heavily called static parameter hub",
      "category": "high-coupling",
      "affected_component": "core/Piranha/Config.cs::Config",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md: Config call in-degree 19 (P95), Config.SetParam is the most-called method (19)."
      ],
      "suggested_remediation": "Route new settings through the existing Config parameter API and cover defaults with tests in test/Piranha.Tests/Config.cs.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, row Config; Most-called methods, Config.SetParam" }
      ]
    },
    {
      "id": "DEBT-006",
      "title": "PostRepository is a large component",
      "category": "large-component",
      "affected_component": "data/Piranha.Data.EF/Repositories/PostRepository.cs::PostRepository",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 1076, method_count 19 (line_count > 500)."
      ],
      "suggested_remediation": "Extract query/translation concerns into smaller units when touching post persistence, guarded by PostTests.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "data/Piranha.Data.EF, PostRepository" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "Large components" }
      ]
    },
    {
      "id": "DEBT-007",
      "title": "Core PageService is a large component",
      "category": "large-component",
      "affected_component": "core/Piranha/Services/Internal/PageService.cs::PageService",
      "risk": "MEDIUM",
      "impact": "HIGH",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 1072, method_count 20.",
        "risk-areas.md: resolved call in-degree 17."
      ],
      "suggested_remediation": "Split caching, hook invocation and validation paths into focused collaborators incrementally, covered by test/Piranha.Tests/Services/PageTests.cs.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "core/Piranha, PageService" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "Large components; MEDIUM note on PageService" }
      ]
    },
    {
      "id": "DEBT-008",
      "title": "Core PostService is a large component",
      "category": "large-component",
      "affected_component": "core/Piranha/Services/Internal/PostService.cs::PostService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 1014, method_count 22."
      ],
      "suggested_remediation": "Mirror any PageService decomposition here; keep page/post behavior symmetric and covered by PostTests.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "core/Piranha, PostService" }
      ]
    },
    {
      "id": "DEBT-009",
      "title": "Utils is a large catch-all helper class",
      "category": "large-component",
      "affected_component": "core/Piranha/Utils.cs::Utils",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 977, method_count 15.",
        "risk-areas.md: Utils file fan-in 38 (HIGH)."
      ],
      "suggested_remediation": "Group helpers by concern (slugs, hashing, reflection, URLs) when adding new ones instead of extending Utils.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "core/Piranha, Utils" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, row Utils" }
      ]
    },
    {
      "id": "DEBT-010",
      "title": "PageRepository is a large component",
      "category": "large-component",
      "affected_component": "data/Piranha.Data.EF/Repositories/PageRepository.cs::PageRepository",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 963, method_count 18.",
        "risk-areas.md: PageRepository.MovePages has call in-degree 9."
      ],
      "suggested_remediation": "Isolate page-tree operations (MovePages, sort order) behind tested helpers before modifying hierarchy behavior.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "data/Piranha.Data.EF, PageRepository" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "Most-called methods, PageRepository.MovePages" }
      ]
    },
    {
      "id": "DEBT-011",
      "title": "Manager PageService is a large component",
      "category": "large-component",
      "affected_component": "core/Piranha.Manager/Services/PageService.cs::PageService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 863, method_count 19.",
        "risk-areas.md: resolved call in-degree 16."
      ],
      "suggested_remediation": "Separate edit-model transformation from persistence orchestration; add Manager-level tests (test/Piranha.Manager.Tests is currently thin).",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "core/Piranha.Manager, PageService" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "Large components" }
      ]
    },
    {
      "id": "DEBT-012",
      "title": "EF ContentService is a large component",
      "category": "large-component",
      "affected_component": "data/Piranha.Data.EF/Services/Internal/ContentService.cs::ContentService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md: line_count 841, method_count 15.",
        "risk-areas.md: ContentService call in-degree 19 (HIGH); ContentService.DeserializeValue call in-degree 9."
      ],
      "suggested_remediation": "Cover field (de)serialization with focused tests before changing region/field transformation.",
      "source_artifacts": [
        { "path": ".aura/artifacts/codebase-intelligence/component-inventory.md", "reference": "data/Piranha.Data.EF, ContentService" },
        { "path": ".aura/artifacts/codebase-intelligence/risk-areas.md", "reference": "HIGH table, row ContentService (EF)" }
      ]
    }
  ]
}
```

## Notes

- **`dependency-cycle`: omitted.** `dependency-graph.md` reports no project-reference cycles and no direct `INHERITS` cycles. Namespace-level cycles were not computed because namespaces are shared across projects.
- **`deprecated-api`: omitted.** No upstream artifact flags deprecated API usage. `classification.json` records Vue 2.6.10 in the Manager UI, but whether Vue 2 counts as debt depends on a modernization decision this scan does not make.
- **`framework-mismatch`: omitted.** No modernization target is stated. The libraries already multi-target net8.0/net9.0.
- **`missing-abstraction`: omitted.** There is no graph evidence of repeated cross-boundary access. DI-mediated access is invisible to CRG.
- **Other large components (> 500 lines) not itemized:** `ContentTypeBuilder` (706), Manager `PostService` (680), `MediaService` (674), `ContentRepository` (601), `ContentFactory` (584), Manager `ContentService` (549), `SiteService` (543), `Db` (535). All are listed in `risk-areas.md` § Large components.
