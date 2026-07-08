using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("Interaktion")]
    public float interactRange = 3f;
    public float interactAngle = 30f; // Max. Winkel zwischen Blickrichtung und Tür

    private DoorController _door;
    private Camera _cam;

    void Awake()
    {
        _door = GetComponent<DoorController>();
        _cam  = Camera.main;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (!IsLookingAtDoor()) return;

        _door.ToggleDoor();
    }

    bool IsLookingAtDoor()
    {
        Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange)) return false;
        
        return hit.transform.IsChildOf(transform) || hit.transform == transform;
    }
}