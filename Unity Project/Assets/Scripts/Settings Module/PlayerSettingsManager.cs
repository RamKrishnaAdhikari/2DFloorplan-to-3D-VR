using UnityEngine;

public class PlayerSettingsManager : MonoBehaviour
{
    public static PlayerSettingsManager Instance { get; private set; }

    private FPVController fpvController;

    // Settings storage
    [System.Serializable]
    public class PlayerSettings
    {
        public float walkSpeed = 5f;
        public float sprintSpeed = 10f;
        public float mouseSensitivity = 2f;
        public float fieldOfView = 60f;
        public float jumpForce = 5f;
    }

    private PlayerSettings currentSettings = new PlayerSettings();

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
        // Find FPVController in the scene
        fpvController = FindObjectOfType<FPVController>();
        if (fpvController == null)
            Debug.LogWarning("PlayerSettingsManager: FPVController not found!");
        else
            LoadSettings();
    }

    public void LoadSettings()
    {
        if (fpvController == null)
            return;

        currentSettings.walkSpeed = fpvController.GetWalkSpeed();
        currentSettings.sprintSpeed = fpvController.GetSprintSpeed();
        currentSettings.mouseSensitivity = fpvController.GetMouseSensitivity();
        currentSettings.fieldOfView = fpvController.GetFieldOfView();
        currentSettings.jumpForce = fpvController.GetJumpForce();

        Debug.Log("Player settings loaded");
    }

    public void SetWalkSpeed(float value)
    {
        currentSettings.walkSpeed = value;
        if (fpvController != null)
            fpvController.SetWalkSpeed(value);
    }

    public void SetSprintSpeed(float value)
    {
        currentSettings.sprintSpeed = value;
        if (fpvController != null)
            fpvController.SetSprintSpeed(value);
    }

    public void SetMouseSensitivity(float value)
    {
        currentSettings.mouseSensitivity = value;
        if (fpvController != null)
            fpvController.SetMouseSensitivity(value);
    }

    public void SetFieldOfView(float value)
    {
        currentSettings.fieldOfView = value;
        if (fpvController != null)
            fpvController.SetFieldOfView(value);
    }

    public void SetJumpForce(float value)
    {
        currentSettings.jumpForce = value;
        if (fpvController != null)
            fpvController.SetJumpForce(value);
    }

    public float GetWalkSpeed() => currentSettings.walkSpeed;
    public float GetSprintSpeed() => currentSettings.sprintSpeed;
    public float GetMouseSensitivity() => currentSettings.mouseSensitivity;
    public float GetFieldOfView() => currentSettings.fieldOfView;
    public float GetJumpForce() => currentSettings.jumpForce;
}
