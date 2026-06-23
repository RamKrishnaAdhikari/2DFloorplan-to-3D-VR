using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class MinimapSystem : MonoBehaviour
{
    public static MinimapSystem Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawn()
    {
        if (Instance == null)
        {
            GameObject minimapGo = new GameObject("MinimapSystem_AutoSpawn");
            minimapGo.AddComponent<MinimapSystem>();
        }
    }

    private Camera minimapCamera;
    private RenderTexture minimapTexture;
    private GameObject minimapUIContainer;
    private RectTransform playerArrowRect;
    private ShadowQuality originalShadowQuality;
    
    private Material darkWallMaterial;
    private Material redDoorMaterial;
    private Material bluWindowMaterial;
    private Dictionary<Renderer, Material> originalMaterials = new Dictionary<Renderer, Material>();
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();

    // Custom HUD Colors
    private Color hudBgColor = new Color(0.094f, 0.094f, 0.102f, 0.85f); // #18181A (Zinc-900)
    private Color hudBorderColor = new Color(1f, 1f, 1f, 0.15f);        // Semi-transparent border
    private Color mapBgColor = new Color(0.047f, 0.063f, 0.125f, 1f);     // Blueprint dark blue
    private Color arrowColor = new Color(0f, 1f, 0.85f, 1f);             // Neon Cyan

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Camera.onPreRender -= OnMinimapPreRender;
            Camera.onPostRender -= OnMinimapPostRender;
            RestoreMaterials();
            if (darkWallMaterial != null)
                Destroy(darkWallMaterial);
            if (redDoorMaterial != null)
                Destroy(redDoorMaterial);
            if (bluWindowMaterial != null)
                Destroy(bluWindowMaterial);
            CleanupRenderTexture();
        }
    }

    private void Start()
    {
        SetupForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetupForCurrentScene();
    }

    private void SetupForCurrentScene()
    {
        // 1. Clean up old resources
        if (minimapUIContainer != null)
        {
            Destroy(minimapUIContainer);
            minimapUIContainer = null;
        }
        if (minimapCamera != null)
        {
            Camera.onPreRender -= OnMinimapPreRender;
            Camera.onPostRender -= OnMinimapPostRender;
            Destroy(minimapCamera.gameObject);
            minimapCamera = null;
        }
        CleanupRenderTexture();
        playerArrowRect = null;

        // 2. Ignore FilePickerScene
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "FilePickerScene")
        {
            Debug.Log("MinimapSystem: Skiped minimap creation in FilePickerScene");
            return;
        }

        // 3. Find canvas in current scene
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("MinimapSystem: No Canvas found. Creating a fallback HUD Canvas...");
            GameObject canvasGo = new GameObject("HUDCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            minimapUIContainer = canvasGo;
        }

        // 4. Create Camera and Render Texture
        CreateMinimapCamera();

        // 5. Create Canvas UI components
        CreateMinimapUI(canvas.transform);
    }

    private void CreateMinimapCamera()
    {
        // Create the camera GameObject
        GameObject camGo = new GameObject("MinimapCamera", typeof(Camera));
        camGo.transform.SetParent(this.transform);

        // Position above, looking down
        camGo.transform.position = new Vector3(0f, 50f, 0f);
        camGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        minimapCamera = camGo.GetComponent<Camera>();
        minimapCamera.orthographic = true;
        minimapCamera.orthographicSize = 10f; // Zoom size
        minimapCamera.nearClipPlane = 0.3f;
        minimapCamera.farClipPlane = 100f;
        minimapCamera.clearFlags = CameraClearFlags.SolidColor;
        minimapCamera.backgroundColor = mapBgColor;

        // Dynamically create a 256x256 Render Texture
        minimapTexture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
        minimapTexture.filterMode = FilterMode.Bilinear;
        minimapTexture.Create();

        // Direct output to render texture
        minimapCamera.targetTexture = minimapTexture;
        
        // Hook into camera events to disable shadows during minimap rendering
        Camera.onPreRender -= OnMinimapPreRender;
        Camera.onPreRender += OnMinimapPreRender;
        Camera.onPostRender -= OnMinimapPostRender;
        Camera.onPostRender += OnMinimapPostRender;
        
        Debug.Log("MinimapSystem: Minimap Camera and Render Texture created successfully");
    }

    private void OnMinimapPreRender(Camera cam)
    {
        if (cam == minimapCamera)
        {
            originalShadowQuality = QualitySettings.shadows;
            QualitySettings.shadows = ShadowQuality.Disable;
            
            // Swap materials for minimap visualization
            SwapMaterialsForMinimap();
        }
    }

    private void OnMinimapPostRender(Camera cam)
    {
        if (cam == minimapCamera)
        {
            QualitySettings.shadows = originalShadowQuality;
            
            // Restore original materials
            RestoreMaterials();
        }
    }

    private void SwapMaterialsForMinimap()
    {
        // Find FloorPlanGenerator to get wall height
        FloorPlanGenerator floorplanGen = FindFirstObjectByType<FloorPlanGenerator>();
        float wallHeight = floorplanGen != null ? floorplanGen.wallHeight : 2.8f; // Default to 2.8 if not found
        
        // Create materials if not already created
        if (darkWallMaterial == null)
        {
            darkWallMaterial = new Material(Shader.Find("Standard"));
            darkWallMaterial.color = new Color(0.1f, 0.1f, 0.1f, 1f); // Very dark gray
            darkWallMaterial.renderQueue = 2000; // Standard opaque
        }
        
        if (redDoorMaterial == null)
        {
            redDoorMaterial = new Material(Shader.Find("Standard"));
            redDoorMaterial.color = new Color(1f, 0.2f, 0.2f, 1f); // Red
            redDoorMaterial.SetFloat("_Glossiness", 0.3f); // Slight shine for visibility
            redDoorMaterial.renderQueue = 2500; // Render on top of walls
        }
        
        if (bluWindowMaterial == null)
        {
            bluWindowMaterial = new Material(Shader.Find("Standard"));
            bluWindowMaterial.color = new Color(0.2f, 0.6f, 1f, 1f); // Cyan/Light Blue
            bluWindowMaterial.SetFloat("_Glossiness", 0.5f); // More shine for windows
            bluWindowMaterial.renderQueue = 2501; // Render on top of doors too
        }

        originalMaterials.Clear();
        originalPositions.Clear();
        Renderer[] allRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        
        foreach (Renderer renderer in allRenderers)
        {
            if (renderer.CompareTag("wall"))
            {
                originalMaterials[renderer] = renderer.material;
                renderer.material = darkWallMaterial;
            }
            else if (renderer.CompareTag("door"))
            {
                originalMaterials[renderer] = renderer.material;
                renderer.material = redDoorMaterial;
                
                // Offset door upward by wall height so it appears on top
                Transform doorTransform = renderer.transform;
                originalPositions[doorTransform] = doorTransform.position;
                doorTransform.position += Vector3.up * wallHeight;
            }
            else if (renderer.CompareTag("window"))
            {
                originalMaterials[renderer] = renderer.material;
                renderer.material = bluWindowMaterial;
                
                // Offset window upward by wall height so it appears on top
                Transform windowTransform = renderer.transform;
                originalPositions[windowTransform] = windowTransform.position;
                windowTransform.position += Vector3.up * (wallHeight + 0.1f); // Slightly higher than doors
            }
        }
    }

    private void RestoreMaterials()
    {
        foreach (var kvp in originalMaterials)
        {
            if (kvp.Key != null)
            {
                kvp.Key.material = kvp.Value;
            }
        }
        originalMaterials.Clear();
        
        // Restore original positions
        foreach (var kvp in originalPositions)
        {
            if (kvp.Key != null)
            {
                kvp.Key.position = kvp.Value;
            }
        }
        originalPositions.Clear();
    }

    private void CreateMinimapUI(Transform parentCanvas)
    {
        // 1. Create Outline Border Panel (If not fallback canvas)
        if (minimapUIContainer == null)
        {
            minimapUIContainer = new GameObject("Minimap_BorderPanel", typeof(RectTransform));
            minimapUIContainer.transform.SetParent(parentCanvas, false);
        }
        else
        {
            // If it was created as Canvas, create outer border inside it
            if (minimapUIContainer.name == "HUDCanvas")
            {
                GameObject borderGo = new GameObject("Minimap_BorderPanel", typeof(RectTransform));
                borderGo.transform.SetParent(minimapUIContainer.transform, false);
                minimapUIContainer = borderGo;
            }
        }

        RectTransform borderRect = minimapUIContainer.GetComponent<RectTransform>();
        
        // Position at Top-Right
        borderRect.anchorMin = new Vector2(1f, 1f);
        borderRect.anchorMax = new Vector2(1f, 1f);
        borderRect.pivot = new Vector2(1f, 1f);
        borderRect.anchoredPosition = new Vector2(-20f, -20f); // offset from top-right corner
        borderRect.sizeDelta = new Vector2(184f, 184f); // Width=184, Height=184

        Image borderImg = minimapUIContainer.GetComponent<Image>();
        if (borderImg == null) borderImg = minimapUIContainer.AddComponent<Image>();
        borderImg.color = hudBorderColor;
        borderImg.raycastTarget = false;

        // 2. Create Inner Backdrop Panel (offset by 2px)
        GameObject mainPanel = new GameObject("Minimap_MainPanel", typeof(RectTransform));
        mainPanel.transform.SetParent(minimapUIContainer.transform, false);
        RectTransform mainRect = mainPanel.GetComponent<RectTransform>();
        mainRect.anchorMin = Vector2.zero;
        mainRect.anchorMax = Vector2.one;
        mainRect.offsetMin = new Vector2(2f, 2f);
        mainRect.offsetMax = new Vector2(-2f, -2f);

        Image mainImg = mainPanel.AddComponent<Image>();
        mainImg.color = hudBgColor;
        mainImg.raycastTarget = false;

        // 3. Create RawImage to render the Minimap Texture
        GameObject mapRenderGo = new GameObject("MapRender", typeof(RectTransform));
        mapRenderGo.transform.SetParent(mainPanel.transform, false);
        RectTransform mapRenderRect = mapRenderGo.GetComponent<RectTransform>();
        mapRenderRect.anchorMin = Vector2.zero;
        mapRenderRect.anchorMax = Vector2.one;
        mapRenderRect.offsetMin = new Vector2(2f, 2f);
        mapRenderRect.offsetMax = new Vector2(-2f, -2f);

        RawImage mapRawImg = mapRenderGo.AddComponent<RawImage>();
        mapRawImg.texture = minimapTexture;
        mapRawImg.raycastTarget = false;

        // 4. Create Player Arrow Indicator in Center of Map
        GameObject arrowGo = new GameObject("PlayerArrow", typeof(RectTransform));
        arrowGo.transform.SetParent(mainPanel.transform, false);
        playerArrowRect = arrowGo.GetComponent<RectTransform>();
        playerArrowRect.anchorMin = new Vector2(0.5f, 0.5f);
        playerArrowRect.anchorMax = new Vector2(0.5f, 0.5f);
        playerArrowRect.pivot = new Vector2(0.5f, 0.5f);
        playerArrowRect.anchoredPosition = Vector2.zero;
        playerArrowRect.sizeDelta = new Vector2(30f, 30f);

        TextMeshProUGUI arrowText = arrowGo.AddComponent<TextMeshProUGUI>();
        arrowText.text = "▲";
        arrowText.fontSize = 18f;
        arrowText.color = arrowColor;
        arrowText.alignment = TextAlignmentOptions.Center;
        arrowText.fontStyle = FontStyles.Bold;
        arrowText.raycastTarget = false;

        // Force TMPro font asset lookup
        if (TMP_Settings.defaultFontAsset != null)
        {
            arrowText.font = TMP_Settings.defaultFontAsset;
        }
    }

    private Camera GetActivePlayerCamera()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.gameObject.activeInHierarchy && cam.isActiveAndEnabled && cam != minimapCamera)
        {
            return cam;
        }

        Camera[] cameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera c in cameras)
        {
            if (c != minimapCamera && c.gameObject.activeInHierarchy && c.isActiveAndEnabled)
            {
                return c;
            }
        }

        return null;
    }

    private void Update()
    {
        // 1. Follow Player position and rotate arrow
        Camera activeCam = GetActivePlayerCamera();
        if (activeCam != null && minimapCamera != null && playerArrowRect != null)
        {
            Transform mainCamTransform = activeCam.transform;
            Vector3 targetPos = mainCamTransform.position;
            
            // Camera stays high above player, following X & Z
            minimapCamera.transform.position = new Vector3(targetPos.x, targetPos.y + 50f, targetPos.z);

            // Rotate the player arrow to match player's Y viewing rotation
            float targetRotationY = mainCamTransform.eulerAngles.y;
            playerArrowRect.localRotation = Quaternion.Euler(0f, 0f, -targetRotationY);
        }

        // 2. Zoom interaction (scroll wheel)
        if (minimapCamera != null && !SettingsUI.IsSettingsOpen())
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0f)
            {
                // Adjust camera orthographic size
                minimapCamera.orthographicSize = Mathf.Clamp(minimapCamera.orthographicSize - scroll * 4f, 4f, 30f);
            }
        }
    }

    private void CleanupRenderTexture()
    {
        if (minimapTexture != null)
        {
            if (minimapTexture.IsCreated())
            {
                minimapTexture.Release();
            }
            Destroy(minimapTexture);
            minimapTexture = null;
        }
    }
}
