# Coding Guidelines

This document describes coding and folder conventions for each part of the project, how to add
new features without breaking existing structure, and common mistakes to avoid.

## Folder Conventions

### Unity Project (`Unity Project/Assets/Scripts/`)

Scripts are grouped by feature area, not by type:

```
Scripts/
├── Core/               # floorplan generation, doors, materials, lamps, game mode
├── FPV/                # desktop player movement & camera
├── UI/                 # file picker & menu screens
├── Settings Module/    # settings menu & player preferences
├── MiniMap/            # minimap system
├── Tool tip/            # on-screen control hints
└── MainMenuCourasal/    # menu background carousel
```

**Rule:** `Core` and `FPV` must never directly reference each other. `Core` only exposes
information through GameObject tags (`wall`, `door`, `window`, `roof`, `floor`) and a single
event (`OnStartFinished`); `FPV` only reacts to those. This lets the two areas be changed
independently without merge conflicts. Follow the same pattern when adding a new feature area:
depend on tags/events, not on other module's internals.

### Backend (`Webserver/`)

```
Webserver/
├── main.py                    # Flask app & routes only
├── process_floorplan.py       # orchestrates the analysis pipeline
├── image_preprocessing.py     # image cleanup before analysis
└── floortrans/                # the AI model package (vendored, keep self-contained)
```

**Rule:** Keep `main.py` limited to request/response handling (routes, validation, error
formatting). Processing logic belongs in `process_floorplan.py` or `floortrans/`, not in the
route function itself.

### Frontend (`Webserver/static/`)

```
static/
├── index.html       # structure
├── styles.css       # appearance
├── app.input.js     # file selection & validation
└── app.upload.js    # backend requests & result display
```

**Rule:** Keep input/validation logic (`app.input.js`) and network/display logic
(`app.upload.js`) in separate files, connected only through `window.stageFile(file)`.

## Coding Conventions

### C# (Unity)

- Classes and public methods: `PascalCase` (e.g. `FloorPlanGenerator`, `ToggleDoor()`).
- Private fields and Inspector-exposed variables: `camelCase` (e.g. `wallHeight`, `jsonFile`).
- Prefer reacting to the existing `OnStartFinished` event over adding new direct references to
  `FloorPlanGenerator`:

  ```csharp
  void OnEnable()  => FloorPlanGenerator.OnStartFinished += OnFloorPlanGenerated;
  void OnDisable() => FloorPlanGenerator.OnStartFinished -= OnFloorPlanGenerated;
  ```

### Python (Backend)

- Follow standard PEP 8 formatting (4-space indents, `snake_case` functions/variables).
- New dependencies must be added to `requirements.txt`.
- Keep the `floortrans` package as a self-contained unit — treat it as vendored model code, and
  avoid mixing route-handling logic into it.

### JavaScript (Frontend)

- No framework or build tooling is used — keep additions as plain JavaScript.
- Match the existing style: small, single-purpose functions, comments only where the "why" isn't
  obvious.

## How to Add a New Feature

**Unity:**
1. Add your script to the matching subfolder under `Scripts/` (create a new subfolder if it's a
   genuinely new feature area).
2. If your feature depends on the generated building, subscribe to
   `FloorPlanGenerator.OnStartFinished` rather than calling into `FloorPlanGenerator` directly.
3. Test in the Editor using both the File Picker's Example floorplans and a real exported JSON
   file before building.

**Backend:**
1. Add a new route in `main.py` if a new endpoint is needed, keeping it thin.
2. Put the actual logic in `process_floorplan.py` (or a new module, for larger features).
3. Update `requirements.txt` if new libraries are needed, and re-test the Docker build.

**Frontend:**
1. Add markup to `index.html` and styling to `styles.css`.
2. Add behavior to `app.input.js` (input/validation) or `app.upload.js` (backend communication),
   matching the existing split.

## Debugging

| Component | How to debug |
|---|---|
| Unity | Use `Debug.Log(...)` and the Editor Console; attach a debugger (Rider/Visual Studio) to the Editor for breakpoints |
| Backend | Run with `flask --app main run --debug` for detailed error pages and auto-reload; use `print(...)` or Python's `logging` module for tracing |
| Frontend | Use the browser's Developer Tools — Console tab for errors, Network tab for inspecting the request/response to `/process` |

## Testing

There is currently no automated test suite for any component (see
[../guides/test-report.md](../guides/test-report.md)). Until one exists:

- Manually verify changes using the checks listed in the Test & Quality Report before merging.
- When adding a significant feature, consider adding a small automated test alongside it (for
  example, a `pytest` test for a new backend route, or a Unity Play Mode test for new generation
  logic) rather than waiting for a separate testing effort.

## Best Practices

- Keep the JSON schema (`items` / `rooms`) unchanged unless both the Backend and Unity Project
  are updated together — it is the contract between them.
- Use Git LFS for any new binary asset added to the Unity Project (models, textures, audio).
- When opening a merge request, keep it small and focused on one issue.
- Prefer the existing decoupling patterns (tags, events, module boundaries) over adding direct
  references between unrelated parts of the code.

## Common Mistakes

- **Running `python main.py` expecting a server to start** — it won't, since the file has no
  `app.run()` call. Use `flask run` or `gunicorn` instead (see [build.md](build.md)).
- **Changing the JSON schema on only one side** — this silently breaks the other component,
  since there is no automated contract test between them yet.
- **Adding a new binary asset to Unity without Git LFS tracking** — bloats the repository history.
- **Referencing `Core` from `FPV` (or vice versa)** — breaks the module independence the project
  relies on for parallel development.
- **Using the Flask development server in a deployed setting** — always use `gunicorn` (or
  Docker) outside of local development.
- **Skipping a feature branch for a large change** — fine for small, self-contained edits, but
  larger changes are easier to review and roll back when isolated on their own branch (see
  [git-workflow.md](git-workflow.md)).

## Related Documentation

- [../architecture/module-dependencies.md](../architecture/module-dependencies.md) — the module
  boundaries these conventions protect
- [git-workflow.md](git-workflow.md) — branch naming and commit message conventions
- [onboarding.md](onboarding.md) — how these guidelines fit into a new developer's first task
