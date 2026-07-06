# Module Overview

This document gives a simple, high-level view of how the main parts inside each component relate
to each other. It focuses on structure, not implementation detail.

## Unity Project

```mermaid
graph TD
    Generation["World Generation<br/>(builds rooms, walls, doors, windows)"]
    Player["Player Control<br/>(movement, first-person view)"]
    Menus["Menus & File Selection"]
    Settings["Settings"]
    Minimap["Minimap"]

    Menus --> Generation
    Generation --> Player
    Generation --> Minimap
    Settings --> Player
```

**How it's organized:** The part that builds the 3D world (World Generation) is kept separate
from the part that controls the player (Player Control). This means the world-building logic and
the player movement logic can each be changed without affecting the other. Menus, Settings and
the Minimap are additional supporting features built around the core generated world.

They are connected through a single event, rather than by calling each other directly:

```csharp
// World Generation announces that the building is ready:
public static event System.Action OnStartFinished;

// Other systems (materials, lighting) listen for it:
FloorPlanGenerator.OnStartFinished += onFloorPlanGenerated;
```

## Webserver

```mermaid
graph TD
    API["API<br/>(receives the image)"]
    Analysis["Image Analysis<br/>(AI model)"]
    Result["Result Builder<br/>(creates the JSON output)"]

    API --> Analysis --> Result --> API
```

**How it's organized:** The Webserver is split into three simple steps: receiving the image,
analyzing it, and preparing the final result. This keeps the process easy to follow and easy to
maintain.

```python
@app.route('/process', methods=['POST'])
def process_image():
    data = run_processing(filepath)   # Analysis + Result Builder
    return jsonify(data), 201
```

## Frontend

```mermaid
graph LR
    Page["Web Page"]
    Upload["Upload Handling"]
    Display["Result Display"]

    Page --> Upload --> Display
```

**How it's organized:** The web page is kept simple, with one part handling the file upload and
another part displaying the results returned by the Webserver.

```javascript
const fd = new FormData();
fd.append('file', stagedFile);
const res = await fetch('/process', { method: 'POST', body: fd });
```

## How the Components Connect

The three components do not share code directly. Instead, they are connected through one shared
data format: the floorplan JSON produced by the Webserver and used by the Unity Project. This
keeps each component independent and easy to work on separately.
