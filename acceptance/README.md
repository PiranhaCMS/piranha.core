# Acceptance Ledger

Git-tracked, cross-team static acceptance contract for this project.

## Layout

| Path | Purpose |
| --- | --- |
| `ledger.yml` | Static acceptance contract, keyed on durable `ac_uid`. |
| `report-templates/` | Optional per-customer report shaping specs, applied by `aura acceptance report --template <customer>`. Presentation only — they never recompute a metric or alter a gate verdict. Create the directory when you need one. |

## What lives here vs. `.aura/artifacts/acceptance/runs/`

- This tree is **static, human-reviewable, git-tracked**. `ledger.yml` carries
  NO runtime status — only the durable acceptance criteria contract.
- Fresh pass/fail evidence is generated per run under
  `.aura/artifacts/acceptance/runs/`, which is gitignored (covered by `.aura/`).
- Entries are promoted into the ledger at the Session Completion Handoff on
  PASS verdicts only.
