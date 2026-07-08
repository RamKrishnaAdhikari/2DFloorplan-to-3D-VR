using UnityEngine;

public class DoorController : MonoBehaviour
{

    [Header("Öffnungswinkel in Grad")]
    public float openAngle = 90f;

    [Header("Geschwindigkeit")]
    public float speed = 2f;

    private bool _isOpen = false;
    private float _currentAngle = 0f;
    private float _targetAngle  = 0f;
    private float _openDirection = 1f;
    private Camera _cam;
    
    public void ToggleDoor() => SetOpen(!_isOpen);

    void Start()
    {
        _cam = Camera.main;
    }
    
    public void SetOpen(bool open)
    {
        _isOpen = open;

        if (open)
        {
            // Richtung nur neu berechnen wenn Tür zu ist
            if (Mathf.Approximately(_currentAngle, 0f))
            {
                Vector3 toPlayer = transform.InverseTransformPoint(_cam.transform.position);
                _openDirection = toPlayer.z > 0 ? 1f : -1f;
                Debug.Log($"toPlayer lokal: {toPlayer}");
            }
            _targetAngle = openAngle * _openDirection;
        }
        else
        {
            _targetAngle = 0f;
        }
        
    }

    void Update()
    {
        if (Mathf.Approximately(_currentAngle, _targetAngle)) return;

        _currentAngle = Mathf.MoveTowards(_currentAngle, _targetAngle, speed * 60f * Time.deltaTime);
        
        transform.localRotation = Quaternion.Euler(0, _currentAngle, 0);
    }
}