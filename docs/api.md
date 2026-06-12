# API

The API exposes a small work-item tracking surface.

## Health

```text
GET /health
```

Returns the application health status.

## List Work Items

```text
GET /api/work-items
```

Returns all work items sorted by creation time.

## Get Work Item

```text
GET /api/work-items/{id}
```

Returns `404 Not Found` when the item does not exist.

## Create Work Item

```text
POST /api/work-items
```

Request:

```json
{
  "title": "Prepare release checklist",
  "description": "Create the public-safe checklist for a release review."
}
```

Validation:

- `title` is required.
- `title` must be 120 characters or fewer.

## Complete Work Item

```text
POST /api/work-items/{id}/complete
```

Marks an existing work item as completed.
