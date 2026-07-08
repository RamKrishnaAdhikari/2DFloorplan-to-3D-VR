# Running & Building

This document covers how to run each component during development, and how to build it for a
more production-like setup.

## Running the Backend

**Development mode** (auto-reloads on code changes, shows detailed errors):

```bash
cd Webserver
flask --app main run --debug --port 5000
```

**Production-style mode** (matches how it runs in Docker):

```bash
gunicorn -c gunicorn.conf.py main:app
```

`gunicorn.conf.py`:

```python
bind = "0.0.0.0:5000"
workers = 1
timeout = 120
```

**Docker build & run** (closest to the real deployment):

```bash
cd Webserver
docker build -t floorplan-backend .
docker run -p 5000:5000 floorplan-backend
```

The Docker build installs dependencies from `requirements.txt` and downloads the model weights
automatically — this is the easiest way to get a fully working Backend without manual setup.

## Running the Frontend

There is nothing to build. The Frontend is a set of static files in `Webserver/static/` served
directly by Flask. Start the Backend, then open `http://localhost:5000` in a browser. Changes to
`index.html`, `styles.css`, `app.input.js` or `app.upload.js` are visible after a page refresh —
no compile or bundle step is involved.

## Running the Unity Project

**In the Editor (recommended for development):**

1. Open the `Unity Project` folder in the Unity Editor.
2. Open `Assets/Scenes/FilePickerScene.unity` (or just press Play — it is first in the build
   order).
3. Press **Play**.

**Creating a Build:**

1. Go to `File > Build Settings`.
2. Confirm the three scenes are listed in this order (already configured):
   1. `FilePickerScene`
   2. `MainScene`
   3. `MainVRScene`
3. Select the target platform (Desktop for normal testing, or the platform matching your VR
   headset for VR testing).
4. For debugging a build, check **Development Build** and **Script Debugging** before building —
   this allows attaching a debugger and shows `Debug.Log` output in a log file.
5. Click **Build** (or **Build and Run**).

## Quick End-to-End Check

Once the Backend is running, this single command exercises the full analysis pipeline without
needing the browser:

```bash
curl -X POST -F "file=@sample_floorplan.png" http://localhost:5000/process
```

A `201` response with `items`/`rooms` JSON confirms the Backend is working; that same JSON file
can then be loaded into the Unity Project's File Picker screen to confirm the full pipeline.

## Summary

| Component | Development Run | Production-style Run |
|---|---|---|
| Backend | `flask --app main run --debug` | `gunicorn -c gunicorn.conf.py main:app` (or Docker) |
| Frontend | Open `http://localhost:5000` | Same — served by the Backend, no separate build |
| Unity Project | Press Play in the Editor | `File > Build Settings > Build` |

## Related Documentation

- [setup.md](setup.md) — installing the required tools before following this guide
- [git-workflow.md](git-workflow.md) — which branch to check out for each component
- [../guides/api-reference.md](../guides/api-reference.md) — verifying the Backend with the
  `curl` check above
