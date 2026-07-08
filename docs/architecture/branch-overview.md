# Branch Overview

This document describes how the project is organized in Git, reflecting the final, relevant
project structure. For readability, branches are referred to below by the role they play
(**Frontend**, **Backend**, **Unity Project**); the actual Git branch names are listed in the
table.

```mermaid
graph TD
    main["main<br/>(final submission branch)"]
    main --> frontend["Frontend<br/>(Web UI)"]
    main --> webserver["Backend<br/>(API)"]
    main --> unity["Unity Project<br/>(VR / Unity application)"]
```

## Branch Responsibilities

| Role | Actual Branch Name | Purpose |
|---|---|---|
| Combined project | `main` | The final, combined branch used for submission. Contains the project documentation and overall structure. |
| Frontend | `landing-page` | Contains the web upload page used to test and interact with the Backend. |
| Backend | `Webserver` | Contains the backend API responsible for analyzing floorplan images. |
| Unity Project | `Unity-Project` | Contains the Unity application that turns floorplan data into a 3D/VR experience. |

## Why the Project Is Organized This Way

Each branch represents one clear part of the system, matching the three main components
described in [system-overview.md](system-overview.md). Keeping them separate makes it easier for
different parts of the project to be developed and reviewed on their own, before being brought
together in the final `main` branch for submission.

## Related Documentation

- [system-overview.md](system-overview.md) — what each of these components does
- [../development/git-workflow.md](../development/git-workflow.md) — day-to-day branching,
  commit, and merge request workflow for developers
- [../components/](../components/) — internal structure of each component
