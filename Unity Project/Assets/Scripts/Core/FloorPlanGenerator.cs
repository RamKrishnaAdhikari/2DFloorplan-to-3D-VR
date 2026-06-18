using System.IO;
using UnityEngine;

[System.Serializable]
public class FloorplanItem
{
    public string type;
    public string subtype;
    public int minX;
    public int maxX;
    public int minY;
    public int maxY;
    public int[] points; // Kept for backwards compatibility during transition
}

[System.Serializable]
public class FloorplanRoom
{
    public string room_type;
    public int minX;
    public int maxX;
    public int minY;
    public int maxY;
}

[System.Serializable]
public class FloorplanData
{
    public FloorplanItem[] items;
    public FloorplanRoom[] rooms;
}

public class FloorPlanGenerator : MonoBehaviour
{
    [Header("Datenquelle (Leer lassen um runtime file zu bestimmen)")]
    [Tooltip("Ziehe hier die .json Datei aus dem Projektfenster hinein")]
    public TextAsset jsonFile;
    private string jsonText;
    
    [Header("Skalierung (Pixel zu Meter)")]
    [Tooltip("Slider zum Skalieren des Grundrisses in Echtzeit")]
    [Range(0.001f, 0.1f)]
    public float scale = 0.02f; //50 Pixel = 1 Meter (increased from 0.01)

    [Header("Wandhöhe (in Metern)")]
    public float wallHeight = 2.8f;

    private string path;

    void Awake()
    {
        path = Path.Combine(Application.persistentDataPath, "floorplan.json");
    }
    void Start()
    {
        if (jsonFile == null)
        {
            Debug.Log($"jsonFile wurde leer gelassen. Suche in {Path.Combine(Application.persistentDataPath,"floorplan.json")}");
            
            if (File.Exists(path))
            {
                jsonText = File.ReadAllText(path);
                Debug.Log($"Used json: {jsonText}");
            }
            else
                Debug.LogError($"Couldn't find {path}");
        }
        else
            jsonText = jsonFile.text;

        FloorplanData data = JsonUtility.FromJson<FloorplanData>(jsonText);
        Generate3D(data);
    }

    void Generate3D(FloorplanData data)
    {
        // Generate items (walls, windows, doors)
        foreach (var item in data.items)
        {
            if (item == null) continue;

            // Use new structure: minX, maxX, minY, maxY
            float width = item.maxX - item.minX;
            float depth = item.maxY - item.minY;
            float centerX = item.minX + width / 2f; //centerpoint

            // y-axis to z-axis in 3D
            float centerZ = -(item.minY + depth / 2f);

            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.transform.parent = this.transform; //parent for scale slider
            obj.name = item.type;

            // Add tags: type tag
            obj.tag = item.type;

            float currentHeight = wallHeight;
            float yPos = currentHeight / 2f;
            Color color = Color.white;

            // color and height based on type
            if (item.type == "wall")
            {
                color = Color.gray;
            }
            else if (item.type == "window")
            {
                color = new Color(0.2f, 0.6f, 1f);
                currentHeight = wallHeight * 0.4f; // window is more flat
                yPos = wallHeight * 0.5f;          // center of wall
            }
            else if (item.type == "door")
            {
                color = new Color(1f, 0.3f, 0.3f);
                currentHeight = wallHeight * 0.75f;
                yPos = currentHeight / 2f;
            }

            // transform pixel dimensions to world units (meters) and position
            obj.transform.localScale = new Vector3(width, currentHeight, depth);
            obj.transform.localPosition = new Vector3(centerX, yPos, centerZ);

            obj.GetComponent<Renderer>().material.color = color;

            // Add Rigidbody for proper collision
            Rigidbody rb = obj.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            // Ensure BoxCollider is properly configured
            BoxCollider collider = obj.GetComponent<BoxCollider>();
            if (collider != null)
            {
                collider.center = Vector3.zero;
                collider.size = Vector3.one; // Size is handled by localScale
                collider.isTrigger = false; // Make sure it's NOT a trigger
            }

            // Remove any Collider components that are triggers
            Collider[] allColliders = obj.GetComponents<Collider>();
            foreach (Collider col in allColliders)
            {
                if (col != collider && col.isTrigger)
                {
                    DestroyImmediate(col);
                }
            }
        }

        // Generate rooms (if available in JSON)
        if (data.rooms != null)
        {
            foreach (var room in data.rooms)
            {
                if (room == null) continue;

                float width = room.maxX - room.minX;
                float depth = room.maxY - room.minY;
                float centerX = room.minX + width / 2f;
                float centerZ = -(room.minY + depth / 2f);

                GameObject roomObj = new GameObject(room.room_type);
                roomObj.transform.parent = this.transform;
                roomObj.transform.localPosition = new Vector3(centerX, 0, centerZ);
                roomObj.transform.localScale = new Vector3(width, 0.1f, depth);

                // Add room tag
                roomObj.tag = room.room_type;

                // Add a simple renderer for visualization
                MeshFilter mf = roomObj.AddComponent<MeshFilter>();
                MeshRenderer mr = roomObj.AddComponent<MeshRenderer>();
                mr.material = new Material(Shader.Find("Standard"));
                
                // Color code rooms
                Color roomColor = Color.white;
                switch (room.room_type)
                {
                    case "kitchen": roomColor = new Color(1f, 0.8f, 0f); break;
                    case "living_room": roomColor = new Color(0.8f, 0.6f, 0.4f); break;
                    case "bedroom": roomColor = new Color(0.7f, 0.7f, 1f); break;
                    case "bath": roomColor = new Color(0.4f, 0.8f, 1f); break;
                    default: roomColor = new Color(0.9f, 0.9f, 0.9f); break;
                }
                mr.material.color = roomColor;
            }
        }
    }

    void Update()
    {
        // scale but keep height
        transform.localScale = new Vector3(scale, 1, scale);
    }
}
