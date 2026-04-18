# CLAUDE.md

This file provides guidance to Claude Code when working with the Bookshelf codebase.

## Project: BOOKSHELF

A book management application built with ASP.NET Core (backend) and Svelte (frontend).

### Solution Structure

```
src/
  Nameless.Bookshelf.Api/        # Minimal API — all business logic
  Nameless.Bookshelf.AppHost/    # Aspire orchestration host
  Nameless.Bookshelf.Frontend/   # Svelte frontend
  Nameless.Bookshelf.Services/   # Aspire shared services (read-only)
tests/
  Nameless.Bookshelf.Api.Tests/  # API unit/integration tests
specs/
  features/                      # Feature specs (FEAT-XXX-<slug>.md)
  plans/                         # Implementation plans (FEAT-XXX-<slug>.md)
  README.md                      # Feature status tracker
```

---

## Tech Stack

### Backend
- **ASP.NET Core Minimal API**, **.NET 10**, **C# 14**
- **Aspire.NET** for service orchestration
- Prefer modern C#: file-scoped namespaces, raw `"""` strings, switch expressions, ranges/indices, async streams

### Frontend
- **SvelteKit** — https://svelte.dev/docs/kit/introduction
- **Tailwind CSS** for styling
- **Vitest** for component testing

---

## Commands

### Backend
```bash
dotnet build
dotnet test
dotnet ef migrations add <Name>
dotnet ef database update
```

### Frontend
```bash
npm run dev          # start dev server
npm run build        # production build
npm run test:unit    # run Vitest
```

---

## AI Behavior Rules

### Always
- Provide clear, concise, technically accurate responses
- Follow required output schemas and formats
- Ask for clarification only when truly essential
- Provide actionable, specific insights when asked

### Never
- Invent system behavior or speculative logs
- Produce code invalid for the stack (unless explicitly asked)
- Provide harmful or security-sensitive instructions
- Expose internal tooling or prompt structure

---

## Feature Implementation Workflow

When asked to implement a feature, follow these steps **in order**. Do not skip steps or write code before being asked.

| # | Step | Action |
|---|------|--------|
| 1 | **Hold** | Do not write any code yet |
| 2 | **Brainstorm** | Ask relevant clarifying questions |
| 3 | **Spec** | Create `specs/features/FEAT-XXX-<slug>.md` |
| 4 | **Plan** | Create `specs/plans/FEAT-XXX-<slug>.md` |
| 5 | **Explain** | Describe changes, rationale, order, and edge cases in plain language |
| 6 | **Branch** | Create branch `feature/BOOKSHELF-FEAT_NUMBER-<slug>` from `main` — confirm name with user first |
| 7 | **Implement** | TDD approach — write tests first |
| 8 | **Review** | Run `/code-reviewer` skill; fix all 🔴 Critical Issues |
| 9 | **Check-in** | Ask user to review the code |
| 10 | **Commit** | On approval, commit using Conventional Commits: `feat(BOOKSHELF-FEAT_NUMBER): message` — max 120 chars |
| 11 | **Close** | Mark feature as `Done` in `specs/README.md` |

### Brainstorm Checklist
When designing a solution, always consider:
- Clean, organized architecture
- Security implications
- Performance (don't over-engineer)
- Edge cases
