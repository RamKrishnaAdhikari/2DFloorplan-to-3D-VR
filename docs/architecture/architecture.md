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
    A["Frontend<br/>(Web Upload Page)"] --> B["Webserver<br/>(Backend API)"]
    B --> A
    A -.-> C["Unity Project<br/>(VR / 3D Viewer)"]
```

| Component | Responsibility |
|---|---|
| **Frontend** | Simple web page where a user uploads a floorplan image |
| **Webserver** | Backend API that analyzes the image and returns the floorplan data |
| **Unity Project** | Builds the 3D/VR walkthrough from that data |

## Why the Project Is Split This Way

Each part uses a different technology (web page, backend service, game engine), so they are
built and maintained separately. This keeps the project organized and lets each part be worked
on independently.

- The **Webserver** is responsible for understanding the floorplan image (AI/analysis).
- The **Frontend** provides a simple way to test and use the Webserver.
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

### Shared Data Format

The JSON produced by the Webserver and read by the Unity Project has a simple, consistent shape:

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

## Documentation Overview

- [system-overview.md](system-overview.md) — what each part of the system does
- [branch-overview.md](branch-overview.md) — how the project is organized in Git
- [module-dependencies.md](module-dependencies.md) — how the internal parts relate to each other
- [data-flow.md](data-flow.md) — how data moves through the system, step by step

Detailed component documentation for each part of the system:

- [../components/unity.md](../components/unity.md) — Unity project components
- [../components/frontend.md](../components/frontend.md) — Frontend components
- [../components/backend.md](../components/backend.md) — Backend components

Guides for running, using, and evaluating the project:

- [../guides/user-guide.md](../guides/user-guide.md) — how to use the application
- [../guides/setup-guide.md](../guides/setup-guide.md) — how to install and run each component
- [../guides/test-report.md](../guides/test-report.md) — what has been tested and how
- [../guides/limitations.md](../guides/limitations.md) — known limitations and future work
- [../guides/api-reference.md](../guides/api-reference.md) — backend API reference

Documentation for developers working on the project:

- [../development/onboarding.md](../development/onboarding.md) — start here as a new developer
- [../development/setup.md](../development/setup.md) — required software and environment setup
- [../development/build.md](../development/build.md) — running and building each component
- [../development/git-workflow.md](../development/git-workflow.md) — branch strategy and issue
  board workflow
- [../development/coding-guidelines.md](../development/coding-guidelines.md) — conventions, best
  practices, and common mistakes
