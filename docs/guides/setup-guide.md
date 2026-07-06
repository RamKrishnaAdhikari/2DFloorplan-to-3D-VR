# Setup & Installation Guide

This guide explains how to get all three parts of the project (Backend, Frontend, Unity Project)
running locally.

## Prerequisites

| Component | Requirement |
|---|---|
| Backend | Docker **or** Python 3.12 |
| Frontend | Any modern web browser (served automatically by the Backend) |
| Unity Project | Unity Hub with Editor version `6000.3.14f1` |
| VR (optional) | An OpenXR-compatible VR headset |

## 1. Backend (`webserver`)

The backend is a Flask application. It can be run either with Docker (recommended) or directly
with Python.

### Option A — Docker

```bash
cd Webserver
docker build -t floorplan-backend .
docker run -p 5000:5000 floorplan-backend
```

The Docker build automatically downloads the required AI model weights, so no manual model setup
is needed.

### Option B — Local Python

```bash
cd Webserver
pip install -r requirements.txt
flask --app main run --debug --port 5000
```

For a production-style run, the project uses `gunicorn` instead of the built-in Flask server:

```bash
gunicorn -c gunicorn.conf.py main:app
```

The relevant part of `gunicorn.conf.py`:

```python
bind = "0.0.0.0:5000"
workers = 1
timeout = 120
```

Once running, the backend is available at `http://localhost:5000`.

## 2. Frontend

The frontend requires no separate installation or build step — it is a set of static files
(`index.html`, `styles.css`, and two small JavaScript files) served directly by the Flask
backend.

Once the backend is running, simply open:

```
http://localhost:5000
```

in a browser.

## 3. Unity Project

1. Install **Unity Hub** if not already installed.
2. In Unity Hub, install Editor version **6000.3.14f1** (must match the project's version).
3. In Unity Hub, choose **Add project** and select the `Unity Project` folder.
4. Open the project.
5. If you plan to test VR, make sure the **OpenXR** plugin is enabled under
   `Project Settings > XR Plug-in Management`.
6. Press **Play** in the Editor to run the application, starting from the File Picker scene.

To create a standalone build instead of running in the Editor, use
`File > Build Settings`. The three scenes are already configured in the correct order:

1. `FilePickerScene`
2. `MainScene`
3. `MainVRScene`

## Project Structure

| Folder | Contents |
|---|---|
| `Webserver/` | Backend (Flask API) and Frontend (static web page) |
| `Unity Project/` | Unity application (scenes, scripts, settings) |
| `docs/` | Project documentation |

## Quick Check

Once both parts are running, a quick end-to-end check is:

```bash
curl -X POST -F "file=@sample_floorplan.png" http://localhost:5000/process
```

A successful response returns HTTP `201` with a JSON body describing the detected floorplan
(see [api-reference.md](api-reference.md) for details).
