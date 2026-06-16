using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class SettingsUI : MonoBehaviour
{
    public static SettingsUI Instance { get; private set; }

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Toggle fpvToggle;
    [SerializeField] private Toggle vrToggle;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject xrInteractionSimulator;

    private bool isSettingsOpen = false;
    private EventSystem eventSystem;
    private GraphicRaycaster graphicRaycaster;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Verify EventSystem exists
        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            Debug.LogError("SettingsUI: No EventSystem in scene! Creating one...");
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<StandaloneInputModule>();
            eventSystem = EventSystem.current;
        }

        // Get Canvas and verify GraphicRaycaster
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }

        if (canvas != null)
        {
            graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
            if (graphicRaycaster == null)
            {
                Debug.LogWarning("SettingsUI: Adding GraphicRaycaster to Canvas!");
                graphicRaycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
            }
            Debug.Log($"SettingsUI: Canvas found with GraphicRaycaster, Render Mode: {canvas.renderMode}");
        }

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Auto-find XR Interaction Simulator if not assigned
        if (xrInteractionSimulator == null)
        {
            xrInteractionSimulator = GameObject.Find("XR Interaction Simulator");
            if (xrInteractionSimulator != null)
                Debug.Log("SettingsUI: Auto-found XR Interaction Simulator");
        }

        // Setup Toggle Listeners
        SetupToggleListeners();
        SetupButtonListeners();

        Debug.Log("SettingsUI initialized successfully");
    }

    private void SetupToggleListeners()
    {
        if (fpvToggle != null)
        {
            fpvToggle.onValueChanged.AddListener(OnFPVToggled);
            Debug.Log($"FPV Toggle listener added. Current state: {fpvToggle.isOn}");
        }
        else
        {
            Debug.LogError("SettingsUI: FPV Toggle is not assigned!");
        }

        if (vrToggle != null)
        {
            vrToggle.onValueChanged.AddListener(OnVRToggled);
            Debug.Log($"VR Toggle listener added. Current state: {vrToggle.isOn}");
        }
        else
        {
            Debug.LogError("SettingsUI: VR Toggle is not assigned!");
        }
    }

    private void SetupButtonListeners()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseSettings);
            Debug.Log("Close Button listener added");
        }
        else
        {
            Debug.LogWarning("SettingsUI: Close Button is not assigned!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log($"[ESC PRESSED] Settings currently open: {isSettingsOpen}");
            if (isSettingsOpen)
                CloseSettings();
            else
                OpenSettings();
        }
    }

    private void OpenSettings()
    {
        Debug.Log("=== OPENING SETTINGS ===");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            Debug.Log("Settings panel activated");
        }

        isSettingsOpen = true;
        // Don't pause time - keep it running so UI can respond
        // Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable XR input
        if (xrInteractionSimulator != null)
        {
            xrInteractionSimulator.SetActive(false);
            Debug.Log("XR Interaction Simulator disabled");
        }

        UpdateToggleStates();
        Debug.Log("=== SETTINGS OPENED ===");
    }

    private void CloseSettings()
    {
        Debug.Log("=== CLOSING SETTINGS ===");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            Debug.Log("Settings panel deactivated");
        }

        isSettingsOpen = false;
        // Time continues to run normally
        // Time.timeScale = 1f;

        // Re-enable XR input
        if (xrInteractionSimulator != null)
        {
            xrInteractionSimulator.SetActive(true);
            Debug.Log("XR Interaction Simulator re-enabled");
        }

        // Manage cursor
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsFPVMode())
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }
        
        Debug.Log("=== SETTINGS CLOSED ===");
    }

    private void UpdateToggleStates()
    {
        if (GameModeManager.Instance == null)
        {
            Debug.LogWarning("SettingsUI: GameModeManager not found!");
            return;
        }

        bool isFPV = GameModeManager.Instance.IsFPVMode();
        Debug.Log($"Updating toggles. FPV Mode: {isFPV}");

        if (fpvToggle != null)
        {
            fpvToggle.isOn = isFPV;
            Debug.Log($"FPV Toggle set to: {fpvToggle.isOn}");
        }

        if (vrToggle != null)
        {
            vrToggle.isOn = !isFPV;
            Debug.Log($"VR Toggle set to: {vrToggle.isOn}");
        }
    }

    private void OnFPVToggled(bool isOn)
    {
        Debug.Log($">>> FPV TOGGLE CLICKED: {isOn}");
        
        if (!isOn)
        {
            Debug.Log("FPV Toggle turned OFF, ignoring");
            return;
        }

        Debug.Log("Switching to FPV mode...");
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.SetGameMode(GameMode.FPV);
            Debug.Log("FPV mode set successfully");
            
            // Turn off VR toggle without triggering its callback
            if (vrToggle != null)
                vrToggle.SetIsOnWithoutNotify(false);
        }
    }

    private void OnVRToggled(bool isOn)
    {
        Debug.Log($">>> VR TOGGLE CLICKED: {isOn}");
        
        if (!isOn)
        {
            Debug.Log("VR Toggle turned OFF, ignoring");
            return;
        }

        Debug.Log("Switching to VR mode...");
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.SetGameMode(GameMode.VR);
            Debug.Log("VR mode set successfully");
            
            // Turn off FPV toggle without triggering its callback
            if (fpvToggle != null)
                fpvToggle.SetIsOnWithoutNotify(false);
        }
    }

    public static bool IsSettingsOpen()
    {
        return Instance != null && Instance.isSettingsOpen;
    }
}
