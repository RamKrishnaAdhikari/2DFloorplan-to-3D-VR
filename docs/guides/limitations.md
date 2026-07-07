# Known Limitations & Future Work

This document summarizes the current limitations of the project and suggests possible
improvements. It brings together points already noted individually in the component
documentation into a single overview.

## Summary Table

| Area | Limitation | Possible Improvement |
|---|---|---|
| Data hand-off | The floorplan result must be manually downloaded from the web page and loaded into Unity — there is no direct connection between the two | Let Unity call the backend directly, or add an automatic hand-off between the web page and the Unity app |
| Persistence | No database is used; uploaded images and results are not stored anywhere | Add optional storage for saving and revisiting past floorplans |
| Concurrency | The backend runs a single worker process, so requests are handled one at a time | Run multiple workers, or add a queue for handling several requests at once |
| Security | The backend endpoint has no authentication; anyone with network access can use it | Add basic access control (for example, an API key) before any public deployment |
| Testing | No automated tests or CI pipeline exist (see [test-report.md](test-report.md)) | Add automated tests for the backend endpoint and the Unity generation logic |
| Detection accuracy | Results depend on the clarity and style of the uploaded floorplan image; unusual layouts may be detected incorrectly | Improve or retrain the analysis model on a wider variety of floorplans |
| Room shapes | Rooms are represented as simple rectangular areas | Support more detailed, non-rectangular room shapes |
| Mode switching | Switching between desktop and VR mode reloads the whole scene | Support switching modes without a full reload |
| Settings | User settings (such as movement speed) are not saved between sessions | Save preferences so they persist after closing the application |

## Why These Limitations Exist

The project's goal was to prove that the full process — from a floorplan image to an explorable
3D/VR space — works end to end. Some design choices support this directly:

- **No database** was a deliberate decision, since every request is handled independently and
  does not need to be remembered afterward.
- **Manual file hand-off** between the web page and Unity keeps both parts simple and
  independent of each other, at the cost of one manual step for the user.

These trade-offs were reasonable for the current scope of the project, but would need to be
addressed before the system could be used as a production, multi-user service.

## Related Documentation

- [../architecture/architecture.md](../architecture/architecture.md) — the design decisions
  behind these trade-offs (no database, JSON hand-off)
- [test-report.md](test-report.md) — how the testing gap was assessed
- [../development/onboarding.md](../development/onboarding.md) — where these limitations fit into
  a new developer's first tasks
