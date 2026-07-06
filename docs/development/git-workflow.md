# Git Workflow

This project uses Git for version control and a Git-hosted **issue board** for task tracking.
This document explains the branch strategy, how branches interact, and how day-to-day work
(issues, commits, merge requests) should flow.

## Branch Overview

| Docs refer to it as | Actual branch name | Contains |
|---|---|---|
| `main` | `main` | Final/combined project state and documentation |
| `frontend` | `landing-page` | The web upload page (served by the Backend) |
| `webserver` | `Webserver` | The Backend API and floorplan analysis pipeline |
| `unity-project` | `Unity-Project` | The Unity VR/desktop application |

Each component has its own long-lived branch. This keeps the very different toolchains (Unity
Editor, Python/Docker, plain web files) from interfering with each other, and lets each part be
developed and reviewed independently.

```mermaid
graph TD
    Webserver["Webserver<br/>(backend)"] --> main
    landingpage["landing-page<br/>(frontend)"] --> main
    Unity["Unity-Project<br/>(Unity app)"] --> main
    main["main<br/>(final/combined state)"]
```

## How Branches Interact

- New work always happens on a **short-lived feature branch**, created from the relevant
  component branch — never directly on `Webserver`, `landing-page`, `Unity-Project`, or `main`.
- Once a feature branch is reviewed and merged back into its component branch, that component
  branch is periodically merged into `main` to update the combined project state.

```bash
# example: starting a new backend feature
git checkout Webserver
git pull
git checkout -b feature/12-improve-room-detection
```

Branch naming convention: `feature/<issue-number>-short-description` (or `fix/<issue-number>-...`
for bug fixes).

## Working with the Issue Board

1. Every piece of work starts as an **issue** on the board (bug, feature, task).
2. Move the issue to **In Progress** and assign yourself before starting work.
3. Create a feature branch named after the issue, as shown above.
4. Reference the issue number in commits and in the merge request description, for example:

   ```
   fix: correct door width capping (#12)
   ```

5. When the merge request is opened, move the issue to **In Review**.
6. Once merged, move the issue to **Done** and delete the feature branch.

This keeps the board and the git history in sync — anyone can trace a change back to the issue
that requested it.

## Commit Message Style

Commit messages follow a simple `<type>: <description>` format, consistent with the project's
existing history:

| Type | Used for |
|---|---|
| `feat:` | A new feature |
| `fix:` | A bug fix |
| `chore:` | Maintenance work with no feature/behavior change |
| `docs:` | Documentation-only changes |
| `refactor:` | Restructuring code without changing behavior |

Examples from the project's history:

```
feat: implemented roof and updated examples for single room
fix: doors open correctly based on wall orientation
chore: remove Unity auto-generated recovery scene files
```

## Merge Requests

- Open a merge request from your feature branch **into the component branch it was created
  from** (not directly into `main`).
- Keep merge requests focused on one issue at a time.
- Request a review before merging, even for small changes.
- Delete the feature branch after merging to keep the branch list clean.

## Keeping `main` Up to Date

Periodically (for example, before a milestone or submission), the current state of `Webserver`,
`landing-page`, and `Unity-Project` is merged into `main` to produce one combined, up-to-date
snapshot of the whole project.
