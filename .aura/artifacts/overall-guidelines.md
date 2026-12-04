# Overall Guidelines

> These are organization-wide (OBSS / customer) global guidelines that apply to ALL projects. They represent non-negotiable standards and best practices enforced across the entire organization.
>
> For this repository they come from the AURA policy layer (`.aura/assets/policies/constitutions/`, `.aura/assets/policies/standards/`, `.aura/assets/org/policies/`) and from the upstream project's own contribution rules (`CONTRIBUTING.md`, `SECURITY.md`, `LICENSE`). On conflict, the AURA precedence in `AGENTS.md` applies: Constitution > Standard > Org > project guidelines > project config.

## Code Quality Standards

### General Principles

- Read the existing code before changing it. Match the surrounding style rather than introducing a new one: the repository has no `.editorconfig`, analyzers or formatter, so consistency is enforced by review.
- Keep the framework **lightweight**, **cross-platform** and **framework-only**. Nothing in a core package may depend on a specific OS or runtime environment or produce client code (`CONTRIBUTING.md`).
- Public APIs in shipped packages are documented with XML doc comments; `GenerateDocumentationFile` is on for every package (`Directory.Build.props`).
- Do not leave `TODO`/`FIXME` without a tracked issue (beads `br` in this workspace).
- Treat public types and members of `core/*`, `data/*` and `identity/*` as published NuGet API. Avoid breaking changes unless the work item explicitly calls for them.

### Naming Conventions

- C# naming follows .NET conventions: `PascalCase` for types, methods and properties; `_camelCase` for private fields; `I`-prefixed interfaces; `Async` suffix on asynchronous methods (as in `core/Piranha/Services/Internal/*`).
- Names say what something is or does; avoid abbreviations except the established ones (`Db`, `Api`).

### Error Handling

- Never swallow exceptions silently. Validation failures surface as `ValidationException` (as in `AliasService`), and hook-specific exceptions follow the existing patterns.
- Do not leak sensitive input in error messages (see upstream fix #2166, which removed an entered password from an error message).

## Security Requirements

- No secrets in source code or committed config. Connection strings and keys come from configuration or environment; committed samples stay empty (`examples/*/appsettings.json`).
- Validate and sanitize all external input. HTML entered in the Manager must be sanitized (DOMPurify; upstream fixes #2163–#2165, #2167).
- Authorization is permission-based. New Manager or Web API endpoints must declare the matching permission policy and keep antiforgery validation on state-changing Manager endpoints.
- Default credentials (`admin` / `password` in the examples) are for local development only.
- Follow the AURA security constitution (`.aura/assets/policies/constitutions/security.md`). Run `skill:security-audit` guidance for security-relevant changes.
- Report vulnerabilities in upstream Piranha privately (`SECURITY.md`).

## Testing Standards

- Every new feature includes adequate tests in the matching test project. A new project gets a new matching test project (`CONTRIBUTING.md`).
- Every bug fix includes a regression test (for example the recent "Add user list role regression test" commit).
- Integration tests must run on **SQLite**, seed their own data and delete it afterwards, so they can run repeatedly without a reset (`CONTRIBUTING.md`).
- Test coverage should go up, or at least stay the same, with each change (`CONTRIBUTING.md`).
- Never use production or real user data in tests.

## Documentation

- `README.md` covers setup, templates, build and the Manager login. Update it when developer-facing setup changes.
- Upstream user documentation lives at piranhacms.org. Changes to public behavior should note what the docs need to say in the PR description.
- Record architecture decisions in `memory/decisions/` (AURA curated memory) when a work item makes one.

## Performance & Observability

- Use the model cache abstractions (`ICache`, `App.CacheLevel`) rather than ad-hoc caching. Services must stay correct both with and without a cache, as the `*MemoryCache` / `*DistributedCache` test variants show.
- Avoid N+1 query patterns in repositories and Manager services (see upstream fix #2175).
- Use `Microsoft.Extensions.Logging` for logging. The examples configure log levels in `appsettings.json`.

## Accessibility & Internationalization

- All Manager UI strings go through `ManagerLocalizer` and `.resx` resources in `core/Piranha.Manager.Localization/Resources`. Add only the base (English) resource; translations come from Crowdin (`crowdin.yml`).
- Manager UI changes keep RTL support: the build produces `*.rtl.css` through `gulp-rtlcss`.

## Compliance & Legal

- Every C# source file starts with the project's MIT license header ("Copyright (c) .NET Foundation and Contributors …"), as in existing files.
- New third-party dependencies must have MIT-compatible licenses (`LICENSE`, `PackageLicenseExpression` MIT).
- Follow the AURA compliance, ethics and governance constitutions (`.aura/assets/policies/constitutions/compliance.md`, `ethics.md`, `.aura/assets/org/policies/constitutions/governance.md`).

## AI/LLM-Specific Guidelines

- All AI-generated artifacts, code comments, commit messages and PR descriptions are in English.
- AI agents follow the AURA workflow and guardrails (`AGENTS.md`, `.aura/assets/policies/standards/guardrails.md`, `.aura/assets/org/policies/standards/guardrails.md`). They never bypass quality gates, hooks or guardrail files.
- Claims of completion require fresh verification evidence such as a build, tests and gate output (`skill:verification`).
- Do not publish, push or open PRs without the operator's consent. PRs for this repository target the fork `gurbuzali/piranha.core`, never upstream.
