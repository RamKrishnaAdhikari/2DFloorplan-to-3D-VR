# Frontend — Component Documentation

This document describes the web page that lets a user upload a floorplan image and see the
results returned by the backend.

## 1. Pages

The frontend consists of a single page.

- **Purpose:** Provide a simple way to upload a floorplan image and view the results.
- **Responsibilities:** Showing the upload area, sending the image to the backend, and
  displaying a short summary of what was detected.
- **Dependencies:** The page depends on the backend to analyze the uploaded image.
- **Execution Flow:** The user opens the page, uploads an image, and views/downloads the result.
- **Limitations:** There is only one page and one main task; it is not a full website with
  multiple sections.
- **Possible Improvements:** Add additional pages, such as a history of previous uploads or more
  information about the project.

## 2. Components

The page is built from a few simple visual parts.

| Component | Purpose |
|---|---|
| Upload Area | Lets the user select or drag in a floorplan image |
| Process Button | Sends the uploaded image to the backend for analysis |
| Result Panel | Shows a short summary of the detected rooms, walls, doors and windows |
| Save Button | Lets the user download the result as a file |

- **Purpose:** Break the page into clear, reusable pieces, each with one job.
- **Responsibilities:** Handling file selection, triggering the upload, and displaying results.
- **Dependencies:** The Result Panel and Save Button depend on a successful response from the
  backend.
- **Execution Flow:** Upload Area → Process Button → Result Panel → Save Button.
- **Limitations:** The components are simple and do not include advanced features like image
  editing or previews.
- **Possible Improvements:** Add a preview of the uploaded image and a visual preview of the
  detected floorplan.

## 3. State

The page keeps track of a small amount of information while it is being used.

- **Purpose:** Remember what the user has done on the page (selected a file, started processing,
  received a result).
- **Responsibilities:** Tracking the selected file, showing progress while processing, and
  holding the result so it can be displayed or downloaded.
- **Dependencies:** State updates depend on the response received from the backend.
- **Execution Flow:** No file selected → file selected → processing → result ready.
- **Limitations:** State is only kept temporarily in the browser and is lost when the page is
  closed or refreshed.
- **Possible Improvements:** Save recent results so they are not lost if the page is refreshed.

## 4. API Calls

- **Purpose:** Send the uploaded image to the backend and receive the analysis result.
- **Responsibilities:** Sending the image file to the backend, and handling both successful
  results and errors.
- **Dependencies:** This depends entirely on the backend being available and responding
  correctly.
- **Execution Flow:** User clicks "Process" → image is sent to the backend → result or error is
  received → the page updates accordingly.
- **Limitations:** There is only one type of request (uploading an image); no other backend
  features are used from the page.
- **Possible Improvements:** Add clearer error messages, and support for checking on longer-running
  requests.

**The upload request itself:**

```javascript
const fd = new FormData();
fd.append('file', stagedFile);

const res = await fetch('/process', { method: 'POST', body: fd });
const data = await res.json();
```

## Related Documentation

- [../architecture/module-dependencies.md](../architecture/module-dependencies.md) — how this
  component relates to the Backend
- [backend.md](backend.md) — the service this page sends requests to
- [../guides/api-reference.md](../guides/api-reference.md) — full request/response contract for
  `/process`
- [../guides/user-guide.md](../guides/user-guide.md) — using the page as an end user
