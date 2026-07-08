# Git Workflow

This document describes how work is organized in this project's Git history, and the
conventions to follow when contributing.

## Branch Overview

| Docs refer to it as | Actual branch name | Contains |
|---|---|---|
| `main` | `main` | Final/combined project state and documentation |
| `frontend` | `landing-page` | The web upload page (served by the Backend) |
| `webserver` | `Webserver` | The Backend API and floorplan analysis pipeline |
| `unity-project` | `Unity-Project` | The Unity VR/desktop application |

Each component has its own long-lived branch. This keeps the very different toolchains (Unity
Editor, Python/Docker, plain web files) from interfering with each other, and lets each part be
developed independently.

```mermaid
graph TD
    Webserver["Webserver<br/>(backend)"] --> main
    landingpage["landing-page<br/>(frontend)"] --> main
    Unity["Unity-Project<br/>(Unity app)"] --> main
    main["main<br/>(final/combined state)"]
```

## How Branches Are Used

Work happens directly on the relevant component branch (`Webserver`, `landing-page`, or
`Unity-Project`). Changes are brought together with merge commits when needed, for example:

```
Merge branch 'Webserver' into landing-page
Merge branch 'Unity-Project' of ... into Unity-Project
```

`main` is updated periodically by merging in the current state of the component branches and
documentation work (e.g. `Merge branch 'Documentation' into 'main'`), producing a combined
snapshot of the whole project.

## Commit Message Style

Commits generally follow a `<type>: <description>` pattern, using types such as `feat:`, `fix:`,
and `chore:`, for example:

```
feat: implemented roof and updated examples for single room
fix: doors open correctly based on wall orientation
chore: remove Unity auto-generated recovery scene files
```

Use whichever type best describes the change (`feat:` for new functionality, `fix:` for bug
fixes, `chore:` for maintenance work), and keep the description short and specific.

## Issue References

When a commit addresses a specific tracked issue, referencing its number is helpful for tracing
the change back to its context, for example:

```
feat: implement Example Floorplan buttons (#18)
```

## Working with Feature Branches (Recommended for New Work)

For larger or multi-step changes, creating a short-lived branch off the relevant component
branch keeps work isolated until it's ready:

```bash
git checkout Webserver
git pull
git checkout -b feature/12-improve-room-detection
```

Naming convention: `feature/<issue-number>-short-description` (or `fix/<issue-number>-...` for
bug fixes). Open a merge request into the component branch it was created from, and request a
review before merging. This is a good default for anything more than a small, self-contained
change.

## Related Documentation

- [../architecture/branch-overview.md](../architecture/branch-overview.md) — why the project is
  split across these branches
- [coding-guidelines.md](coding-guidelines.md) — coding and folder conventions
- [onboarding.md](onboarding.md) — how this workflow fits into a new developer's first task
