using System.IO;
using UnityEngine;

[System.Serializable]
public class FloorplanItem
{
    public string type;
    public int[] points;
}

[System.Serializable]
public class FloorplanData
{
    public FloorplanItem[] items;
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
        foreach (var item in data.items)
        {
            // Bounding-Box
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;

            for (int i = 0; i < 4; i++)
            {
                float px = item.points[i * 2];
                float py = item.points[i * 2 + 1];
                if (px < minX) minX = px;
                if (px > maxX) maxX = px;
                if (py < minY) minY = py;
                if (py > maxY) maxY = py;
            }

            float width = maxX - minX;
            float depth = maxY - minY;
            float centerX = minX + width / 2f; //centerpoint

            // y-axis to z-axis in 3D
            float centerZ = -(minY + depth / 2f);

            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.transform.parent = this.transform; //parent for scale slider
            obj.name = item.type;

            // Add tag to the object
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
    }

    void Update()
    {
        // scale but keep height
        transform.localScale = new Vector3(scale, 1, scale);
    }
}
