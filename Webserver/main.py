import os
import subprocess
import json
import sys
from flask import Flask, request, jsonify
from werkzeug.utils import secure_filename
from process_floorplan import run_processing

app = Flask(__name__, static_folder="static", static_url_path="")
UPLOAD_FOLDER = "uploads"
ALLOWED_EXTENSIONS = {"png", "jpg", "jpeg"}

if not os.path.exists(UPLOAD_FOLDER):
    os.makedirs(UPLOAD_FOLDER)

app.config["UPLOAD_FOLDER"] = UPLOAD_FOLDER


def allowed_file(filename):
    return "." in filename and filename.rsplit(".", 1)[1].lower() in ALLOWED_EXTENSIONS


@app.route("/")
def index():
    return app.send_static_file("index.html")


@app.route("/process", methods=["POST"])
def process_image():
    if "file" not in request.files:
        return jsonify({"error": "No file in request"}), 400

    file = request.files["file"]

    if file.filename == "":
        return jsonify({"error": "No file selected"}), 400

    if file and allowed_file(file.filename):
        filename = secure_filename(file.filename)
        filepath = os.path.join(app.config["UPLOAD_FOLDER"], filename)
        file.save(filepath)

        # Check if unique_rooms is requested (from form body or query params), defaulting to false
        unique_rooms_str = request.form.get('unique_rooms', request.args.get('unique_rooms', 'false'))
        unique_rooms = unique_rooms_str.lower() in ['true', '1', 'yes']

        try:
            data = run_processing(filepath, unique_rooms=unique_rooms)

            delete_files(filepath)  # Clean up the uploaded file after processing
            return jsonify(data), 201

        except Exception as e:
            delete_files(filepath)
            return jsonify({
                "error": "Processing failed",
                "details": str(e)
            }), 500

    return jsonify({"error": "File type not allowed"}), 400


def delete_files(filename):
    try:
        if os.path.exists(filename):
            os.remove(filename)
    except Exception as e:
        print(f"Error deleting files: {e}")


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000, debug=True)
