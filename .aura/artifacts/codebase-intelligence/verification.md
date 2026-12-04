# Codebase Intelligence — Verification

mode: crg-only
_last_commit:90f9636b10f9e80b2bfaf7c45daa61d01d012f5a

- **Generated:** 2026-12-04 (scan run on branch `master`)
- **Engines:** `code-review-graph` (structural graph). `have_graph: yes` (4,141 nodes, 78,655 edges after excluding vendored assets).
- **Semantic index:** absent. The operator opted out of aura-sense (`.aura/settings.json` `codebase_intelligence.aura_sense.enabled: false`) after an aborted full-repo index; no aura-sense grounding checks ran.
- **GitNexus:** disabled (default).
- **SCIP:** `state: skipped`, `reason: no-java-sources` (`scip/status.json`). Expected for a C# repository.
- **web_surface:** absent (no JSP/JSF/Facelets pages; `aura web-surface-scan` found nothing to do).
- **mvp-only:** false (`tech-debt-map.md` produced).

## Scan notes

- **Repository exclusions:** `.code-review-graphignore` gained a project block outside AURA's marked block. It excludes vendored and built front-end assets: `core/Piranha.Manager/assets/dist/**`, `core/Piranha.Manager.TinyMCE/assets/tinymce/**`, `*.min.js` and `*.min.css`. The first build included them (8,145 nodes); the graph was rebuilt without them.
- **C# INHERITS backfill:** `aura crg-inherits-backfill` was skipped after a non-fatal error (`maximum recursion depth exceeded`). CRG already emits C# `INHERITS` natively in this version (557 edges), so the impact is limited to any edges the backfill would have added.
- **C# call resolution:** only 467 of 72,426 `CALLS` edges resolve to qualified nodes, so call-based metrics under-report coupling. `risk-areas.md` adds a file fan-in heuristic, labelled `_pedigree: crg+fan-in-heuristic`.

## Completeness probes (M4)

The Java probe recipes in the scan skill were adapted to C# with the same intent. A fixed seed (`20261204`) makes them reproducible.

| Artifact | Probe | Result | Threshold | Status |
|---|---|---|---|---|
| `component-inventory.md` | 10 random public `class`/`interface`/`enum`/`record` names from tracked `.cs` (excluding `Migrations/`, 572 candidates), string presence in inventory | 10/10 (`SiteField`, `AliasOnAfterDeleteException`, `PageComment`, `CommentItem`, `IContentGroupService`, `FieldTypeAttribute`, `Content`, `StructureModel`, `IContentGroupRepository`, `PageTypeArchiveItemAttribute`) | ≥ 9/10 | PASS |
| `dependency-graph.json` | 10 random `using` lines (`git grep`, excluding `Migrations/`) → matching `IMPORTS_FROM` edge for that file and namespace | 10/10 | ≥ 9/10 | PASS |
| `risk-areas.md` | Top-5 methods by CRG `CALLS` in-degree (provenance-excluded query from the scan skill) present in `risk-areas.md` | 5/5 (`Config.SetParam`, `PiranhaUrlExtensions.Url`, `ContentFactory.InitFieldAsync`, `MediaTypeList.ContainsExtension`, `ContentService.DeserializeValue`) | ≥ 4/5 | PASS |

## Artifact validity

| Artifact | Check | Status |
|---|---|---|
| `classification.json` | `jq empty` | PASS |
| `dependency-graph.json` | `jq empty`; top-level `edges` array present | PASS |
| `component-inventory.md` | Markdown tables per module | PASS |
| `risk-areas.md` | Every row has `_pedigree` | PASS |
| `tech-debt-map.md` | Fenced JSON parses; 12 items with all required fields, valid categories/levels, existing `source_artifacts` paths (scan skill Node check) | PASS |
| `tech-debt-map.md` | HIGH entries in `risk-areas.md` are traced (DEBT-001…005 cite `risk-areas.md`) | PASS |
| `scip/status.json` | `jq empty`; terminal `state` | PASS |

## Grounding

M3 LLM grounding probes are deferred in the scan skill. Claims in `risk-areas.md`, `dependency-graph.md` and `tech-debt-map.md` are taken from CRG queries over `.code-review-graph/graph.db`, the `.csproj` `ProjectReference` entries, and a token scan of tracked `.cs`/`.cshtml`/`.razor` files at the commit above.

## Items needing human review

- File fan-in uses **simple type names**. Same-named types (`Content`, `Page`, `Post`, `Media`, `Site`, `Permission(s)`, `Module`, `Utils`, `IDb`) share counts across the domain model, the EF entity and localization marker classes.
- DI-injected coupling (`IApi`, `I*Service`, `I*Repository`) is invisible to CRG. Service and repository classes rank LOW on fan-in even though they sit on the main content workflow.

## Re-check (2026-12-04, bootstrap re-run)

HEAD moved from `90f9636b` after the scan, but no `.cs`, `.csproj`, `.props`, front-end or Razor file changed (only AURA scaffolding, memory, ignore files and docs). The structural artifacts remain valid, so no refresh was run. Mode stays `crg-only`; aura-sense was not used (operator instruction `no aura-sense`).
