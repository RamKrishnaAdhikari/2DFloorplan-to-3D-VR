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

    // Uploads the selected file to the backend for processing.
  uploadBtn.addEventListener('click', async function () {
    if (!stagedFile) {
      return;
    }

    uploadBtn.disabled = true;
    showSpinner(true);
    setStatus('Processing…');

    try {
      const fd = new FormData();
      fd.append('file', stagedFile);

      const res = await fetch('/process', {
        method: 'POST',
        body: fd
      });

      const data = await res.json()
        .catch(() => ({ error: 'Invalid server response' }));

      showSpinner(false);

      // Processing completed successfully.
      if (res.status === 201) {
        lastResult = data;

        sessionStorage.setItem(
          'floorplan:lastResult',
          JSON.stringify(data)
        );

        sessionStorage.setItem(
          'floorplan:lastFilename',
          stagedFile.name
        );

        showCounts(data);

        uploadBtn.hidden = true;
        saveBtn.hidden = false;
        vrBtn.disabled = false;

        setStatus('Done.', 'done');
      } else {
        // Backend returned an error response.
        setStatus(data.error || `Error ${res.status}`, 'error');
        uploadBtn.disabled = false;
      }
    } catch (err) {
      // Request failed before a response was received.
      showSpinner(false);
      setStatus('Network error. Please try again.', 'error');
      uploadBtn.disabled = false;
    }
  });


// Downloads the latest processing result as a JSON file.
  saveBtn.addEventListener('click', function () {
    if (!lastResult) {
      return;
    }

    const baseName = (
      stagedFile && stagedFile.name
        ? stagedFile.name
        : 'floorplan'
    ).replace(/\.[^.]+$/, '');

    const blob = new Blob(
      [JSON.stringify(lastResult, null, 2)],
      { type: 'application/json' }
    );

    const url = URL.createObjectURL(blob);

    const a = document.createElement('a');
    a.href = url;
    a.download = `${baseName}.json`;

    document.body.appendChild(a);
    a.click();
    a.remove();

    URL.revokeObjectURL(url);
  });

  // Placeholder for future VR integration.
  vrBtn.addEventListener('click', function () {
    console.log(
      'VR integration not implemented yet.',
      sessionStorage.getItem('floorplan:lastResult')?.slice(0, 120)
    );
  });

})();


