# Data Flow

This document shows, in simple steps, how data moves through the system — from uploading a
floorplan image to exploring it in 3D or VR.

## Step-by-Step Overview

```mermaid
flowchart TD
    A["User uploads a floorplan image"] --> B["Frontend sends the image to the Backend"]
    B --> C["Backend analyzes the image<br/>(detects rooms, walls, doors, windows)"]
    C --> D["Backend returns the result as JSON data"]
    D --> E["Frontend shows a summary and lets the user save the JSON"]
    E --> F["User loads the JSON file into the Unity Project"]
    F --> G["Unity Project generates the 3D building"]
    G --> H["User explores the building on screen or in VR"]
```

## What Happens at Each Step

1. **Upload:** The user selects a floorplan image on the web page.
2. **Analysis:** The Backend processes the image and identifies the rooms, walls, doors and
   windows.
3. **Result:** The Backend returns this information in a simple, structured format (JSON), for
   example:

   ```json
   {
     "items": [{ "type": "wall", "minX": 196, "minY": 72, "maxX": 435, "maxY": 86 }],
     "rooms": [{ "room_type": "room", "minX": 203, "minY": 79, "maxX": 432, "maxY": 472 }]
   }
   ```

4. **Review:** The Frontend shows a short summary of the results and allows the file to be saved.
5. **Import:** The saved file is loaded into the Unity Project.
6. **Generation:** The Unity Project reads this same JSON and automatically builds the 3D version
   of the floorplan.
7. **Exploration:** The user can walk through the generated building, either normally or in VR.

## Why This Flow Makes Sense

Splitting the process into these clear steps keeps each part of the system simple and focused:
the Backend only deals with analyzing images, the Frontend only deals with showing results, and
the Unity Project only deals with building and displaying the 3D experience. This makes the
overall system easier to understand, present, and maintain.

## Related Documentation

- [system-overview.md](system-overview.md) — what each component does
- [module-dependencies.md](module-dependencies.md) — internal structure of each component
- [../guides/api-reference.md](../guides/api-reference.md) — the exact request/response contract
  behind steps 1–3
- [../guides/user-guide.md](../guides/user-guide.md) — the same flow from a user's perspective
