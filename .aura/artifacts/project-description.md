# Project Description

## Project Name

Piranha CMS (`piranha.core`), internal AURA testbed copy

## Overview

Piranha CMS is a decoupled, cross-platform CMS for .NET and Entity Framework Core. It is built as a modular set of NuGet packages: a core content API, EF Core data providers, an ASP.NET Core integration layer, a Vue-based admin UI (the Manager), a headless Web API and ASP.NET Identity integration (from `README.md`). This repository is an internal testbed copy of upstream `PiranhaCMS/piranha.core`, used to run a normal developer work cycle on a real legacy .NET codebase (from `user-project-description.md`).

## Problem Statement

- **For Piranha's users:** .NET developers need a lightweight, extensible CMS library they can embed in their own ASP.NET Core apps, with editor-friendly content management and no lock-in to one database or hosting model (from `README.md` and `CONTRIBUTING.md`: "framework", "cross platform", "lightweight").
- **For this copy's owners:** the team needs a realistic brownfield codebase on which to practise feature, bug-fix and refactor cycles end to end, with pull requests opened against the personal fork `https://github.com/gurbuzali/piranha.core` (from `user-project-description.md`).

## Target Users

- **Primary (this copy):** our internal team, using it as a sandbox that is treated like a normal development environment.
- **Primary (the product):** .NET developers who build sites on Piranha through the NuGet packages and `dotnet new` templates.
- **Secondary (the product):** content editors and administrators who use the Manager UI at `~/manager`.
- **Not stakeholders here:** the upstream maintainers. PRs go to the fork, not upstream.

## Core Capabilities

1. **Content model:** sites, pages (hierarchical, with page types), posts (archives, categories, tags), generic content and content groups. Content is built from typed regions, fields and blocks (`core/Piranha/Models`, `core/Piranha/Extend`).
2. **Content types from code:** attribute-based content-type builder (`core/Piranha.AttributeBuilder`).
3. **Persistence:** EF Core data layer with providers for SQLite, SQL Server, MySQL and PostgreSQL, each with its own migrations (`data/*`).
4. **Manager (admin UI):** Razor Pages area plus JSON API controllers under `manager/api/*` and a Vue 2 front-end. It covers content editing, media library, preview over SignalR, comments, aliases, languages and permissions (`core/Piranha.Manager`, `.LocalAuth`, `.Localization`, `.TinyMCE`).
5. **Delivery:** ASP.NET Core routing, middleware and helpers for MVC and Razor Pages sites (`core/Piranha.AspNetCore`, `.Hosting`). Optional headless Web API under `api/*` (`core/Piranha.WebApi`).
6. **Media:** local file storage or Azure Blob storage; image processing with ImageSharp (`core/Piranha.Local.FileStorage`, `core/Piranha.Azure.BlobStorage`, `core/Piranha.ImageSharp`).
7. **Security:** ASP.NET Identity users and roles with Piranha permissions, with SQLite, SQL Server, MySQL and PostgreSQL stores (`identity/*`).
8. **Extensibility:** hooks on service events (`core/Piranha/Runtime/HookManager.cs`), modules (`IModule`), custom fields, blocks and serializers, memory or distributed caching, and Manager localization in 30+ languages.

## Business Context

This copy exists so the team can evaluate and practise a structured AI-assisted development workflow (AURA) on a mature open-source .NET codebase. Value comes from realistic work items (features, bug fixes, refactors) delivered as reviewable PRs to the fork. Piranha's own business value — an MIT-licensed, embeddable .NET CMS — is the context that makes those work items realistic.

## Current State

- **Status:** Development (testbed). Upstream is actively maintained. The latest upstream merge at HEAD is PR #2175 ("Fix user list N+1 queries").
- **Maturity:** Mature. Package version 12.2.0 (`Directory.Build.props`), about 3,000 commits of history, multi-targeting net8.0 and net9.0.
- **Team Size:** our internal team. The exact number of contributors is not recorded.
- **First increment:** none fixed yet. Work items are chosen per development cycle (from `user-project-description.md`).

## Key Integrations

| Integration | Purpose | Direction |
|-------------|---------|-----------|
| Relational database (SQLite / SQL Server / MySQL / PostgreSQL via EF Core) | Content, media metadata and identity storage | Bidirectional |
| Azure Blob Storage (optional package) | Media file storage | Outbound |
| Local file system | Default media storage (`uploads/`) | Outbound |
| NuGet.org | Package publishing (upstream `publish_to_nuget.yml`) | Outbound |
| GitHub Actions + Coveralls | CI build/test on Linux and Windows; coverage reporting | Outbound |
| Crowdin | Manager UI translations (`crowdin.yml`) | Bidirectional |
| GitHub fork `gurbuzali/piranha.core` | PR target for this testbed's work | Outbound |

## Domain Glossary

| Term | Definition |
|------|-----------|
| Site | A website instance with its own page tree, hostnames and site type (`Models/Site.cs`) |
| Page | A routed, hierarchical content item in a site's sitemap, defined by a page type (`Models/Page.cs`, `PageType.cs`) |
| Post | A dated content item that belongs to an archive page, with category and tags (`Models/Post.cs`, `PostType.cs`) |
| Archive / Post Archive | A page that lists posts (`Models/PostArchive.cs`) |
| Content / Content Group | Generic, non-routed content items and their grouping (`Models/Content.cs`, `ContentGroup.cs`) |
| Content Type | The schema of a page, post, site or content item: regions, fields, routes (`Models/ContentType*.cs`) |
| Region | A named group of fields on a content type (`ContentTypeRegion.cs`) |
| Field | A typed value (string, HTML, date, media, page, …) inside a region (`Extend/Fields`) |
| Block | A reusable content component in a page or post body (`Extend/Blocks`) |
| Alias | A redirect from an old URL to a page (`Models/Alias.cs`) |
| Sitemap | The structured page tree of a site (`Models/Sitemap.cs`) |
| Media / Media Folder | Uploaded files with versions and folders (`Models/Media*.cs`) |
| Manager | The admin UI at `~/manager` (`core/Piranha.Manager`) |
| Hook | A callback registered on service events such as before-save or after-delete (`Runtime/HookManager.cs`) |
| Module | A pluggable Piranha package that registers itself with the app (`IModule`) |
