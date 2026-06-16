using UnityEngine;
using UnityEngine.EventSystems;

public class UIClickDebugger : MonoBehaviour
{
    private void Update()
    {
        // Test if ANY UI element is being hovered
        if (EventSystem.current != null)
        {
            GameObject hoveredObject = EventSystem.current.currentSelectedGameObject;
            
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log($"=== MOUSE CLICKED ===");
                Debug.Log($"Currently Selected UI: {(hoveredObject != null ? hoveredObject.name : "NONE")}");
                
                // Try raycasting
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = Input.mousePosition;
                
                var raycastResults = new System.Collections.Generic.List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, raycastResults);
                
                Debug.Log($"Raycast hit {raycastResults.Count} UI elements:");
                foreach (var result in raycastResults)
                {
                    Debug.Log($"  - {result.gameObject.name} (Canvas: {result.gameObject.GetComponentInParent<Canvas>()?.name})");
                }
                
                if (raycastResults.Count == 0)
                {
                    Debug.LogError("NO UI ELEMENTS HIT BY RAYCAST!");
                }
            }
        }
        else
        {
            Debug.LogError("EventSystem.current is NULL!");
        }
    }
}
