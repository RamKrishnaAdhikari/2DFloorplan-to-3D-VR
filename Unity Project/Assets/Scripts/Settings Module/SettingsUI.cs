using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public static SettingsUI Instance { get; private set; }

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button playerSettingsButton;
    [SerializeField] private Button switchToVRButton;
    [SerializeField] private Button backToMainMenuButton;
    [SerializeField] private Transform contentAreaParent;
    [SerializeField] private GameObject xrInteractionSimulator;

    private bool isSettingsOpen = false;
    private string currentCategory = "";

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
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Auto-find XR Interaction Simulator if not assigned
        if (xrInteractionSimulator == null)
            xrInteractionSimulator = GameObject.Find("XR Interaction Simulator");

        // Setup sidebar buttons
        if (playerSettingsButton != null)
            playerSettingsButton.onClick.AddListener(() => ShowPlayerSettings());

        if (switchToVRButton != null)
            switchToVRButton.onClick.AddListener(() => ShowSwitchToVR());

        if (backToMainMenuButton != null)
            backToMainMenuButton.onClick.AddListener(LoadMainMenuScene);

        Debug.Log("SettingsUI initialized");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isSettingsOpen)
                CloseSettings();
            else
                OpenSettings();
        }
    }

    private void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        isSettingsOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable XR input
        if (xrInteractionSimulator != null)
            xrInteractionSimulator.SetActive(false);

        // Show player settings by default
        if (string.IsNullOrEmpty(currentCategory))
            ShowPlayerSettings();

        //Debug.Log("Settings opened");
    }

    private void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        isSettingsOpen = false;

        // Re-enable XR input
        if (xrInteractionSimulator != null)
        //    xrInteractionSimulator.SetActive(true); uncomment with vr integration

        // Manage cursor
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsFPVMode())
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        //Debug.Log("Settings closed");
    }

    private void ShowPlayerSettings()
    {
        ClearContentPanel();
        currentCategory = "PlayerSettings";
        PlayerSettingsPanel.CreateContent(contentAreaParent);
    }

    private void ShowSwitchToVR()
    {
        ClearContentPanel();
        currentCategory = "SwitchToVR";
        VRSwitchPanel.CreateContent(contentAreaParent);
    }

    private void LoadMainMenuScene()
    {
        SceneManager.LoadScene("FilePickerScene");
    }

    private void ClearContentPanel()
    {
        if (contentAreaParent == null)
            return;

        foreach (Transform child in contentAreaParent)
            Destroy(child.gameObject);
    }

    public static bool IsSettingsOpen()
    {
        return Instance != null && Instance.isSettingsOpen;
    }
}
