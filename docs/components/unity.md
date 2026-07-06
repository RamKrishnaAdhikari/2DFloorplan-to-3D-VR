# Unity Project — Component Documentation

This document describes the main building blocks of the Unity application: the part of the
system that turns floorplan data into a 3D space the user can walk through or explore in VR.

## 1. Scenes

The application is made up of three scenes that are shown one after another.

| Scene | Purpose |
|---|---|
| **File Picker Scene** | Lets the user choose a floorplan file to load |
| **Main Scene** | Desktop mode: walk through the generated building using mouse and keyboard |
| **Main VR Scene** | VR mode: explore the same building using a VR headset |

- **Purpose:** Separate the "choose a file" step from the "explore the building" step, and offer
  two ways to explore (desktop or VR).
- **Responsibilities:** Loading the correct scene at the right time, and passing the selected
  floorplan along so it can be used to build the 3D space.
- **Dependencies:** All three scenes rely on the same floorplan data. The two exploration scenes
  both use the same generation system to build the world.
- **Execution Flow:** File Picker Scene → Main Scene (desktop) or Main VR Scene (VR). The user
  can switch between desktop and VR mode through the settings menu.
- **Limitations:** Switching between desktop and VR mode reloads the whole scene, which takes a
  moment.
- **Possible Improvements:** Allow switching between desktop and VR without a full scene reload.

## 2. Managers

Managers are simple controllers that manage one part of the application for its whole lifetime
(for example, across scene changes).

- **Purpose:** Keep track of application-wide state, such as which mode (desktop/VR) is active,
  whether the settings menu is open, and the player's chosen settings.
- **Responsibilities:** Switching between desktop and VR mode, opening and closing the settings
  menu, and storing player preferences (such as movement speed).
- **Dependencies:** Managers are used by the gameplay systems and UI, but do not depend on how
  the 3D building itself is generated.
- **Execution Flow:** Managers are created once when the application starts and stay active as
  the user moves between scenes.
- **Limitations:** Settings are only kept for the current session and are not saved permanently.
- **Possible Improvements:** Save user preferences between sessions.

## 3. Gameplay Systems

These are the systems that create the experience of walking through a generated building.

| System | Purpose |
|---|---|
| **Floorplan Generation** | Builds the rooms, walls, doors and windows from the floorplan data |
| **Player Movement** | Lets the user walk around and look around in desktop mode |
| **Door Interaction** | Lets the user open and close doors while exploring |
| **Lighting** | Adds a lamp to each room after the building is generated |
| **Minimap** | Shows a simple top-down view of the building while exploring |

- **Purpose:** Turn floorplan data into an explorable space, and make that space feel like a real
  building.
- **Responsibilities:** Generating the building, controlling the player, handling door
  interactions, and giving the player an overview of the building through the minimap.
- **Dependencies:** Player Movement, Door Interaction and the Minimap all depend on the building
  already being generated.
- **Execution Flow:** The floorplan is loaded → the building is generated → lighting is added →
  the player can then move around, open doors, and use the minimap.
- **Limitations:** The generated building is based on simple room shapes; more complex or unusual
  floorplans may not be represented perfectly.
- **Possible Improvements:** Support more detailed room shapes and additional furniture types.

## 4. Prefabs

Prefabs are ready-made objects that can be reused in the scene.

- **Purpose:** Provide reusable visual elements that do not need to be generated from scratch.
- **Responsibilities:** Lamp prefabs are placed in each room after generation. A simple UI slider
  prefab is used in the settings menu.
- **Dependencies:** Lamp prefabs depend on the Lighting system to know where to be placed.
- **Execution Flow:** A lamp prefab is placed into each generated room once the building is
  ready.
- **Limitations:** Walls, doors, windows and floors are not prefabs — they are built directly
  from the floorplan data, so there is less reusable, hand-designed content in the project.
- **Possible Improvements:** Add more prefab variety for furniture and decorations.

## 5. Scriptable Objects

This project does not currently use Scriptable Objects. Settings and shared data are instead
handled through simple manager scripts.

- **Purpose:** Not applicable.
- **Responsibilities:** Not applicable.
- **Dependencies:** Not applicable.
- **Execution Flow:** Not applicable.
- **Limitations:** Shared settings are harder to reuse or edit outside of code compared to
  Scriptable Objects.
- **Possible Improvements:** Introduce Scriptable Objects for settings such as materials, colors
  or room types, to make them easier to adjust without changing code.

## 6. UI

- **Purpose:** Let the user select a floorplan file, adjust settings, and understand the
  controls while exploring.
- **Responsibilities:** The File Picker screen, the Settings menu (movement settings, switching
  to VR), the on-screen control hints, and the minimap display.
- **Dependencies:** The UI depends on the Managers (for settings and mode switching) and on the
  Gameplay Systems (for the minimap).
- **Execution Flow:** The user interacts with the File Picker UI first, then with in-game menus
  and the minimap while exploring.
- **Limitations:** The UI is functional but simple, with no advanced customization options.
- **Possible Improvements:** Add a more polished visual style and more customization options for
  the user.

## 7. Important Scripts

A short summary of the key scripts and what each one is responsible for:

| Script | Purpose |
|---|---|
| Floorplan Generator | Builds the 3D rooms, walls, doors and windows from the floorplan data |
| Game Mode Manager | Switches the application between desktop and VR mode |
| Door Controller / Door Trigger | Lets the player open and close doors |
| Player Controller | Handles player movement and looking around in desktop mode |
| Minimap System | Displays a top-down map of the building |
| Settings UI | Manages the settings menu |
| File Picker | Lets the user choose a floorplan file to load |
| Material Manager | Applies visual materials to the generated building |
| Lamp Placement | Adds lighting fixtures to each room |
| Controls HUD | Shows on-screen control instructions |

The Floorplan Generator reads the floorplan data using a simple data model that mirrors the
JSON produced by the backend:

```csharp
[System.Serializable]
public class FloorplanItem
{
    public string type;      // "wall", "door", "window", "fixed_furniture"
    public string subtype;
    public int minX, maxX, minY, maxY;
}
```

## 8. Event Flow

```mermaid
flowchart TD
    A["User selects a floorplan file"] --> B["Building is generated"]
    B --> C["Materials and lighting are applied"]
    C --> D["Player can move, open doors, and use the minimap"]
```

The step from B to C is triggered by a single event, so the generation script does not need to
know about materials or lighting directly:

```csharp
public static event System.Action OnStartFinished;
// ...
OnStartFinished?.Invoke();
```

- **Purpose:** Make sure the building is fully generated and ready before the player starts
  exploring it.
- **Responsibilities:** Coordinating the order of setup steps, so generation, visuals, and
  gameplay happen in the right sequence.
- **Dependencies:** Every later step depends on the building being generated first.
- **Execution Flow:** File selected → building generated → visuals and lighting applied →
  gameplay becomes available.
- **Limitations:** If the floorplan file is invalid or incomplete, the generation step may not
  complete correctly.
- **Possible Improvements:** Add clearer feedback to the user if a floorplan file cannot be
  loaded or generated correctly.
