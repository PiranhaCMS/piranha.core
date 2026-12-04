# Project Memory

Curated, git-tracked memory for this project. Source of self-learning and compound engineering across AURA sessions.

## Layout

| Path | Purpose |
| --- | --- |
| `lessons-learned.md` | Append-only roll-up of recurring failure patterns. Promote entries here once a per-incident failure recurs. |
| `failure-escalation.md` | Escalation protocol for repeated failures (first → second → recurring). |
| `decisions/` | Architectural decisions and accepted trade-offs. One Markdown file per decision. |
| `conventions/` | Team-level rules established and applied across sessions. One file per convention. |
| `failures/` | Per-incident failure entries (`YYYY-MM-DD-<slug>.md`). Symptom / hypothesis / attempt / outcome / lesson. |
| `skills-learned/` | Reusable procedural patterns extracted from execute. Promoted to authored skills via PR after reuse. |

## What lives here vs. `.aura/artifacts/memory/log/`

- This tree is **curated, human-reviewable, git-tracked**.
- The runtime observability log lives under `.aura/artifacts/memory/log/` and is gitignored.

## Front-matter

Every entry carries YAML front-matter declaring `type`, `scope` (`project` | `org` | `user-global`), `created`, `session-id`, and `privacy` (`public` | `team` | `private`). The two installed roll-up containers (`lessons-learned.md`, `failure-escalation.md`) follow a reduced container schema. The full operational contract — required fields per type, validation rules, well-known container paths — lives in `.skern/skills/memory-write/references/memory-schemas.md`.

## Scope

Memory in this directory is **project-scoped**. It does not auto-propagate to other projects, your user-global memory (`~/.aura/memory/`), or your org memory (`~/.aura/memory/org/<slug>/`). Cross-scope promotion is explicit and PR-gated.
