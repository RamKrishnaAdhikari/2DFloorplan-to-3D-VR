using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    [Header("Auto-Setup Options")]
    [SerializeField] private bool autoSetupOnStart = true;
    [SerializeField] private float playerHeight = 1.8f;

    void Start()
    {
        if (autoSetupOnStart)
        {
            ValidateAndFixPlayerSetup();
        }
    }

    [ContextMenu("Validate and Fix Player Setup")]
    public void ValidateAndFixPlayerSetup()
    {
        // Get or add Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            Debug.LogWarning("PlayerSetup: Rigidbody was missing, adding one now.");
        }

        // Configure Rigidbody for FPV controller
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation; // Only freeze rotation, allow movement

        // Get or add CapsuleCollider
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule == null)
        {
            capsule = gameObject.AddComponent<CapsuleCollider>();
            Debug.LogWarning("PlayerSetup: CapsuleCollider was missing, adding one now.");
        }

        // Configure CapsuleCollider
        capsule.height = playerHeight;
        capsule.radius = playerHeight * 0.15f; // ~27cm radius for 1.8m player
        capsule.center = new Vector3(0f, playerHeight / 2f, 0f);
        capsule.isTrigger = false;

        // Validate camera setup
        Camera cam = GetComponentInChildren<Camera>();
        if (cam == null)
        {
            Debug.LogError("PlayerSetup: No Camera found as child! Please add a Camera child object.");
            return;
        }

        // Camera should be positioned at eye level
        Transform camTransform = cam.transform;
        Vector3 camPos = camTransform.localPosition;
        camPos.y = playerHeight * 0.93f; // Eyes are ~93% up the body for 1.8m person
        camTransform.localPosition = camPos;

        Debug.Log("PlayerSetup: Player configuration validated and fixed!");
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        // Draw player collision shape in editor
        Gizmos.color = Color.green;
        Vector3 center = transform.position + new Vector3(0f, playerHeight / 2f, 0f);
        float radius = playerHeight * 0.15f;

        // Draw a simple cylinder representation
        Gizmos.DrawWireSphere(center, radius);
        Gizmos.DrawLine(center + Vector3.up * (playerHeight / 2f), center - Vector3.up * (playerHeight / 2f));
    }
#endif
}
