using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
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
    private UniversalAdditionalCameraData minimapAdditionalCameraData;
    private RenderTexture minimapTexture;
    private GameObject minimapUIContainer;
    private RectTransform playerArrowRect;
    private RectTransform parentCanvasRect;
    private UnityEngine.ShadowQuality originalShadowQuality;
    private bool originalRenderShadows = true;
    private bool minimapExpanded = false;
    private CanvasGroup minimapCanvasGroup;
    private Vector2 minimapDragStart;
    private bool isDraggingMinimap = false;
    private CursorLockMode originalCursorLockState;
    private bool originalCursorVisibility;

    [Header("Minimap Camera Settings")]
    [SerializeField] [Range(1f, 200f)] private float collapsedCameraHeight = 50f;
    [SerializeField] [Range(1f, 200f)] private float expandedCameraHeight = 70f;
    [SerializeField] [Range(1f, 100f)] private float defaultOrthographicSize = 10f;
    [SerializeField] [Range(1f, 100f)] private float expandedOrthographicSize = 20f;

    [Header("Minimap Zoom Settings")]
    [SerializeField] [Range(0.5f, 10f)] private float collapsedZoomStep = 1.5f;
    [SerializeField] [Range(1f, 100f)] private float collapsedZoomMin = 1f;
    [SerializeField] [Range(1f, 100f)] private float collapsedZoomMax = 3.7f;
    [SerializeField] [Range(0.5f, 10f)] private float expandedZoomStep = 2f;
    [SerializeField] [Range(1f, 100f)] private float expandedZoomMin = 5f;
    [SerializeField] [Range(1f, 100f)] private float expandedZoomMax = 60f;

    [Header("Minimap Size Settings")]
    [SerializeField] [Range(0.05f, 1f)] private float collapsedSizeRatio = 0.15f;
    [SerializeField] [Range(0.2f, 1f)] private float expandedSizeRatio = 0.9f;
    [SerializeField] [Range(40f, 1000f)] private float minimapMinSize = 87f;
    [SerializeField] [Range(100f, 2000f)] private float minimapMaxSize = 775f;
    [SerializeField] [Range(0f, 200f)] private float minimapPadding = 33f;

    [Header("Minimap Render Settings")]
    [SerializeField] private int renderTextureWidth = 512;
    [SerializeField] private int renderTextureHeight = 512;
    [SerializeField] private FilterMode renderTextureFilterMode = FilterMode.Bilinear;
    [SerializeField] private bool renderTextureUseMipMaps = false;
    [SerializeField] private int renderTextureAntiAliasing = 1;

    [Header("VR Smartwatch Settings")]
    [SerializeField] private string vrSceneName = "MainVRScene";
    [SerializeField] private string wristAnchorName = "Left Controller";
    [SerializeField] private Vector3 wristLocalPosition = new Vector3(0f, 0.03f, 0.06f);
    [SerializeField] private Vector3 wristLocalEulerAngles = new Vector3(90f, 0f, 0f);
    [SerializeField] private float smartwatchCanvasScale = 0.0012f;
    [SerializeField] private Vector2 smartwatchCanvasSize = new Vector2(300f, 300f);

    private bool isVRScene = false;
    private Transform wristAnchor;

    private float currentCollapsedZoom;
    private float currentExpandedZoom;
    private float lastCanvasSizeReference = -1f;
    
    private Material darkWallMaterial;
    private Material redDoorMaterial;
    private Material bluWindowMaterial;
    private Dictionary<Renderer, Material> originalMaterials = new Dictionary<Renderer, Material>();
    private Dictionary<Renderer, ShadowCastingMode> originalShadowCastingModes = new Dictionary<Renderer, ShadowCastingMode>();
    private Dictionary<Renderer, bool> originalReceiveShadows = new Dictionary<Renderer, bool>();
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();
    private int minimapDoorEntryLayer = -1;
    private List<Renderer> disabledRoofRenderers = new List<Renderer>();
    private readonly string[] minimapExcludedObjectNames = { "small_roof_lamp", "large_round_lamp", "classic_fluorescent_lamp" };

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
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
        RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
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
        parentCanvasRect = null;

        // 2. Ignore FilePickerScene
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "FilePickerScene")
        {
            Debug.Log("MinimapSystem: Skiped minimap creation in FilePickerScene");
            return;
        }

        // 2b. Detect VR scene -> minimap becomes a wrist-mounted smartwatch instead of a screen HUD
        isVRScene = sceneName == vrSceneName;
        wristAnchor = null;

        Canvas canvas;

        if (isVRScene)
        {
            // Always build a dedicated World Space canvas for the smartwatch.
            // Screen Space Overlay canvases are never rendered to the HMD, so we don't reuse any existing UI canvas here.
            GameObject canvasGo = new GameObject("Minimap_SmartwatchCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = smartwatchCanvasSize;

            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            // minimapUIContainer stays null here on purpose so CreateMinimapUI() builds
            // a fresh border panel as a child of this canvas (same path as the "existing canvas found" case below).
        }
        else
        {
            // 3. Find canvas in current scene
            canvas = FindFirstObjectByType<Canvas>();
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
        }

        // 4. Create Camera and Render Texture
        CreateMinimapCamera();

        // 5. Create Canvas UI components
        CreateMinimapUI(canvas.transform);

        // 6. In VR, mount the finished canvas onto the wrist controller
        if (isVRScene)
        {
            AttachToWrist(canvas.transform);
        }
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
        currentCollapsedZoom = defaultOrthographicSize;
        currentExpandedZoom = expandedOrthographicSize;
        minimapCamera.orthographicSize = currentCollapsedZoom;
        minimapCamera.nearClipPlane = 0.3f;
        minimapCamera.farClipPlane = 100f;
        minimapCamera.clearFlags = CameraClearFlags.SolidColor;
        minimapCamera.backgroundColor = mapBgColor;

        minimapAdditionalCameraData = minimapCamera.GetComponent<UniversalAdditionalCameraData>();
        if (minimapAdditionalCameraData == null)
        {
            minimapAdditionalCameraData = minimapCamera.gameObject.AddComponent<UniversalAdditionalCameraData>();
        }

        // Dynamically create a high-resolution Render Texture for a crisp minimap
        minimapTexture = new RenderTexture(renderTextureWidth, renderTextureHeight, 16, RenderTextureFormat.ARGB32);
        minimapTexture.filterMode = renderTextureFilterMode;
        minimapTexture.useMipMap = renderTextureUseMipMaps;
        minimapTexture.antiAliasing = renderTextureAntiAliasing;
        minimapTexture.Create();

        // Direct output to render texture
        minimapCamera.targetTexture = minimapTexture;

        EnsureMinimapDoorEntryLayer();
        ConfigureCameraCullingMasks();
        
        // Hook into camera events to disable shadows during minimap rendering
        Camera.onPreRender -= OnMinimapPreRender;
        Camera.onPreRender += OnMinimapPreRender;
        Camera.onPostRender -= OnMinimapPostRender;
        Camera.onPostRender += OnMinimapPostRender;
        
        ApplyCameraSettings();
        Debug.Log("MinimapSystem: Minimap Camera and Render Texture created successfully");
    }

    private void AttachToWrist(Transform canvasTransform)
    {
        wristAnchor = FindWristAnchor();

        if (wristAnchor == null)
        {
            Debug.LogWarning($"MinimapSystem: Could not find wrist anchor '{wristAnchorName}' in scene '{SceneManager.GetActiveScene().name}'. Smartwatch canvas will stay unparented at the world origin.");
            return;
        }

        canvasTransform.SetParent(wristAnchor, false);
        canvasTransform.localPosition = wristLocalPosition;
        canvasTransform.localRotation = Quaternion.Euler(wristLocalEulerAngles);
        canvasTransform.localScale = Vector3.one * smartwatchCanvasScale;

        Debug.Log($"MinimapSystem: Smartwatch canvas attached to '{wristAnchor.name}'");
    }

    private Transform FindWristAnchor()
    {
        GameObject anchorGo = GameObject.Find(wristAnchorName);
        if (anchorGo != null)
            return anchorGo.transform;

        // Fallback: search inactive/nested objects too, in case the controller hierarchy isn't at scene root
        Transform[] allTransforms = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Transform t in allTransforms)
        {
            if (t.name == wristAnchorName)
                return t;
        }

        return null;
    }

    private void ApplyCameraSettings()
    {
        if (minimapCamera == null)
            return;

        if (minimapExpanded)
        {
            currentExpandedZoom = Mathf.Clamp(currentExpandedZoom, expandedZoomMin, expandedZoomMax);
            minimapCamera.orthographicSize = currentExpandedZoom;
            Vector3 currentPos = minimapCamera.transform.position;
            minimapCamera.transform.position = new Vector3(currentPos.x, expandedCameraHeight, currentPos.z);
        }
        else
        {
            currentCollapsedZoom = Mathf.Clamp(currentCollapsedZoom, collapsedZoomMin, collapsedZoomMax);
            minimapCamera.orthographicSize = currentCollapsedZoom;
        }
    }

    private void OnValidate()
    {
        collapsedCameraHeight = Mathf.Max(1f, collapsedCameraHeight);
        expandedCameraHeight = Mathf.Max(collapsedCameraHeight, expandedCameraHeight);
        defaultOrthographicSize = Mathf.Max(1f, defaultOrthographicSize);
        expandedOrthographicSize = Mathf.Max(defaultOrthographicSize, expandedOrthographicSize);
        collapsedZoomStep = Mathf.Max(0.5f, collapsedZoomStep);
        expandedZoomStep = Mathf.Max(0.5f, expandedZoomStep);
        collapsedZoomMin = Mathf.Clamp(collapsedZoomMin, 1f, collapsedZoomMax);
        collapsedZoomMax = Mathf.Max(collapsedZoomMin, collapsedZoomMax);
        expandedZoomMin = Mathf.Clamp(expandedZoomMin, 1f, expandedZoomMax);
        expandedZoomMax = Mathf.Max(expandedZoomMin, expandedZoomMax);

        if (Application.isPlaying && minimapCamera != null)
        {
            ApplyCameraSettings();
        }
    }

    private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
    {
        if (cam == minimapCamera)
        {
            ApplyMinimapRenderOverrides();
        }
    }

    private void OnEndCameraRendering(ScriptableRenderContext context, Camera cam)
    {
        if (cam == minimapCamera)
        {
            RestoreMinimapRenderOverrides();
        }
    }

    private void OnMinimapPreRender(Camera cam)
    {
        if (cam == minimapCamera)
        {
            ApplyMinimapRenderOverrides();
        }
    }

    private void OnMinimapPostRender(Camera cam)
    {
        if (cam == minimapCamera)
        {
            RestoreMinimapRenderOverrides();
        }
    }

    private void ApplyMinimapRenderOverrides()
    {
        originalShadowQuality = QualitySettings.shadows;
        originalRenderShadows = minimapAdditionalCameraData != null ? minimapAdditionalCameraData.renderShadows : true;

        QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
        if (minimapAdditionalCameraData != null)
        {
            minimapAdditionalCameraData.renderShadows = false;
        }

        SwapMaterialsForMinimap();
    }

    private void RestoreMinimapRenderOverrides()
    {
        QualitySettings.shadows = originalShadowQuality;
        if (minimapAdditionalCameraData != null)
        {
            minimapAdditionalCameraData.renderShadows = originalRenderShadows;
        }
        RestoreMaterials();
    }

    private void SwapMaterialsForMinimap()
    {
        // Find FloorPlanGenerator to get wall height
        FloorPlanGenerator floorplanGen = FindFirstObjectByType<FloorPlanGenerator>();
        float wallHeight = floorplanGen != null ? floorplanGen.wallHeight : 2.8f; // Default to 2.8 if not found

        Shader minimapShader = Shader.Find("Universal Render Pipeline/Lit");
        if (minimapShader == null)
        {
            minimapShader = Shader.Find("Standard");
        }

        // Create materials if not already created
        if (darkWallMaterial == null && minimapShader != null)
        {
            darkWallMaterial = new Material(minimapShader);
            ApplyMaterialColor(darkWallMaterial, new Color(0.1f, 0.1f, 0.1f, 1f)); // Very dark gray
            ApplyMaterialSmoothness(darkWallMaterial, 0f);
            darkWallMaterial.renderQueue = 2000; // Standard opaque
        }

        if (redDoorMaterial == null && minimapShader != null)
        {
            redDoorMaterial = new Material(minimapShader);
            ApplyMaterialColor(redDoorMaterial, new Color(1f, 0.2f, 0.2f, 1f)); // Red
            ApplyMaterialSmoothness(redDoorMaterial, 0.3f); // Slight shine for visibility
            redDoorMaterial.renderQueue = 2500; // Render on top of walls
        }

        if (bluWindowMaterial == null && minimapShader != null)
        {
            bluWindowMaterial = new Material(minimapShader);
            ApplyMaterialColor(bluWindowMaterial, new Color(0.2f, 0.6f, 1f, 1f)); // Cyan/Light Blue
            ApplyMaterialSmoothness(bluWindowMaterial, 0.5f); // More shine for windows
            bluWindowMaterial.renderQueue = 2501; // Render on top of doors too
        }

        originalMaterials.Clear();
        originalShadowCastingModes.Clear();
        originalReceiveShadows.Clear();
        originalPositions.Clear();
        Renderer[] allRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        
        disabledRoofRenderers.Clear();
        foreach (Renderer renderer in allRenderers)
        {
            if (renderer.name.EndsWith("_roof") || ShouldHideRendererForMinimap(renderer))
            {
                if (renderer.enabled)
                {
                    renderer.enabled = false;
                    disabledRoofRenderers.Add(renderer);
                }
                continue;
            }

            if (renderer.CompareTag("wall"))
            {
                originalMaterials[renderer] = renderer.material;
                originalShadowCastingModes[renderer] = renderer.shadowCastingMode;
                originalReceiveShadows[renderer] = renderer.receiveShadows;
                renderer.material = darkWallMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            else if (renderer.CompareTag("door_entrypoint"))
            {
                originalMaterials[renderer] = renderer.material;
                originalShadowCastingModes[renderer] = renderer.shadowCastingMode;
                originalReceiveShadows[renderer] = renderer.receiveShadows;
                renderer.material = redDoorMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                Transform entryTransform = renderer.transform;
                originalPositions[entryTransform] = entryTransform.position;
                entryTransform.position += Vector3.up * (wallHeight + 0.1f);
            }
            else if (renderer.CompareTag("window"))
            {
                originalMaterials[renderer] = renderer.material;
                originalShadowCastingModes[renderer] = renderer.shadowCastingMode;
                originalReceiveShadows[renderer] = renderer.receiveShadows;
                renderer.material = bluWindowMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                
                // Offset window upward by wall height so it appears on top
                Transform windowTransform = renderer.transform;
                originalPositions[windowTransform] = windowTransform.position;
                windowTransform.position += Vector3.up * (wallHeight + 0.1f); // Slightly higher than doors
            }
        }
    }

    private bool ShouldHideRendererForMinimap(Renderer renderer)
    {
        if (renderer == null)
            return false;

        Transform current = renderer.transform;
        while (current != null)
        {
            if (ContainsExcludedMinimapName(current.name))
                return true;

            current = current.parent;
        }

        return false;
    }

    private bool ContainsExcludedMinimapName(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
            return false;

        string normalizedName = objectName.ToLowerInvariant();
        foreach (string excludedName in minimapExcludedObjectNames)
        {
            if (normalizedName.Contains(excludedName))
                return true;
        }

        return false;
    }

    private void ApplyMaterialColor(Material material, Color color)
    {
        if (material == null)
            return;

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }
        else
        {
            material.color = color;
        }
    }

    private void ApplyMaterialSmoothness(Material material, float smoothness)
    {
        if (material == null)
            return;

        if (material.HasProperty("_Smoothness"))
        {
            material.SetFloat("_Smoothness", smoothness);
        }
        else if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", smoothness);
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

        foreach (var kvp in originalShadowCastingModes)
        {
            if (kvp.Key != null)
            {
                kvp.Key.shadowCastingMode = kvp.Value;
            }
        }
        originalShadowCastingModes.Clear();

        foreach (var kvp in originalReceiveShadows)
        {
            if (kvp.Key != null)
            {
                kvp.Key.receiveShadows = kvp.Value;
            }
        }
        originalReceiveShadows.Clear();
        
        // Restore original positions
        foreach (var kvp in originalPositions)
        {
            if (kvp.Key != null)
            {
                kvp.Key.position = kvp.Value;
            }
        }
        originalPositions.Clear();

        // Restore roof renderers
        foreach (Renderer renderer in disabledRoofRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = true;
            }
        }
        disabledRoofRenderers.Clear();
    }

    private void EnsureMinimapDoorEntryLayer()
    {
        minimapDoorEntryLayer = LayerMask.NameToLayer("MinimapDoorEntrypoint");
        if (minimapDoorEntryLayer < 0)
            minimapDoorEntryLayer = 31;
    }

    private void ConfigureCameraCullingMasks()
    {
        if (minimapDoorEntryLayer < 0)
            EnsureMinimapDoorEntryLayer();

        int entryLayerMask = 1 << minimapDoorEntryLayer;
        foreach (Camera cam in Camera.allCameras)
        {
            if (cam == null)
                continue;

            if (cam == minimapCamera)
                cam.cullingMask |= entryLayerMask;
            else
                cam.cullingMask &= ~entryLayerMask;
        }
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
        parentCanvasRect = parentCanvas != null ? parentCanvas.GetComponent<RectTransform>() : null;
        if (parentCanvasRect == null && parentCanvas != null)
        {
            parentCanvasRect = parentCanvas as RectTransform;
        }

        // Position at Top-Right by default
        borderRect.anchorMin = new Vector2(1f, 1f);
        borderRect.anchorMax = new Vector2(1f, 1f);
        borderRect.pivot = new Vector2(1f, 1f);
        borderRect.anchoredPosition = new Vector2(-20f, -20f); // offset from top-right corner
        UpdateMinimapSize();

        Image borderImg = minimapUIContainer.GetComponent<Image>();
        if (borderImg == null) borderImg = minimapUIContainer.AddComponent<Image>();
        borderImg.color = hudBorderColor;
        borderImg.raycastTarget = false;
        
        // Add CanvasGroup for visibility control
        minimapCanvasGroup = minimapUIContainer.GetComponent<CanvasGroup>();
        if (minimapCanvasGroup == null)
        {
            minimapCanvasGroup = minimapUIContainer.AddComponent<CanvasGroup>();
        }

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
        mapRawImg.color = Color.white;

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
        if (parentCanvasRect != null)
        {
            float canvasWidth = parentCanvasRect.rect.width;
            float canvasHeight = parentCanvasRect.rect.height;
            if (canvasWidth > 0f && canvasHeight > 0f)
            {
                float currentMinSize = Mathf.Min(canvasWidth, canvasHeight);
                if (currentMinSize != lastCanvasSizeReference)
                {
                    UpdateMinimapSize();
                    lastCanvasSizeReference = currentMinSize;
                }
            }
        }

        // 1. Toggle minimap expand/collapse with M key (desktop/FPV only - the smartwatch has no expand state)
        if (!isVRScene && Input.GetKeyDown(KeyCode.M) && !SettingsUI.IsSettingsOpen())
        {
            minimapExpanded = !minimapExpanded;
            UpdateMinimapSize();
            if (minimapExpanded)
                OnMinimapExpanded();
            else
                OnMinimapCollapsed();
        }

        // 2. Hide/Show minimap based on settings UI
        if (minimapCanvasGroup != null)
        {
            minimapCanvasGroup.alpha = SettingsUI.IsSettingsOpen() ? 0f : 1f;
            minimapCanvasGroup.blocksRaycasts = !SettingsUI.IsSettingsOpen();
        }

        // 3. ONLY update camera position when minimap is NOT expanded
        if (!minimapExpanded)
        {
            // Follow Player position and rotate arrow
            Camera activeCam = GetActivePlayerCamera();
            if (activeCam != null && minimapCamera != null && playerArrowRect != null)
            {
                Transform mainCamTransform = activeCam.transform;
                Vector3 targetPos = mainCamTransform.position;
                
                // Camera stays high above player, following X & Z
                minimapCamera.transform.position = new Vector3(targetPos.x, targetPos.y + collapsedCameraHeight, targetPos.z);

                // Rotate the player arrow to match player's Y viewing rotation
                float targetRotationY = mainCamTransform.eulerAngles.y;
                playerArrowRect.localRotation = Quaternion.Euler(0f, 0f, -targetRotationY);
            }
        }
        else
        {
            // When expanded, handle minimap-specific controls
            HandleMinimapZoom();
            HandleMinimapDragging();
        }
    }

    private void OnMinimapExpanded()
    {
        // Save current cursor state
        originalCursorLockState = Cursor.lockState;
        originalCursorVisibility = Cursor.visible;
        
        // Unlock cursor for minimap interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ApplyCameraSettings();

        // Hide player arrow when expanded
        if (playerArrowRect != null)
            playerArrowRect.gameObject.SetActive(false);
    }

    private void OnMinimapCollapsed()
    {
        // Restore cursor state
        Cursor.lockState = originalCursorLockState;
        Cursor.visible = originalCursorVisibility;

        ApplyCameraSettings();

        // Show player arrow when collapsed
        if (playerArrowRect != null)
            playerArrowRect.gameObject.SetActive(true);
    }

    private void HandleMinimapZoom()
    {
        if (minimapCamera == null || !minimapExpanded) return;

        float zoomDelta = 0f;

        bool zoomInHeld = Input.GetKey(KeyCode.Plus) || Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus);
        bool zoomOutHeld = Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus);

        if (zoomInHeld && !zoomOutHeld)
        {
            zoomDelta = -1f;
        }
        else if (zoomOutHeld && !zoomInHeld)
        {
            zoomDelta = 1f;
        }
        else
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                zoomDelta = scroll > 0f ? -1f : 1f;
            }
        }

        if (zoomDelta != 0f)
        {
            currentExpandedZoom = Mathf.Clamp(currentExpandedZoom + (zoomDelta * expandedZoomStep), expandedZoomMin, expandedZoomMax);
            minimapCamera.orthographicSize = currentExpandedZoom;
        }
    }

    private void HandleMinimapDragging()
    {
        if (minimapUIContainer == null || minimapCamera == null || !minimapExpanded) return;

        RectTransform borderRect = minimapUIContainer.GetComponent<RectTransform>();
        if (borderRect == null) return;
        
        // Check if mouse is over minimap using rect check
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(borderRect, Input.mousePosition, null, out Vector2 localPoint))
        {
            isDraggingMinimap = false;
            return;
        }

        bool mouseOverMinimap = borderRect.rect.Contains(localPoint);

        // Start drag
        if (Input.GetMouseButtonDown(0) && mouseOverMinimap)
        {
            isDraggingMinimap = true;
            minimapDragStart = Input.mousePosition;
        }

        // End drag
        if (Input.GetMouseButtonUp(0))
        {
            isDraggingMinimap = false;
        }

        // Perform drag
        if (isDraggingMinimap && mouseOverMinimap)
        {
            Vector2 mouseDelta = (Vector2)Input.mousePosition - minimapDragStart;

            // Only drag if there was actual movement
            if (mouseDelta.magnitude > 0.1f)
            {
                // Calculate world units per pixel based on minimap camera size
                float mapHeight = borderRect.rect.height;
                float worldUnitsPerPixel = (minimapCamera.orthographicSize * 2f) / mapHeight;

                // Dragging right should move camera left (inverted), dragging up should move camera down (inverted)
                Vector3 worldDelta = new Vector3(-mouseDelta.x * worldUnitsPerPixel, 0f, -mouseDelta.y * worldUnitsPerPixel);
                minimapCamera.transform.position += worldDelta;

                minimapDragStart = Input.mousePosition;
            }
        }
    }

    private void UpdateMinimapSize()
    {
        if (minimapUIContainer == null) return;

        RectTransform borderRect = minimapUIContainer.GetComponent<RectTransform>();

        if (isVRScene)
        {
            // Smartwatch face: fill the whole (small, world-space) canvas, no top-right/expand behavior needed.
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.pivot = new Vector2(0.5f, 0.5f);
            borderRect.anchoredPosition = Vector2.zero;
            borderRect.offsetMin = Vector2.zero;
            borderRect.offsetMax = Vector2.zero;
            return;
        }

        float availableSize = parentCanvasRect != null ? Mathf.Min(parentCanvasRect.rect.width, parentCanvasRect.rect.height) : Mathf.Min(Screen.width, Screen.height);
        float targetSize = minimapExpanded ? expandedSizeRatio : collapsedSizeRatio;
        float clampedSize = Mathf.Clamp(availableSize * targetSize, minimapMinSize, minimapMaxSize);
        clampedSize = Mathf.Min(clampedSize, availableSize - minimapPadding);

        if (minimapExpanded)
        {
            // Expand to a responsive square size while keeping it within the canvas
            borderRect.anchorMin = new Vector2(0.5f, 0.5f);
            borderRect.anchorMax = new Vector2(0.5f, 0.5f);
            borderRect.pivot = new Vector2(0.5f, 0.5f);
            borderRect.anchoredPosition = Vector2.zero;
            borderRect.sizeDelta = new Vector2(clampedSize - minimapPadding, clampedSize - minimapPadding);
        }
        else
        {
            // Return to a small size at top-right
            borderRect.anchorMin = new Vector2(1f, 1f);
            borderRect.anchorMax = new Vector2(1f, 1f);
            borderRect.pivot = new Vector2(1f, 1f);
            borderRect.anchoredPosition = new Vector2(-20f, -20f);
            borderRect.sizeDelta = new Vector2(clampedSize, clampedSize);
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

    public static bool IsMinimapExpanded()
    {
        return Instance != null && Instance.minimapExpanded;
    }
}