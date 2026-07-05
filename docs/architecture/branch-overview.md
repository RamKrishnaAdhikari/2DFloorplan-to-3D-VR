# Branch Overview

This document describes how the project is organized in Git, reflecting the final, relevant
project structure.

```mermaid
graph TD
    main["main<br/>(final submission branch)"]
    main --> frontend["frontend<br/>(Web UI)"]
    main --> webserver["webserver<br/>(Backend API)"]
    main --> unity["unity-project<br/>(VR / Unity application)"]
```

## Branch Responsibilities

| Branch | Purpose |
|---|---|
| **main** | The final, combined branch used for submission. Contains the project documentation and overall structure. |
| **frontend** | Contains the web upload page used to test and interact with the backend. |
| **webserver** | Contains the backend API responsible for analyzing floorplan images. |
| **unity-project** | Contains the Unity application that turns floorplan data into a 3D/VR experience. |

## Why the Project Is Organized This Way

Each branch represents one clear part of the system, matching the three main components
described in [system-overview.md](system-overview.md). Keeping them separate makes it easier for
different parts of the project to be developed and reviewed on their own, before being brought
together in the final **main** branch for submission.
