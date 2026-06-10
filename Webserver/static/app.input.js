// Issue 4a — input side: drag-drop, file picker, client-side validation.
// On a valid pick/drop, hands the File to window.stageFile (defined in app.upload.js).
// This file never touches the upload flow or the VR button.

(function () {
  const dropZone = document.getElementById('drop-zone');
  const dropHint = document.getElementById('drop-hint');
  const fileInput = document.getElementById('file-input');
  const browseBtn = document.getElementById('browse-btn');
  const statusEl = document.getElementById('status');

  const MAX_BYTES = 10 * 1024 * 1024; // 10 MB
  const NAME_RE = /\.(png|jpe?g)$/i;

  // Local error reporter — input.js owns its validation messages and must not
  // depend on app.upload.js's setStatus helper.
  function showError(message) {
    statusEl.textContent = message;
    statusEl.classList.add('status--error');
  }

  // Returns true if the file passes client-side checks; otherwise reports and returns false.
  function isValid(file) {
    if (!NAME_RE.test(file.name)) {
      showError('Unsupported file type. Use a .png, .jpg or .jpeg image.');
      return false;
    }
    if (file.size > MAX_BYTES) {
      showError('File is too large. Maximum size is 10 MB.');
      return false;
    }
    return true;
  }

  // Validate, then stage. Guards against app.upload.js not being loaded yet.
  function handleFile(file) {
    if (!file || !isValid(file)) {
      return;
    }
    if (typeof window.stageFile === 'function') {
      window.stageFile(file);
    } else {
      showError('Upload module not loaded.');
    }
  }

  // 1. Browse button → open the hidden file input.
  browseBtn.addEventListener('click', function () {
    fileInput.click();
  });

  // 2. File picker selection.
  fileInput.addEventListener('change', function () {
    handleFile(fileInput.files[0]);
  });

  // 3. Drag and drop on the drop zone.
  dropZone.addEventListener('dragover', function (e) {
    e.preventDefault();
    dropZone.classList.add('drop-zone--hover');
  });

  dropZone.addEventListener('dragleave', function () {
    dropZone.classList.remove('drop-zone--hover');
  });

  dropZone.addEventListener('drop', function (e) {
    e.preventDefault();
    dropZone.classList.remove('drop-zone--hover');
    handleFile(e.dataTransfer.files[0]);
  });

  // Clicking anywhere in the drop zone (other than the Browse button) also opens the picker.
  dropZone.addEventListener('click', function (e) {
    if (e.target !== browseBtn) {
      fileInput.click();
    }
  });
})();