# Floorplan3D — Floor Plan to VR

Turn a 2D floorplan image into an explorable 3D space, on desktop or in VR.

![Unity](https://img.shields.io/badge/Unity-6000.3.14f1-000000?logo=unity&logoColor=white)
![Python](https://img.shields.io/badge/Python-3.12-3776AB?logo=python&logoColor=white)
![Flask](https://img.shields.io/badge/Flask-REST%20API-000000?logo=flask&logoColor=white)
![Status](https://img.shields.io/badge/status-active%20development-brightgreen)

---

## Project Preview

*Screenshots and a demo recording are not yet included in this repository.*

---

## Project Status

🟢 **Functional prototype — active development.**
Developed as a university software engineering project (Systementwicklung) at Hochschule
Darmstadt (h-da). The core pipeline (image → analysis → JSON → 3D/VR) is working end to end.

---

## Overview

Reading and mentally visualizing a 2D floorplan takes effort, and traditional floorplans give no
sense of scale or spatial layout. Floorplan3D addresses this by automatically converting a
floorplan image into a 3D space that can be walked through — turning a static drawing into an
experience.

A user uploads a floorplan image, an AI model detects its structure (rooms, walls, doors,
windows), and a Unity application uses that data to generate a 3D building the user can explore
on a screen or with a VR headset.

---

## Features

- Upload a floorplan image through a web interface
- AI-based detection of rooms, walls, doors, and windows
- Structured JSON export of the detected floorplan
- Automatic procedural generation of a 3D building from that data
- Desktop first-person exploration
- Native VR exploration
- Interactive doors, minimap, and adjustable player settings
- Built-in example floorplans for quick testing

---

## Technology Stack

| Backend | Frontend | Unity | Development Tools |
|---|---|---|---|
| Python | HTML5 | Unity 6 (`6000.3.14f1`) | Git |
| Flask | CSS3 | Universal Render Pipeline (URP) | Git LFS |
| PyTorch | Vanilla JavaScript | XR Interaction Toolkit | Docker |
| CubiCasa5k (floorplan model) | | OpenXR | Unity Hub |
| Gunicorn + Docker | | TextMeshPro, StandaloneFileBrowser | |

---

## System Architecture

```mermaid
graph LR
    User(["User"]) --> FE["Frontend"]
    FE -->|"upload image"| BE["Backend<br/>(AI Processing)"]
    BE -->|"JSON"| FE
    FE -.->|"JSON file"| UN["Unity App<br/>(3D / VR)"]
    UN --> User
```

The three parts communicate through one shared contract: a JSON document produced by the
Backend and consumed by the Unity application. There is no database, and no user authentication
— every request is handled independently.

Full write-up: [docs/architecture/architecture.md](docs/architecture/architecture.md)

---

## Repository Structure

```
├── Webserver/          # Backend API + static frontend files
├── Unity Project/       # Unity VR/desktop application
└── docs/
    ├── adr/             # Architecture Decision Records
    ├── architecture/    # System architecture documentation
    ├── components/      # Per-component documentation (Unity, Frontend, Backend)
    ├── guides/          # User guide, setup guide, API reference, limitations
    └── development/      # Developer setup, build, git workflow, coding guidelines
```

> On this branch, `Webserver/` contains only a sample response file. The full Backend and
> Frontend source live on their own branches — see [Branch Overview](#branch-overview) below.

---

## Branch Overview

The three parts of the project are developed on separate branches, each with its own toolchain:

| Branch | Contains |
|---|---|
| `main` | Combined project state and documentation |
| `Webserver` | Backend Flask API and AI processing pipeline |
| `landing-page` | Frontend web upload page |
| `Unity-Project` | Unity VR/desktop application |

Keeping these separate lets each part be developed, tested, and reviewed independently, since a
Python/AI service, a static web page, and a Unity project have little in common at the tooling
level. Changes are periodically merged into `main` to produce one combined snapshot.

---

## Quick Start

```bash
git lfs install
git clone https://code.fbi.h-da.de/maximilian.kusterer/projekt-systementwicklung-grundriss.git
cd projekt-systementwicklung-grundriss

git checkout Webserver
cd Webserver
pip install -r requirements.txt
flask --app main run --debug --port 5000
```

Open `http://localhost:5000` to upload a floorplan. To explore the result, open the `Unity
Project` folder (from the `Unity-Project` branch) in Unity `6000.3.14f1`.

Full setup and build instructions: [docs/development/setup.md](docs/development/setup.md)

---

## Documentation

| Topic | Document |
|---|---|
| Architecture | [docs/architecture/architecture.md](docs/architecture/architecture.md) |
| Architecture Decision Records | [docs/adr/README.md](docs/adr/README.md) |
| Developer Guide | [docs/development/onboarding.md](docs/development/onboarding.md) |
| User Guide | [docs/guides/user-guide.md](docs/guides/user-guide.md) |
| API Reference | [docs/guides/api-reference.md](docs/guides/api-reference.md) |
| Build Guide | [docs/development/build.md](docs/development/build.md) |
| Git Workflow | [docs/development/git-workflow.md](docs/development/git-workflow.md) |
| Coding Guidelines | [docs/development/coding-guidelines.md](docs/development/coding-guidelines.md) |
| Known Limitations & Future Work | [docs/guides/limitations.md](docs/guides/limitations.md) |

---

## Workflow

1. The user uploads a floorplan image through the web page.
2. The Backend analyzes it and detects rooms, walls, doors, and windows.
3. The Backend returns the result as JSON.
4. The JSON is loaded into Unity, which generates and displays the 3D/VR building.

---

## Current Limitations

- **Manual hand-off:** the JSON result must be manually downloaded and loaded into Unity — there
  is no live connection between the web page and the Unity app.
- **Single-request processing:** the Backend processes one floorplan at a time.
- **No persistence:** uploaded images and results are not stored.
- **No authentication:** the Backend endpoint has no access control.
- **Detection accuracy** depends on the clarity and style of the input image.

Full details and planned improvements: [docs/guides/limitations.md](docs/guides/limitations.md)

---

## Contributing

This project uses feature branches per issue, tracked on a Git-hosted issue board.

- Branch naming, commit style, and merge requests: [docs/development/git-workflow.md](docs/development/git-workflow.md)
- Coding and folder conventions: [docs/development/coding-guidelines.md](docs/development/coding-guidelines.md)

---

## Acknowledgements

- [CubiCasa5k](https://github.com/CubiCasa/CubiCasa5k) — floorplan segmentation model used by the Backend
- [Unity XR Interaction Toolkit](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@latest) — VR interaction framework
- [StandaloneFileBrowser](https://github.com/gkngkc/UnityStandaloneFileBrowser) — native file dialogs used by the Unity file picker

---

## License

This project was developed as an academic project (Systementwicklung Grundriss) at Hochschule
Darmstadt (h-da). No open-source license has been specified.
