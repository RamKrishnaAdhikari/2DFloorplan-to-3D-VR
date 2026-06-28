using UnityEngine;
using UnityEngine.UI;

/// Attach to the Start Button GameObject.
/// Polls Button.interactable and asks FilePickerUIStyler to re-skin whenever it changes.
[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class StartButtonStateController : MonoBehaviour
{
    private Button _btn;
    private FilePickerUIStyler _styler;
    private bool _wasInteractable;

    private void Start()
    {
        _btn    = GetComponent<Button>();
        _styler = FindFirstObjectByType<FilePickerUIStyler>();
        _wasInteractable = _btn.interactable;
    }

    private void Update()
    {
        bool isNow = _btn.interactable;
        if (isNow == _wasInteractable) return;
        _wasInteractable = isNow;
        _styler?.RefreshStartButton(gameObject, isNow);
    }
}
