# API Reference

The backend exposes a single endpoint used to analyze a floorplan image.

**Base URL (local):** `http://localhost:5000`

## `POST /process`

Analyzes an uploaded floorplan image and returns the detected walls, doors, windows and rooms.

### Request

| Field | Type | Required | Description |
|---|---|---|---|
| `file` | image file (`.png`, `.jpg`, `.jpeg`) | Yes | The floorplan image to analyze |
| `unique_rooms` | boolean | No | If `true`, applies stricter merging of detected rooms (default: `false`) |

Content type: `multipart/form-data`

Example request:

```bash
curl -X POST \
  -F "file=@sample_floorplan.png" \
  -F "unique_rooms=false" \
  http://localhost:5000/process
```

### Successful Response — `201 Created`

```json
{
  "items": [
    { "type": "wall",   "subtype": "exterior",      "minX": 196, "minY": 72,  "maxX": 435, "maxY": 86  },
    { "type": "window", "subtype": "standard",       "minX": 285, "minY": 72,  "maxX": 352, "maxY": 86  },
    { "type": "door",   "subtype": "interior_door",  "minX": 360, "minY": 282, "maxX": 416, "maxY": 286 }
  ],
  "rooms": [
    { "room_type": "room", "minX": 203, "minY": 79, "maxX": 432, "maxY": 472 }
  ]
}
```

**Field reference:**

| Field | Description |
|---|---|
| `items[].type` | One of `wall`, `door`, `window`, or `fixed_furniture` |
| `items[].subtype` | More specific classification (for example, `exterior`, `interior_door`, `standard`) |
| `items[].minX/minY/maxX/maxY` | Bounding box of the item, in pixel coordinates of the original image |
| `rooms[].room_type` | Detected room category (for example, `kitchen`, `bedroom`, `bath`, or generic `room`) |
| `rooms[].minX/minY/maxX/maxY` | Bounding box of the room, in pixel coordinates |

> Coordinates are in **pixel space** of the uploaded image, not real-world units. The Unity
> application converts these values into meters using a fixed scale factor when generating the
> 3D building.

### Error Responses

| Status | Example Body | Cause |
|---|---|---|
| `400 Bad Request` | `{ "error": "No file in request" }` | No file was attached to the request |
| `400 Bad Request` | `{ "error": "File type not allowed" }` | File is not a `.png`/`.jpg`/`.jpeg` |
| `500 Internal Server Error` | `{ "error": "Processing failed", "details": "..." }` | The analysis step failed unexpectedly |

## Matching Data Model (Unity Side)

The Unity application expects the exact same structure when reading a floorplan file. The
corresponding C# data model:

```csharp
[System.Serializable]
public class FloorplanItem
{
    public string type;
    public string subtype;
    public int minX, maxX, minY, maxY;
}

[System.Serializable]
public class FloorplanRoom
{
    public string room_type;
    public int minX, maxX, minY, maxY;
}

[System.Serializable]
public class FloorplanData
{
    public FloorplanItem[] items;
    public FloorplanRoom[] rooms;
}
```

This shared structure is what allows a JSON file produced by the backend to be loaded directly
into the Unity application without any conversion step.

## Related Documentation

- [../components/backend.md](../components/backend.md) — how the Backend implements this
  endpoint
- [../components/unity.md](../components/unity.md) — how the Unity Project consumes this data
- [test-report.md](test-report.md) — manual verification of this endpoint
- [../architecture/data-flow.md](../architecture/data-flow.md) — where this request fits in the
  overall system flow
