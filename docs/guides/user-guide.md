# User Guide

This guide explains how to use Floorplan3D from start to finish: turning a floorplan image into
a walkable 3D/VR space.

## What You Need

| Item | Purpose |
|---|---|
| A web browser | To upload a floorplan image and get the analysis result |
| A floorplan image (`.png`, `.jpg`, `.jpeg`, max 10 MB) | The input to be analyzed |
| Unity Player or Unity Editor | To open and explore the generated 3D building |
| VR headset (optional) | To explore the building in VR instead of on a desktop screen |

## Step 1 — Analyze a Floorplan (Web)

1. Open the web page in your browser — either your own local instance, or the live demo at
   [http://141.100.233.185/](http://141.100.233.185/).
2. Drag and drop a floorplan image onto the upload area, or click to browse for a file.
3. Click **Process floorplan**.
4. Once finished, the page shows how many walls, doors and windows were detected:

   ```json
   {
     "items": [
       { "type": "wall",   "minX": 196, "minY": 72,  "maxX": 435, "maxY": 86,  "subtype": "exterior" },
       { "type": "window", "minX": 285, "minY": 72,  "maxX": 352, "maxY": 86,  "subtype": "standard" },
       { "type": "door",   "minX": 360, "minY": 282, "maxX": 416, "maxY": 286, "subtype": "interior_door" }
     ],
     "rooms": [
       { "room_type": "room", "minX": 203, "minY": 79, "maxX": 432, "maxY": 472 }
     ]
   }
   ```

5. Click **Save** to download this result as a `.json` file.

## Step 2 — Load the Floorplan into Unity

1. Open the Unity application. It starts on the **File Picker** screen.
2. Click **Load File** and select the `.json` file you downloaded in Step 1.
   - Alternatively, click one of the **Example** buttons to try a built-in sample floorplan
     without uploading anything.
3. Once a file is loaded, the **Start** button becomes active. Click it to continue.

## Step 3 — Explore the Building

### Desktop Controls

| Key | Action |
|---|---|
| `W A S D` | Move |
| Mouse | Look around |
| `E` | Open / close a door you are facing |
| `M` | Expand / collapse the minimap |
| `Esc` | Open the settings menu |

### VR Controls

| Input | Action |
|---|---|
| Thumbstick / Teleport | Move around the building |
| Grip button | Interact with doors |
| Menu button | Open the settings menu |
| Left wrist | Shows the minimap ("smartwatch" view) |

## Step 4 — Switch Between Desktop and VR (Optional)

1. Open the settings menu (`Esc`).
2. Select **Switch to VR** (or **Back to Desktop**, if already in VR).
3. The application reloads with the same floorplan in the new mode.

## Troubleshooting

| Problem | Likely Cause | Suggestion |
|---|---|---|
| "File type not allowed" error | File is not a `.png`/`.jpg`/`.jpeg` | Convert the image and try again |
| Nothing happens after clicking Process | Backend server is not running | Confirm the backend is started (see the Setup Guide) |
| Start button stays disabled in Unity | No file has been loaded yet | Load a file or click an Example button first |
| Building looks empty or incomplete | The uploaded floorplan image was unclear or unusual | Try a clearer, simpler floorplan image |

## Related Documentation

- [setup-guide.md](setup-guide.md) — how to get the application running
- [api-reference.md](api-reference.md) — the data format behind the results shown in Step 1
- [limitations.md](limitations.md) — known limitations that may explain unexpected results
