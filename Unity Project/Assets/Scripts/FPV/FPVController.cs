using UnityEngine;

public class FPVController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundDist = 0.4f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 90f;

    [Header("Camera")]
    [SerializeField] private float fieldOfView = 60f;
    [SerializeField] private Camera mainCamera;

    [Header("Player Scale")]
    [SerializeField] private float playerHeightMeters = 1.8f;
    [SerializeField] private float cameraHeightOffset = 0.93f; // Eye height as fraction of player height (0-1)

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPos;
    [SerializeField] private float groundCheckOffset = 0.1f;

    private Rigidbody rb;
    private float xRotation = 0f;
    private bool isGrounded;
    private Vector3 moveDirection;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (mainCamera == null)
            mainCamera = GetComponentInChildren<Camera>();

        if (mainCamera == null)
        {
            Debug.LogError("FPVController: No camera found! Make sure there's a Camera as a child of this GameObject.");
            enabled = false;
            return;
        }

        mainCamera.fieldOfView = fieldOfView;
        Cursor.lockState = CursorLockMode.Locked;
        ApplyPlayerHeight();
    }

    void Update()
    {
        // Don't process any input if settings are open, minimap is expanded, or if not in FPV mode
        if (SettingsUI.IsSettingsOpen() || MinimapSystem.IsMinimapExpanded() || (GameModeManager.Instance != null && !GameModeManager.Instance.IsFPVMode()))
            return;

        HandleMouseLook();
        HandleMovement();
        HandleJump();
        UpdateFieldOfView();

        // Don't handle ESC here - let SettingsUI handle it
        if (Input.GetMouseButtonDown(0))
            Cursor.lockState = CursorLockMode.Locked;
    }

    void FixedUpdate()
    {
        // Only apply physics if in FPV mode
        if (GameModeManager.Instance != null && !GameModeManager.Instance.IsFPVMode())
            return;

        CheckGrounded();
        ApplyMovement();
        ApplyDrag();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        mainCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isSprinting = Input.GetKey(KeyCode.LeftShift) && isGrounded;
        currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        Vector3 forward = transform.forward * vertical;
        Vector3 right = transform.right * horizontal;
        moveDirection = (forward + right).normalized;
    }

    void ApplyMovement()
    {
        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    void ApplyDrag()
    {
        if (isGrounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void CheckGrounded()
    {
        float checkDistance = groundDist + groundCheckOffset;
        if (groundCheckPos == null)
        {
            isGrounded = Physics.Raycast(transform.position, Vector3.down, checkDistance, groundLayer);
        }
        else
        {
            isGrounded = Physics.Raycast(groundCheckPos.position, Vector3.down, checkDistance, groundLayer);
        }
    }

    void UpdateFieldOfView()
    {
        mainCamera.fieldOfView = fieldOfView;
    }

    // Getter methods for settings
    public float GetWalkSpeed() => walkSpeed;
    public float GetSprintSpeed() => sprintSpeed;
    public float GetMouseSensitivity() => mouseSensitivity;
    public float GetFieldOfView() => fieldOfView;
    public float GetJumpForce() => jumpForce;
    public float GetPlayerHeightMeters() => playerHeightMeters;
    public float GetCameraHeightOffset() => cameraHeightOffset;

    // Setter methods for settings
    public void SetWalkSpeed(float value) => walkSpeed = Mathf.Max(0.1f, value);
    public void SetSprintSpeed(float value) => sprintSpeed = Mathf.Max(0.1f, value);
    public void SetMouseSensitivity(float value) => mouseSensitivity = Mathf.Max(0.1f, value);
    public void SetFieldOfView(float value) => fieldOfView = Mathf.Clamp(value, 30f, 120f);
    public void SetJumpForce(float value) => jumpForce = Mathf.Max(0.1f, value);

    public void SetPlayerHeightMeters(float value)
    {
        playerHeightMeters = Mathf.Max(0.1f, value);
        ApplyPlayerHeight();
    }

    public void SetCameraHeightOffset(float value)
    {
        cameraHeightOffset = Mathf.Clamp01(value);
        ApplyPlayerHeight();
    }

    public void ApplyPlayerHeight()
    {
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule != null)
        {
            capsule.height = playerHeightMeters;
            capsule.radius = playerHeightMeters * 0.15f;
            capsule.center = new Vector3(0f, playerHeightMeters / 2f, 0f);
        }

        if (mainCamera != null)
        {
            Vector3 camPos = mainCamera.transform.localPosition;
            camPos.y = playerHeightMeters * cameraHeightOffset;
            mainCamera.transform.localPosition = camPos;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        playerHeightMeters = Mathf.Max(0.1f, playerHeightMeters);
        cameraHeightOffset = Mathf.Clamp01(cameraHeightOffset);

        if (mainCamera == null)
            mainCamera = GetComponentInChildren<Camera>();

        ApplyPlayerHeight();
    }
#endif
}
