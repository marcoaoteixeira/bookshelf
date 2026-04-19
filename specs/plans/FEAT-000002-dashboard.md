# Implementation Plan — FEAT-000002 Dashboard (Frontend)

## Files created
| Path | Purpose |
|------|---------|
| `src/lib/constants.ts` | `DEMO_USER_ID`, `DEFAULT_LIMIT` |
| `src/lib/api/books.ts` | `getBooksAsync` typed fetch wrapper |
| `src/lib/components/StatCard.svelte` | Stat counter card |
| `src/lib/components/BookCard.svelte` | Book card (cover, title, author, rating) |
| `src/lib/components/Sidebar.svelte` | Navigation sidebar |
| `src/routes/(app)/+layout.svelte` | Sidebar + main-area shell |
| `src/routes/(app)/+page.server.ts` | Server load: fetch books from API |
| `src/routes/(app)/+page.svelte` | My Library page |

## Files modified
| Path | Change |
|------|--------|
| `src/routes/+layout.svelte` | Add Google Fonts link |
| `src/routes/layout.css` | Add `@theme` block (colors, fonts) |
| `specs/README.md` | Mark FEAT-000002 as Done |
