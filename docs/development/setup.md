# Developer Setup

This guide covers everything needed to get all three parts of the project — Backend, Frontend,
and Unity Project — running on a development machine.

## Required Software

| Tool | Version | Used For |
|---|---|---|
| Git | any recent version | Cloning the repository, branching |
| Git LFS | any recent version | Large binary assets used by the Unity project (`.png`, `.fbx`, `.wav`, etc. — see `Unity Project/.gitattributes`) |
| Unity Hub + Unity Editor | `6000.3.14f1` | Running/building the Unity Project |
| Python | `3.12` | Running the Backend |
| Docker (optional) | any recent version | Running the Backend the same way it runs in production |
| A modern web browser | — | Using the Frontend |

**Node.js / npm is not required.** The Frontend has no build step, bundler, or package manager —
it is plain HTML, CSS and JavaScript served directly by the Backend.

**.NET SDK:** No separate .NET SDK installation is required. The Unity Editor manages its own C#
toolchain. The project targets `.NET Standard 2.1` for scripting (see
`ProjectSettings/ProjectSettings.asset`, `apiCompatibilityLevel`), which is handled automatically
by the Unity Editor install.

## 1. Clone the Repository

```bash
git lfs install
git clone https://code.fbi.h-da.de/maximilian.kusterer/projekt-systementwicklung-grundriss.git
cd projekt-systementwicklung-grundriss
```

Running `git lfs install` once per machine ensures large Unity assets are downloaded correctly
instead of being checked out as placeholder pointer files.

Each part of the project lives on its own branch. See [git-workflow.md](git-workflow.md) for the
full branch layout. To get the Backend and Frontend code (not included on `main`):

```bash
git fetch origin
git checkout Webserver      # backend
git checkout landing-page   # frontend (served by the backend)
git checkout Unity-Project  # Unity VR/desktop app
```

## 2. Backend Setup

```bash
cd Webserver
pip install -r requirements.txt
```

The model weights used for floorplan analysis are not stored in the repository. When running via
Docker, they are downloaded automatically during the image build. When running locally without
Docker, they must be placed at `models/weights.pkl` before starting the server (see
[build.md](build.md) for how this is done in the Docker image, which can be used as a reference).

Start the development server:

```bash
flask --app main run --debug --port 5000
```

> **Note:** `main.py` does not call `app.run()` directly, so running `python main.py` will not
> start a server — use the `flask run` command shown above, or `gunicorn` for a production-style
> run (see [build.md](build.md)).

## 3. Frontend Setup

No installation needed. Once the Backend is running, the Frontend is served automatically at:

```
http://localhost:5000
```

To work on the Frontend, edit the files directly and refresh the browser:

```
Webserver/static/index.html
Webserver/static/styles.css
Webserver/static/app.input.js
Webserver/static/app.upload.js
```

## 4. Unity Project Setup

1. Install **Unity Hub**.
2. In Unity Hub, install Editor version **6000.3.14f1** — this must match
   `ProjectSettings/ProjectVersion.txt` exactly, or the project may prompt to upgrade (avoid
   upgrading unless it's an intentional, team-wide decision).
3. In Unity Hub, choose **Add project** and select the `Unity Project` folder.
4. Open the project. Unity will import all assets on first open — this can take several minutes.
5. If you plan to test VR features, install the **OpenXR** plugin under
   `Project Settings > XR Plug-in Management`, and enable it for your platform.

## Verifying the Setup

| Check | Expected Result |
|---|---|
| `flask --app main run --debug` starts without errors | Backend is reachable at `http://localhost:5000` |
| Uploading a sample floorplan image on the Frontend returns a result | Backend and Frontend are correctly connected |
| Opening `Unity Project` in the Editor shows no compile errors in the Console | Unity Project is set up correctly |
| Pressing Play starts on the File Picker scene | Unity build order and scenes are intact |

Next steps: [build.md](build.md) for running/building each component, and
[onboarding.md](onboarding.md) for a guided first week.
