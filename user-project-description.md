# Piranha CMS (piranha.core) — AURA testbed

## Purpose
Piranha CMS is a decoupled, cross-platform CMS built for .NET and Entity Framework Core, with a
modular, extensible architecture (from `README.md`). This copy is an internal testbed for running a
normal developer work cycle (features, bug fixes, refactors) on a real legacy .NET codebase.

## Users and Stakeholders
- Owner and user: our internal team, using this copy as a sandbox/evaluation environment.
- Although it is a testbed, it is treated like a normal development environment.
- Pull requests target the personal fork https://github.com/gurbuzali/piranha.core, not upstream
  PiranhaCMS/piranha.core.

## Scope (First Increment)
No concrete scope yet. Work items (a feature, a bug fix, etc.) are chosen per development cycle.

## Domain Terms
From `core/Piranha/Models/`: Site, Page, Post, Post Archive, Block, Region, Field, Content Type
(Page/Post/Site type), Media / Media Folder, Alias, Sitemap. The Manager is the admin UI
(`core/Piranha.Manager`, served at `~/manager`, from `README.md`).

## Constraints
- Stack: C#; libraries target `net8.0;net9.0` (from `Directory.Build.props`); EF Core data providers
  for SQLite, SQL Server, MySQL, PostgreSQL (from `data/`); Manager front-end assets built with
  npm + gulp (from `README.md`).
- CI: GitHub Actions `dotnet.yml` (Linux), `dotnet_win.yml` (Windows), CodeQL (from `.github/workflows/`).

## Success Criteria
A piece of work is done when a pull request for it is open against the fork
gurbuzali/piranha.core.

## Existing System
A mature, multi-project solution (`Piranha.sln`): core (`core/`), EF data providers (`data/`),
ASP.NET Identity integration (`identity/`), example web apps (`examples/MvcWeb`,
`examples/RazorWeb`) and xUnit test projects (`test/`).

## Open Items
- Git remote: `origin` points at upstream PiranhaCMS/piranha.core; the fork
  gurbuzali/piranha.core is not configured as a remote, so PRs cannot target it yet.
- `.aura/settings.json` has no `git.base_branch` / `git.pr_required`.
- Behavior that must be preserved and explicit non-goals: not yet defined.
