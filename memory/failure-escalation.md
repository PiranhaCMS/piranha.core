---
id: template-failure-escalation
description: Protocol for capturing repeated failures and promoting them into durable harness improvements.
priority: P1
schema_version: "1.0.0"
type: failure-protocol
scope: project
privacy: team
status: active
---

# Failure Escalation Protocol

Use this protocol when the same failure pattern appears more than once in task execution, review, or retrospective work.

## Escalation Levels

### First Occurrence

- Record the failure in the task, PR, or review notes.
- Capture the immediate fix or workaround.
- Name the missing capability if it is already clear.

### Second Occurrence

- Create or update a lessons-learned entry using `lessons-learned.md`.
- Describe the repeated pattern, not just the latest symptom.
- Identify whether the gap is in knowledge, tooling, policy, prompt design, or automation.

### Recurring Pattern

- Propose a durable harness change:
  - new rule or guardrail
  - new scanner or CI check
  - prompt or skill update
  - template or documentation change
- Link the proposal to the lessons-learned entry.
- Track follow-up work in issue/task management.

## Required Questions

When escalating, answer these questions explicitly:

1. What failed?
2. What capability was missing?
3. Why did the current harness allow this to recur?
4. What change would make this failure less likely next time?
5. How will that change be validated?

## Exit Condition

The escalation is complete only when the repeated failure is converted into a tracked harness improvement or an explicit human decision not to automate it.
