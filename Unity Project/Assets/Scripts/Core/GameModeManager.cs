using UnityEngine;

public enum GameMode
{
    FPV,
    VR
}

public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }

    [SerializeField] private GameObject fpvPlayer;
    [SerializeField] private GameObject vrRig;
    [SerializeField] private GameMode defaultMode = GameMode.FPV;

    private GameMode currentMode;
    private Camera fpvCamera;
    private Camera vrCamera;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Cache cameras
        if (fpvPlayer != null)
        {
            fpvCamera = fpvPlayer.GetComponentInChildren<Camera>();
            if (fpvCamera == null)
                Debug.LogWarning($"GameModeManager: No camera found in FPV Player '{fpvPlayer.name}'");
        }

        if (vrRig != null)
        {
            vrCamera = vrRig.GetComponentInChildren<Camera>();
            if (vrCamera == null)
                Debug.LogWarning($"GameModeManager: No camera found in VR Rig '{vrRig.name}'");
        }

        // Disable all cameras initially
        if (fpvCamera != null)
            fpvCamera.enabled = false;
        if (vrCamera != null)
            vrCamera.enabled = false;

        // Set default mode
        SetGameMode(defaultMode);
        
        Debug.Log($"GameModeManager initialized with default mode: {defaultMode}");
    }

    public void SetGameMode(GameMode mode)
    {
        if (currentMode == mode)
            return;

        currentMode = mode;

        switch (mode)
        {
            case GameMode.FPV:
                EnableFPVMode();
                break;
            case GameMode.VR:
                EnableVRMode();
                break;
        }

        Debug.Log($"Game mode switched to: {mode}");
    }

    private void EnableFPVMode()
    {
        Debug.Log("Enabling FPV Mode");
        
        // Disable VR
        if (vrRig != null)
            vrRig.SetActive(false);
        if (vrCamera != null)
            vrCamera.enabled = false;

        // Enable FPV
        if (fpvPlayer != null)
        {
            fpvPlayer.SetActive(true);
            Debug.Log($"FPV Player activated: {fpvPlayer.name}");
        }
        else
        {
            Debug.LogWarning("FPV Player is not assigned in GameModeManager!");
        }

        if (fpvCamera != null)
        {
            fpvCamera.enabled = true;
            Debug.Log($"FPV Camera enabled");
        }
        else
        {
            Debug.LogWarning("FPV Camera not found!");
        }

        // Lock cursor for FPV
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void EnableVRMode()
    {
        Debug.Log("Enabling VR Mode");
        
        // Disable FPV
        if (fpvPlayer != null)
            fpvPlayer.SetActive(false);
        if (fpvCamera != null)
            fpvCamera.enabled = false;

        // Enable VR
        if (vrRig != null)
        {
            vrRig.SetActive(true);
            Debug.Log($"VR Rig activated: {vrRig.name}");
        }
        else
        {
            Debug.LogWarning("VR Rig is not assigned in GameModeManager!");
        }

        if (vrCamera != null)
        {
            vrCamera.enabled = true;
            Debug.Log($"VR Camera enabled");
        }
        else
        {
            Debug.LogWarning("VR Camera not found!");
        }

        // Unlock cursor for VR
        Cursor.lockState = CursorLockMode.None;
    }

    public GameMode GetCurrentMode()
    {
        return currentMode;
    }

    public bool IsFPVMode()
    {
        return currentMode == GameMode.FPV;
    }

    public bool IsVRMode()
    {
        return currentMode == GameMode.VR;
    }
}
