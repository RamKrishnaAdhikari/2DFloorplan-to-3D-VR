(function () {

  // Cache references to all UI elements used by this module.
  const fileNameEl = document.getElementById('file-name');
  const uploadBtn = document.getElementById('upload-btn');
  const vrBtn = document.getElementById('vr-btn');
  const saveBtn = document.getElementById('save-btn');
  const statusEl = document.getElementById('status');
  const spinnerEl = document.getElementById('spinner');
  const resultsEl = document.getElementById('results');
  const wallCountEl = document.getElementById('wall-count');
  const doorCountEl = document.getElementById('door-count');
  const windowCountEl = document.getElementById('window-count');

  // Stores the file selected by the user before upload.
  let stagedFile = null;

  // Stores the latest successful backend response for JSON download.
  let lastResult = null;

  // Updates the status message and applies the appropriate CSS state.
  // state can be: 'idle', 'error', or 'done'.
  function setStatus(text, state = 'idle') {
    statusEl.textContent = text;
    statusEl.classList.toggle('status--error', state === 'error');
    statusEl.classList.toggle('status--done', state === 'done');
  }

  // Shows or hides the loading spinner.
  function showSpinner(show) {
    spinnerEl.hidden = !show;
  }

  // Counts detected walls, doors, and windows
  // and displays the summary panel.
  function showCounts(data) {
    const counts = { wall: 0, door: 0, window: 0 };
    const items = (data && Array.isArray(data.items)) ? data.items : [];

    for (const item of items) {
      if (item && Object.prototype.hasOwnProperty.call(counts, item.type)) {
        counts[item.type] += 1;
      }
    }

    wallCountEl.textContent = counts.wall;
    doorCountEl.textContent = counts.door;
    windowCountEl.textContent = counts.window;
    resultsEl.hidden = false;
  }

  // Prepares the UI after a file has been selected.
  // This function is called by the file-upload module.
  window.stageFile = function (file) {
    stagedFile = file;
    lastResult = null;

    fileNameEl.textContent = file.name;

    uploadBtn.hidden = false;
    uploadBtn.disabled = false;

    vrBtn.disabled = true;
    saveBtn.hidden = true;

    resultsEl.hidden = true;

    showSpinner(false);
    setStatus('');
  };

