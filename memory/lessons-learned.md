---
id: template-lessons-learned
description: Append-only template for tracking recurring failure patterns and capability gaps.
schema_version: "1.0.0"
type: lessons-rollup
scope: project
privacy: team
status: active
---

# Lessons Learned

> Append-only log for tracking failure patterns encountered during AI-assisted development.
> Each entry captures what failed, why, and what was missing — so the same mistake is not repeated.

## How to Use

- **Add an entry** when the same failure pattern occurs a second time.
- **Promote to guardrails/guidelines** when a pattern becomes recurring (3+ occurrences).
- **Move to Archived** once a pattern has been promoted or is no longer relevant.

## Active

<!-- Append new entries below this line -->

### YYYY-MM-DD — [Short description]

- **Pattern:** [What keeps going wrong]
- **Root cause:** [Why it happens]
- **What was missing:** [tool | knowledge | access | constraint]
- **Resolution:** [How it was fixed or what rule was added]
- **Occurrences:** [Number of times observed]

## Archived

<!-- Move resolved/promoted entries here -->
