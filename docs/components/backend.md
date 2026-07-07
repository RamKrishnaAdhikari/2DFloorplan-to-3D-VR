# Backend (Webserver) — Component Documentation

This document describes the backend service that analyzes floorplan images and returns
structured data describing the detected rooms, walls, doors and windows.

## 1. Services

- **Purpose:** Analyze an uploaded floorplan image and identify its rooms, walls, doors and
  windows.
- **Responsibilities:** Receiving the uploaded image, running the analysis, and preparing the
  result to be sent back.
- **Dependencies:** The service relies on a pre-trained AI model to perform the analysis.
- **Execution Flow:** Image received → image is prepared for analysis → AI model analyzes the
  image → result is prepared and returned.
- **Limitations:** Analysis quality depends on the clarity and style of the uploaded floorplan
  image.
- **Possible Improvements:** Improve accuracy for unusual or low-quality floorplan images.

## 2. Endpoints

The backend exposes one main endpoint used by the frontend.

| Endpoint | Purpose |
|---|---|
| Process Floorplan | Accepts an uploaded image and returns the detected floorplan data |

- **Purpose:** Provide a simple, well-defined way for other parts of the system (such as the
  frontend) to use the analysis service.
- **Responsibilities:** Accepting the uploaded file and returning either a result or an error
  message.
- **Dependencies:** This endpoint depends on the analysis service described above.
- **Execution Flow:** A request with an image is received, processed, and a response is sent
  back.
- **Limitations:** Only one type of request is supported; there are no endpoints for managing
  past results.
- **Possible Improvements:** Add endpoints for checking the status of longer requests or
  retrieving past results.

```python
@app.route('/process', methods=['POST'])
def process_image():
    file = request.files['file']
    data = run_processing(filepath)
    return jsonify(data), 201
```

## 3. Middleware

Middleware refers to the checks and preparation steps that happen before and after the main
analysis.

- **Purpose:** Make sure only valid files are processed, and handle problems gracefully.
- **Responsibilities:** Checking that the uploaded file is a supported image type and size, and
  returning a clear error message if something goes wrong.
- **Dependencies:** This step runs before the analysis service is used.
- **Execution Flow:** File received → file is checked → if valid, analysis continues; if not,
  an error is returned.
- **Limitations:** There are currently no checks for who is allowed to use the service (no user
  accounts or access control).
- **Possible Improvements:** Add basic access control if the service is made publicly available.

## 4. Request Handling

- **Purpose:** Manage the full lifecycle of a single request, from upload to response.
- **Responsibilities:** Temporarily storing the uploaded file, running the analysis, returning
  the result, and removing the temporary file afterward.
- **Dependencies:** Depends on the Services and Middleware described above.
- **Execution Flow:** Upload received → file validated → file analyzed → result returned →
  temporary file deleted.
- **Limitations:** The backend does not keep a permanent record of past requests or results, and
  currently processes one request at a time.
- **Possible Improvements:** Allow multiple requests to be processed at the same time, and
  optionally store results for later use.

The "one request at a time" limitation comes from the current server configuration:

```python
# gunicorn.conf.py
bind = "0.0.0.0:5000"
workers = 1
timeout = 120
```

## Related Documentation

- [../architecture/module-dependencies.md](../architecture/module-dependencies.md) — how this
  component relates to the Frontend and Unity Project
- [frontend.md](frontend.md) — the page that sends requests to this service
- [../guides/api-reference.md](../guides/api-reference.md) — full request/response contract for
  `/process`
- [../development/build.md](../development/build.md) — running this service locally or via Docker
