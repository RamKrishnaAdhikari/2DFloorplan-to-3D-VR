# Setup & Installation Guide

This guide gets the project running quickly, for a demo or evaluation. If you are joining the
project as a developer, use [../development/setup.md](../development/setup.md) instead — it
covers the full environment setup, branch checkout, and verification steps.

## Try the Live Demo

The Backend and Frontend are also hosted at
[http://141.100.233.185/](http://141.100.233.185/) — open it in a browser to upload a floorplan
image and see the analysis result, with no installation needed.

This live demo only covers the web upload and analysis step. To explore the generated 3D/VR
building, the Unity Project still needs to be run locally (see below). If the demo is
unavailable, follow the local setup below to run the Backend and Frontend yourself.

## Prerequisites

| Component | Requirement |
|---|---|
| Backend | Docker **or** Python 3.12 |
| Frontend | Any modern web browser (served automatically by the Backend) |
| Unity Project | Unity Hub with Editor version `6000.3.14f1` |
| VR (optional) | An OpenXR-compatible VR headset |

## 1. Run the Backend (also serves the Frontend)

The quickest path is Docker, which downloads the required AI model weights automatically:

```bash
cd Webserver
docker build -t floorplan-backend .
docker run -p 5000:5000 floorplan-backend
```

Once running, open `http://localhost:5000` in a browser to use the Frontend and upload a
floorplan image.

*(To run the Backend without Docker, see the Python setup steps in
[../development/setup.md](../development/setup.md).)*

## 2. Open the Unity Project

1. Install **Unity Hub** and Editor version **6000.3.14f1** (must match the project's version).
2. In Unity Hub, choose **Add project** and select the `Unity Project` folder (from the
   `Unity-Project` branch).
3. Press **Play** in the Editor — it starts on the File Picker scene.

For VR testing, standalone builds, and platform-specific details, see
[../development/build.md](../development/build.md).

## Project Structure

| Folder | Contents |
|---|---|
| `Webserver/` | Backend (Flask API) and Frontend (static web page) |
| `Unity Project/` | Unity application (scenes, scripts, settings) |
| `docs/` | Project documentation |

## Quick Check

Once the Backend is running, a quick end-to-end check is:

```bash
curl -X POST -F "file=@sample_floorplan.png" http://localhost:5000/process
```

A successful response returns HTTP `201` with a JSON body describing the detected floorplan
(see [api-reference.md](api-reference.md) for details).

## Related Documentation

- [../development/setup.md](../development/setup.md) — full developer environment setup
- [user-guide.md](user-guide.md) — how to use the application once it's running
- [api-reference.md](api-reference.md) — the Backend's API contract
