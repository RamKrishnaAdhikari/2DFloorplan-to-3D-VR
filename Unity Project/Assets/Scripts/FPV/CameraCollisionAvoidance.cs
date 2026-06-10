using UnityEngine;

public class CameraCollisionAvoidance : MonoBehaviour
{
    [Header("Camera Collision")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float minCameraDistance = 0.46f;
    [SerializeField] private float collisionCheckRadius = 0.42f;
    [SerializeField] private float smoothDamp = 30f;

    private Vector3 originalLocalPos;
    private Vector3 desiredLocalPos;
    private Vector3 velocitySmoothing;
    private Collider playerCollider;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        // Get player's collider to ignore it
        playerCollider = GetComponentInParent<Collider>();

        originalLocalPos = playerCamera.transform.localPosition;
        desiredLocalPos = originalLocalPos;
    }

    void LateUpdate()
    {
        if (playerCamera == null)
            return;

        desiredLocalPos = originalLocalPos;
        Vector3 cameraWorldPos = playerCamera.transform.parent.TransformPoint(desiredLocalPos);

        // Check for colliders around camera (all layers)
        Collider[] nearbyColliders = Physics.OverlapSphere(cameraWorldPos, collisionCheckRadius);

        foreach (Collider col in nearbyColliders)
        {
            // Skip the player's own collider
            if (col == playerCollider)
                continue;

            // Only interact with objects tagged as wall, door, or window
            if (col.CompareTag("wall") || col.CompareTag("door") || col.CompareTag("window"))
            {
                // Calculate distance to collider surface
                Vector3 closestPoint = col.ClosestPoint(cameraWorldPos);
                float distance = Vector3.Distance(cameraWorldPos, closestPoint);

                // If too close, push camera away
                if (distance < minCameraDistance && distance > 0.01f)
                {
                    Vector3 pushDirection = (cameraWorldPos - closestPoint).normalized;
                    float pushDistance = minCameraDistance - distance;
                    Vector3 pushAmount = pushDirection * pushDistance;

                    // Convert world push back to local space
                    Vector3 parentForward = playerCamera.transform.parent.forward;
                    Vector3 parentRight = playerCamera.transform.parent.right;
                    Vector3 parentUp = playerCamera.transform.parent.up;

                    Vector3 pushLocal = new Vector3(
                        Vector3.Dot(pushAmount, parentRight),
                        Vector3.Dot(pushAmount, parentUp),
                        Vector3.Dot(pushAmount, parentForward)
                    );

                    desiredLocalPos += pushLocal;
                }
            }
        }

        // Smooth the camera movement
        playerCamera.transform.localPosition = Vector3.SmoothDamp(
            playerCamera.transform.localPosition,
            desiredLocalPos,
            ref velocitySmoothing,
            1f / smoothDamp
        );
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (playerCamera == null)
            return;

        // Draw collision check sphere
        Gizmos.color = Color.yellow;
        Vector3 camPos = playerCamera.transform.position;
        Gizmos.DrawWireSphere(camPos, 0.25f);

        // Draw minimum distance sphere
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(camPos, 0.3f);
    }
#endif
}
