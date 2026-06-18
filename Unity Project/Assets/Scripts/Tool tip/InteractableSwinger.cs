using UnityEngine;

public class InteractableSwinger : MonoBehaviour
{
    private Transform visualTransform;
    private float activationDistance = 2.5f;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;
    private float speed = 6f;

    public void Setup(Transform visual, float dist)
    {
        visualTransform = visual;
        activationDistance = dist;
    }

    private void Start()
    {
        closedRotation = transform.localRotation;
        // Swing open 90 degrees around Y axis (horizontal swing)
        openRotation = closedRotation * Quaternion.Euler(0f, 90f, 0f);
    }

    private Camera GetActivePlayerCamera()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.gameObject.activeInHierarchy && cam.isActiveAndEnabled)
        {
            return cam;
        }

        Camera[] cameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera c in cameras)
        {
            if (c.name != "MinimapCamera" && c.gameObject.activeInHierarchy && c.isActiveAndEnabled)
            {
                return c;
            }
        }

        return null;
    }

    private void Update()
    {
        Camera activeCam = GetActivePlayerCamera();
        if (activeCam == null) return;

        // Calculate horizontal distance to player (ignoring Y difference to ensure it detects player passing close by)
        Vector3 playerPos = activeCam.transform.position;
        Vector3 hingePos = transform.position;
        playerPos.y = 0;
        hingePos.y = 0;

        float distance = Vector3.Distance(hingePos, playerPos);

        if (distance <= activationDistance)
        {
            isOpen = true;
        }
        else
        {
            isOpen = false;
        }

        // Smoothly rotate the hinge parent towards target rotation
        Quaternion targetRot = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * speed);
    }
}
