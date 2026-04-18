# FEAT-000001 — Get Books

## Summary

Retrieve books owned by a specific user with support for pagination and title search.

## Endpoint

```
GET /api/books?userId={guid}&name={string?}&start={int=0}&limit={int=20}
```

## Query Parameters

| Parameter | Type | Required | Default | Constraints |
|-----------|------|----------|---------|-------------|
| `userId` | Guid | Yes | — | Non-empty Guid |
| `name` | string | No | — | Case-insensitive substring match on Title |
| `start` | int | No | 0 | >= 0 |
| `limit` | int | No | 20 | 1–100 |

## Response (200 OK)

```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Harry Potter and the Sorcerer's Stone",
      "author": "J.K. Rowling",
      "coverImageUrl": "https://example.com/covers/hp1.jpg",
      "rating": 5
    }
  ],
  "total": 42,
  "start": 0,
  "limit": 20
}
```

## Response (400 Bad Request)

Returned when validation fails (e.g., empty `userId`, `limit` out of range).

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "UserId": ["UserId is required."]
  }
}
```

## Book Fields

| Field | Type | Nullable | Notes |
|-------|------|----------|-------|
| `id` | Guid | No | Auto-generated |
| `userId` | Guid | No | Owner identifier |
| `title` | string | No | Max 500 chars |
| `author` | string | Yes | Max 300 chars |
| `coverImageUrl` | string | Yes | Max 2048 chars |
| `rating` | int | Yes | 1–5 scale |

## Filtering Rules

- `userId` is always applied — results are scoped to a single user.
- `name` filter uses case-insensitive `LIKE '%value%'` on `Title`.
- Results are ordered alphabetically by `Title` (required for stable pagination).

## Out of Scope

- Authentication and authorization
- Write operations (create, update, delete)
- Sorting by fields other than title
