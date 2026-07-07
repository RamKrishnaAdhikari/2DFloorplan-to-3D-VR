# System Overview

This document gives a simple overview of the three main parts of the system and how they work
together.

```mermaid
graph TB
    User["User"] --> Frontend["Frontend<br/>(Web Upload Page)"]
    Frontend --> Backend["Backend<br/>(Webserver branch)"]
    Backend --> Frontend
    Frontend --> JSON["Floorplan Data (JSON)"]
    JSON --> Unity["Unity Project<br/>(3D / VR Viewer)"]
    Unity --> User
```

## Backend (`Webserver` branch)

**Purpose:** Analyzes an uploaded floorplan image and detects rooms, walls, doors and windows.

**How it works:** The user uploads an image, the Backend processes it using an AI model, and
returns the detected floorplan as structured data (JSON).

**Technology:** Python backend service (Flask), exposing one endpoint:

```python
@app.route('/process', methods=['POST'])
def process_image():
    # analyze the uploaded image and return the result
    ...
```

**Example response:**

```json
{ "items": [ { "type": "door", "minX": 360, "minY": 282, "maxX": 416, "maxY": 286 } ] }
```

## Frontend (`landing-page` branch)

**Purpose:** A simple website where a user can upload a floorplan image and see the results.

**How it works:** The page lets the user select or drag in an image, sends it to the Backend,
and displays a short summary of what was detected. The result can also be downloaded.

**Technology:** A basic web page (HTML, CSS, JavaScript).

## Unity Project (`Unity-Project` branch)

**Purpose:** Builds a walkable 3D version of the floorplan and lets the user explore it.

**How it works:** The app loads the floorplan data and automatically generates the rooms, walls,
doors and windows in 3D. The user can then walk through the building either on a normal screen or
using a VR headset.

```csharp
FloorplanData data = JsonUtility.FromJson<FloorplanData>(jsonText);
Generate3D(data);
```

**Technology:** Unity (game engine) with VR support.

## Summary

| Component | Input | Output |
|---|---|---|
| Backend | Floorplan image | Floorplan data (JSON) |
| Frontend | User interaction | Sends image, shows results |
| Unity Project | Floorplan data (JSON) | 3D / VR walkthrough |

Each part focuses on one task, and together they form the complete pipeline: **image → data →
3D/VR experience**.

## Related Documentation

- [branch-overview.md](branch-overview.md) — which Git branch each component lives on
- [module-dependencies.md](module-dependencies.md) — internal structure of each component
- [data-flow.md](data-flow.md) — the runtime sequence, step by step
- [../components/](../components/) — detailed per-component documentation
