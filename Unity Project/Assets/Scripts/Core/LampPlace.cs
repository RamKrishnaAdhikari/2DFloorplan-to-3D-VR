using UnityEngine;

public class LampPlace : MonoBehaviour
{
    [SerializeField] private GameObject[] lampPrefabs;
    private GameObject[] roofs;

    void OnEnable()
    {
        FloorPlanGenerator.OnStartFinished += onFloorPlanGenerated;
    }

    void OnDisable()
    {
        FloorPlanGenerator.OnStartFinished -= onFloorPlanGenerated;
    }
    
    void onFloorPlanGenerated()
    {
        roofs = GameObject.FindGameObjectsWithTag("roof");
        foreach(GameObject roof in roofs)
        {
            PlaceLampInRoom(roof);
        }
    }

    void PlaceLampInRoom(GameObject roof)
    {
        Transform parentTransform = roof.transform.parent;
        if (parentTransform == null) return;

        int randomIndex = UnityEngine.Random.Range(0, lampPrefabs.Length);
        GameObject lampPrefab = lampPrefabs[randomIndex];
        
        GameObject lamp = Instantiate(lampPrefab, parentTransform);

        // update position and scale dynamically at runtime
        LampFollower follower = lamp.AddComponent<LampFollower>();
        follower.target = roof.transform;
        follower.prefabScale = lampPrefab.transform.localScale;

        // Determine multiplier and Y-offset based on prefab name
        float scaleMultiplier = 50f;
        float worldYOffset = 0.05f;
        if (lampPrefab.name.Contains("Small_roof_lamp"))
        {
            scaleMultiplier = 200f;
            worldYOffset = 0.6f; // prevent clipping
        }
        else if (lampPrefab.name.Contains("Large_round_lamp"))
        {
            scaleMultiplier = 30f;
            worldYOffset = 0.00f;
        }
        follower.scaleMultiplier = scaleMultiplier;
        
        float roofScaleY = roof.transform.localScale.y;
        float localYOffset = -0.5f - (worldYOffset / (roofScaleY != 0 ? roofScaleY : 1f));
        follower.offset = new Vector3(0f, localYOffset, 0f);
    }
}

public class LampFollower : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    public Vector3 prefabScale;
    public float scaleMultiplier = 50f;

    void LateUpdate()
    {
        if (target != null && target.parent != null)
        {
            // Align position and rotation in world space
            transform.position = target.TransformPoint(offset);
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            // Retrieve parent local scale
            Transform parentTransform = target.parent;
            Vector3 parentLocalScale = parentTransform.localScale;
            float px = parentLocalScale.x != 0 ? parentLocalScale.x : 1f;
            float py = parentLocalScale.y != 0 ? parentLocalScale.y : 1f;
            float pz = parentLocalScale.z != 0 ? parentLocalScale.z : 1f;

            transform.localScale = new Vector3(
                prefabScale.x * scaleMultiplier,
                prefabScale.y * scaleMultiplier,
                (prefabScale.z * scaleMultiplier * px) / py
            );
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
