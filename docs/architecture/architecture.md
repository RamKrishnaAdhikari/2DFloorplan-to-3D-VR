# Architecture Overview — Floorplan3D

## What the Project Does

Floorplan3D turns a simple 2D floorplan image into a 3D space that can be explored on a desktop
computer or in virtual reality (VR). A user uploads a floorplan image, the system detects the
rooms, walls, doors and windows, and the result is used to automatically build a walkable 3D
version of that floorplan in Unity.

## The Three Main Parts

The project consists of three main components, each responsible for one clear task:

```mermaid
graph LR
    A["Frontend<br/>(Web Upload Page)"] --> B["Backend<br/>(API)"]
    B --> A
    A -.-> C["Unity Project<br/>(VR / 3D Viewer)"]
```

| Component | Responsibility |
|---|---|
| **Frontend** | Simple web page where a user uploads a floorplan image |
| **Backend** | API that analyzes the image and returns the floorplan data |
| **Unity Project** | Builds the 3D/VR walkthrough from that data |

Each component lives on its own Git branch — see [branch-overview.md](branch-overview.md) for
the exact branch names.

## Why the Project Is Split This Way

Each part uses a different technology (web page, backend service, game engine), so they are
built and maintained separately. This keeps the project organized and lets each part be worked
on independently.

- The **Backend** is responsible for understanding the floorplan image (AI/analysis).
- The **Frontend** provides a simple way to test and use the Backend.
- The **Unity Project** turns the analyzed floorplan into an experience the user can walk
  through, either on a screen or in VR.

## Key Design Decisions

- **JSON as the shared format:** All floorplan data is exchanged as JSON, since it is simple,
  readable and easy for both the backend and Unity to use.
- **No database:** The system does not store data permanently. Each floorplan is processed
  independently, which keeps the system simple.
- **Unity for VR:** Unity was chosen because it supports VR properly and the team already had
  experience with it. A browser-based 3D viewer was considered but not used, since it could not
  support VR as well as Unity.

The full reasoning behind these decisions is recorded in the project's
[Architecture Decision Records](../adr/README.md).

### Shared Data Format

The JSON produced by the Backend and read by the Unity Project has a simple, consistent shape:

```json
{
  "items": [
    { "type": "wall", "subtype": "exterior", "minX": 196, "minY": 72, "maxX": 435, "maxY": 86 }
  ],
  "rooms": [
    { "room_type": "room", "minX": 203, "minY": 79, "maxX": 432, "maxY": 472 }
  ]
}
```

This one shared format is what allows the three components to work together without depending on
each other's internal code.

## More Architecture Documentation

- [system-overview.md](system-overview.md) — what each part of the system does
- [branch-overview.md](branch-overview.md) — how the project is organized in Git
- [module-dependencies.md](module-dependencies.md) — how the internal parts relate to each other
- [data-flow.md](data-flow.md) — how data moves through the system, step by step

For component documentation, user/developer guides, and the full project documentation index,
see the [project README](../../README.md#documentation).
