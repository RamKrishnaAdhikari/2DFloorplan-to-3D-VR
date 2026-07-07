# Test & Quality Report

The project does not currently have an automated test suite or a CI pipeline. This report
documents the manual checks that were carried out to verify each part of the system, and states
clearly what has not been tested.

## Backend

| Check | Method | Result |
|---|---|---|
| Valid floorplan image returns a result | Uploaded sample images via the web page and via `curl` | Returns HTTP `201` with `items` and `rooms` data |
| Missing file in request | Sent a request with no file attached | Returns HTTP `400` with an error message |
| Unsupported file type | Uploaded a `.txt` file | Returns HTTP `400` (`"File type not allowed"`) |
| Processing failure is handled safely | Triggered an internal error case | Returns HTTP `500` with a JSON error, instead of crashing the server |
| Uploaded file is removed afterward | Checked the `uploads/` folder after a request | Temporary file is deleted after each request |

Example manual test command:

```bash
curl -X POST -F "file=@sample_floorplan.png" http://localhost:5000/process
```

Expected result: HTTP `201` and a JSON body similar to:

```json
{
  "items": [ { "type": "wall", "minX": 196, "minY": 72, "maxX": 435, "maxY": 86, "subtype": "exterior" } ],
  "rooms": [ { "room_type": "room", "minX": 203, "minY": 79, "maxX": 432, "maxY": 472 } ]
}
```

## Frontend

| Check | Method | Result |
|---|---|---|
| Drag-and-drop upload | Dragged an image onto the drop zone | File is accepted and staged |
| Browse-and-select upload | Used the file picker button | File is accepted and staged |
| File type validation | Selected a non-image file | Rejected with an on-screen error message |
| File size validation | Selected a file larger than 10 MB | Rejected with an on-screen error message |
| Result display | Processed a valid floorplan | Wall / door / window counts are shown correctly |
| JSON download | Clicked "Save" after processing | A valid `.json` file is downloaded |

## Unity Project

| Check | Method | Result |
|---|---|---|
| Example floorplans load correctly | Used the built-in Example buttons | Building generates without errors |
| Custom floorplan loads correctly | Loaded a JSON file exported from the backend | Building matches the detected rooms/walls/doors/windows |
| Desktop movement | Walked through a generated building | Movement and collisions work as expected |
| Door interaction | Approached a door and pressed `E` | Door opens and closes correctly |
| Minimap | Expanded/collapsed the minimap during play | Minimap displays the building from above |
| Settings menu | Opened settings and changed movement speed | Change applies immediately |
| VR mode | Switched to VR and moved around using a headset | Scene loads and basic movement/interaction works |

## Known Testing Gaps

- No automated unit or integration tests exist for the Backend, Frontend, or Unity Project.
- No continuous integration (CI) pipeline is configured.
- No performance or load testing has been done (for example, many simultaneous uploads).
- VR testing was done on the available hardware only; behavior on other headsets is not
  confirmed.

## Suggested Improvement

Introduce a small automated test suite as future work — for example, basic backend endpoint
tests (using a framework such as `pytest`) and simple Unity Play Mode tests for the floorplan
generation logic. This would reduce reliance on manual checks going forward.

## Related Documentation

- [limitations.md](limitations.md) — how the testing gap fits into the project's broader
  limitations
- [api-reference.md](api-reference.md) — the contract being verified in the Backend checks above
- [../development/coding-guidelines.md](../development/coding-guidelines.md) — testing
  expectations for new contributions
