// Select elements from the HTML
const dropZone = document.getElementById('drop-zone');
const fileInput = document.getElementById('file-input');
const browseBtn = document.getElementById('browse-btn');
const uploadBtn = document.getElementById('upload-btn');
const filePreview = document.getElementById('file-preview');
const fileNameDisplay = document.getElementById('file-name');
const imagePreview = document.getElementById('image-preview');

// 1. Make the "Browse" button open the file dialog
browseBtn.addEventListener('click', () => {
    fileInput.click();
});

// 2. Handle file selection from the dialog
fileInput.addEventListener('change', (e) => {
    handleFiles(e.target.files);
});

// 3. Handle Drag & Drop events
dropZone.addEventListener('dragover', (e) => {
    e.preventDefault();
    dropZone.style.borderColor = '#4a90e2';
});

dropZone.addEventListener('dragleave', () => {
    dropZone.style.borderColor = '#cccccc';
});

dropZone.addEventListener('drop', (e) => {
    e.preventDefault();
    dropZone.style.borderColor = '#cccccc';
    handleFiles(e.dataTransfer.files);
});

// Function to process the selected file
function handleFiles(files) {
    if (files.length > 0) {
        const file = files[0];
        
        // Show file name and preview
        fileNameDisplay.textContent = file.name;
        filePreview.classList.remove('hidden');
        uploadBtn.disabled = false;

        // Create an image preview
        const reader = new FileReader();
        reader.onload = (e) => {
            imagePreview.src = e.target.result;
        };
        reader.readAsDataURL(file);
    }
}

// 4. Upload Button (Placeholder logic for now)
uploadBtn.addEventListener('click', () => {
    alert('Connecting to Flask server... (This will be implemented next!)');
});
