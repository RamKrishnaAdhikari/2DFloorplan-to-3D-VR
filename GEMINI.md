# GEMINI.md - Projekt Systementwicklung Grundriss

This document serves as the primary technical guide and mandate for all automated agents and developers working on this project. It outlines the architecture, conventions, and workflows established for the floorplan processing system.

## 🏗️ Architecture Overview

The project is a floorplan analysis system that converts floorplan images into structured JSON data (walls, windows, doors).

- **Backend:** Flask-based REST API (`Webserver/main.py`).
- **Processing Engine:** PyTorch-based image segmentation and post-processing (`Webserver/process_floorplan.py` and the `floortrans` package).
- **Decoupling:** The web server triggers the processing engine as a separate subprocess to manage resources and maintain isolation.

## 📂 Project Structure

- `Webserver/`: Contains the Flask application and processing scripts.
    - `main.py`: Entry point for the web server.
    - `process_floorplan.py`: Command-line script for processing images using the ML model.
    - `image_preprocessing.py`: Image cleanup and normalization logic.
    - `floortrans/`: Core library for model definitions, loaders, and post-processing.
    - `models/`: Directory for model weights (e.g., `weights.pkl`).
- `docs/adr/`: Architecture Decision Records. Refer here for the "why" behind major design choices.

## 🛠️ Technology Stack

- **Language:** Python 3.x
- **Web Framework:** Flask
- **ML/Deep Learning:** PyTorch, Torchvision
- **Computer Vision:** OpenCV (`opencv-python`), Pillow, scikit-image
- **Geometry Logic:** Shapely, svgpathtools
- **Numerical Ops:** NumPy, SciPy

## 📜 Development Conventions

### Python Standards
- Adhere to **PEP 8** for code style.
- Use type hints wherever possible to improve maintainability and agent understanding.
- Documentation: Use docstrings (Google or NumPy style) for functions and classes.

### Architecture Decisions
- All significant architectural changes must be documented as an ADR in `docs/adr/` using the provided template.

### Error Handling
- The web server should return standard HTTP status codes and JSON error messages.
- Processing failures in `process_floorplan.py` should be captured and reported via `stderr` to `main.py`.

## 🔄 Workflows

### Running the Web Server
1. Navigate to the `Webserver/` directory.
2. Ensure dependencies are installed: `pip install -r requirements.txt`.
3. Run the server: `python main.py`.
4. The server listens on port `5000` by default.

### Processing an Image
Send a `POST` request to `/process` with an image file. The server will:
1. Save the file to `uploads/`.
2. Execute `process_floorplan.py`.
3. Read the generated JSON from `processed/`.
4. Clean up temporary files.
5. Return the JSON result.

## 🧪 Testing

- **Manual Testing:** `Webserver/test.py` can be used to verify image preprocessing steps.
- **Automated Testing:** (To be expanded) Aim for unit tests in `floortrans` and integration tests for the API.
