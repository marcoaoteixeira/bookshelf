# FEAT-000002 — Dashboard (Frontend)

## Summary
Build the SvelteKit frontend dashboard: a sidebar nav + paginated book-grid library view backed by `GET /api/books`.

## Endpoint used
`GET /api/books?userId={guid}&name={optional}&start={int=0}&limit={int=20}`

## Behaviour
- Sidebar displays brand, nav items (My Library active), and user name in footer.
- Top bar shows page title, subtitle with total book count, search input, and "Add Book" button (non-functional in this iteration).
- Stats row shows: Total Books (from API `total`), Currently Reading (`0` placeholder), Books Lent (`0` placeholder).
- Book grid renders cards with cover image, title, author, and star rating (1–5 or empty).
- Search filters by title (case-insensitive); submitting navigates to `?name=<value>&start=0`.
- Pagination uses `?start=` query param; Prev/Next buttons navigate through results.
- No authentication — a hardcoded demo GUID is used as `userId`.

## Out of scope
- Authentication / real user identity
- Add/edit/delete books
- "Currently Reading" and "Books Lent" real data
- Lent-card visual state
