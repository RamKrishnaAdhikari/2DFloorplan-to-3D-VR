import os
import subprocess
import json
import sys
from flask import Flask, request, jsonify
from werkzeug.utils import secure_filename

app = Flask(__name__)
UPLOAD_FOLDER = 'uploads'
PROCESSED_FOLDER = 'processed'
ALLOWED_EXTENSIONS = {'png', 'jpg', 'jpeg'}

if not os.path.exists(UPLOAD_FOLDER):
    os.makedirs(UPLOAD_FOLDER)

if not os.path.exists(PROCESSED_FOLDER):
    os.makedirs(PROCESSED_FOLDER)

app.config['UPLOAD_FOLDER'] = UPLOAD_FOLDER
app.config['PROCESSED_FOLDER'] = PROCESSED_FOLDER

def allowed_file(filename):
    return '.' in filename and \
           filename.rsplit('.', 1)[1].lower() in ALLOWED_EXTENSIONS

@app.route('/process', methods=['POST'])
def process_image():
    if 'file' not in request.files:
        return jsonify({"error": "No file in request"}), 400

    file = request.files['file']

    if file.filename == '':
        return jsonify({"error": "No file selected"}), 400

    if file and allowed_file(file.filename):
        filename = secure_filename(file.filename)
        filepath = os.path.join(app.config['UPLOAD_FOLDER'], filename)
        file.save(filepath)
        output_path = os.path.join(app.config['PROCESSED_FOLDER'], os.path.splitext(filename)[0] + ".json")
        # Start image processing as subprocess
        try:
            result = subprocess.run(
                [sys.executable, 'process_floorplan.py', filepath, output_path],
                capture_output=True,
                text=True,
                check=True
            )

            # Read generated JSON file
            json_path = os.path.join(app.config['PROCESSED_FOLDER'], os.path.splitext(filename)[0] + ".json")
            if os.path.exists(json_path):
                with open(json_path, 'r') as f:
                    data = json.load(f)
                delete_files(filepath)  # Clean up files after processing
                return jsonify(data), 201
            else:
                return jsonify({
                    "error": "Output file not found",
                    "stdout": result.stdout,
                    "stderr": result.stderr
                }), 500

        except subprocess.CalledProcessError as e:
            return jsonify({
                "error": "Processing failed",
                "details": e.stderr,
                "stdout": e.stdout
            }), 500

    return jsonify({"error": "File type not allowed"}), 400


def delete_files(filename):
    try:
        os.remove(filename)
        basename = os.path.splitext(os.path.basename(filename))[0]
        json_file = os.path.join(app.config['PROCESSED_FOLDER'], basename + ".json")
        if os.path.exists(json_file):
            os.remove(json_file)
    except Exception as e:
        print(f"Error deleting files: {e}")

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000, debug=True)