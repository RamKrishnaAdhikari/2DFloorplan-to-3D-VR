using UnityEngine;

public class CollisionDebugger : MonoBehaviour
{
    [SerializeField] private bool showDebugInfo = true;

    void OnCollisionEnter(Collision collision)
    {
        if (showDebugInfo)
            Debug.Log($"[COLLISION] Player hit: {collision.gameObject.name}");
    }

    void OnCollisionStay(Collision collision)
    {
        // Collision is ongoing
    }

    void OnCollisionExit(Collision collision)
    {
        if (showDebugInfo)
            Debug.Log($"[COLLISION] Player left: {collision.gameObject.name}");
    }

    void OnTriggerEnter(Collider collision)
    {
        if (showDebugInfo)
            Debug.LogWarning($"[TRIGGER] Player entered trigger: {collision.gameObject.name} - This should not happen!");
    }

    [ContextMenu("Check Player Setup")]
    public void CheckPlayerSetup()
    {
        Debug.Log("=== PLAYER COLLISION DEBUG ===");

        Rigidbody rb = GetComponent<Rigidbody>();
        Debug.Log($"Rigidbody exists: {rb != null}");
        if (rb != null)
        {
            Debug.Log($"- UseGravity: {rb.useGravity}");
            Debug.Log($"- IsKinematic: {rb.isKinematic}");
            Debug.Log($"- Constraints: {rb.constraints}");
            Debug.Log($"- Collision Detection: {rb.collisionDetectionMode}");
            Debug.Log($"- Mass: {rb.mass}");
        }

        CapsuleCollider cap = GetComponent<CapsuleCollider>();
        Debug.Log($"CapsuleCollider exists: {cap != null}");
        if (cap != null)
        {
            Debug.Log($"- Height: {cap.height}");
            Debug.Log($"- Radius: {cap.radius}");
            Debug.Log($"- Center: {cap.center}");
            Debug.Log($"- IsTrigger: {cap.isTrigger}");
        }

        Camera cam = GetComponentInChildren<Camera>();
        Debug.Log($"Camera exists: {cam != null}");
        if (cam != null)
        {
            Debug.Log($"- Camera Position: {cam.transform.localPosition}");
        }

        Debug.Log("=== WALL SAMPLES ===");
        Collider[] walls = FindObjectsByType<Collider>(FindObjectsSortMode.None);
        int wallCount = 0;
        foreach (Collider wall in walls)
        {
            if (wall.name.Contains("wall") || wall.name.Contains("door") || wall.name.Contains("window"))
            {
                wallCount++;
                if (wallCount <= 3) // Show first 3
                {
                    Debug.Log($"Wall: {wall.gameObject.name}");
                    Debug.Log($"- IsTrigger: {wall.isTrigger}");
                    Debug.Log($"- Has Rigidbody: {wall.GetComponent<Rigidbody>() != null}");
                    Rigidbody wallRb = wall.GetComponent<Rigidbody>();
                    if (wallRb != null)
                    {
                        Debug.Log($"  - IsKinematic: {wallRb.isKinematic}");
                    }
                }
            }
        }
        Debug.Log($"Total walls/doors/windows: {wallCount}");
    }
}
