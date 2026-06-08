# Project Frontend Summary

To fulfill the requirement for a floorplan processing landing page, we have decided on a **Standalone Vanilla Frontend** approach. This allows for a clean separation between the user interface and the backend processing logic.

## 🏗️ Architecture Decision: Standalone Vanilla Frontend

### Why this approach?
- **Separation of Concerns:** The frontend and backend can be developed and maintained independently.
- **Simplicity:** By using Vanilla HTML, CSS, and JS, we avoid the overhead of build tools (like npm/Vite/Webpack) while still providing a modern, interactive experience.
- **Ease of Collaboration:** Team members can work on CSS and JS files without needing a complex development environment.

### Frontend Components
- `index.html`: Defines the structure (Dropzone, File Picker, Upload Buttons).
- `styles.css`: Handles the visual presentation and interactive states (e.g., dragover highlights).
- `app.js`: Manages the application logic, including drag-and-drop events and API communication with the Flask server.

### Workflow
1. **Selection:** User selects a file via drag-and-drop or a standard file picker.
2. **Upload:** User clicks "Upload & Process", sending the image to the `/process` endpoint on the Flask backend.
3. **Download:** Once the backend returns the processed JSON, the frontend provides a "Download" button to save the result.

## 🚀 Getting Started
To view the frontend, simply open `Frontend/index.html` in any modern web browser. Make sure the Flask backend is running on `http://localhost:5000`.
