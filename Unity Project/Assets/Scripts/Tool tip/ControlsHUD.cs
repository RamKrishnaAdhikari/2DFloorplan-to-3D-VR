using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ControlsHUD : MonoBehaviour
{
    public static ControlsHUD Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawn()
    {
        if (Instance == null)
        {
            GameObject hudGo = new GameObject("ControlsHUD_AutoSpawn");
            hudGo.AddComponent<ControlsHUD>();
        }
    }

    private struct KeycapUI
    {
        public KeyCode keyCode;
        public RectTransform faceRect;
        public Image faceImage;
        public TextMeshProUGUI textMesh;
        public bool isMouseTrigger;
        
        public Vector2 defaultPos;
        public Vector2 pressedPos;
    }

    private System.Collections.Generic.List<KeycapUI> keycaps = new System.Collections.Generic.List<KeycapUI>();
    
    // Aesthetic Colors
    private Color panelBgColor = new Color(0.094f, 0.094f, 0.102f, 0.85f); // #18181A (Zinc-900)
    private Color panelBorderColor = new Color(1f, 1f, 1f, 0.15f);        // Semi-transparent white border
    private Color labelTextColor = new Color(0.63f, 0.63f, 0.70f, 1.0f);   // #A1A1AA (Zinc-400)
    
    private Color keyFaceDefault = new Color(0.886f, 0.910f, 0.941f, 1f);  // #E2E8F0 (Slate-200)
    private Color keyShadowDefault = new Color(0.580f, 0.639f, 0.722f, 1f); // #94A3B8 (Slate-400)
    private Color keyTextDefault = new Color(0.094f, 0.094f, 0.102f, 1f);   // #18181A
    
    private Color keyFaceActive = new Color(0.22f, 0.741f, 0.973f, 1f);     // #38BDF8 (Sky-400)
    private Color keyShadowActive = new Color(0.012f, 0.471f, 0.710f, 1f);  // #0369A1 (Sky-700)
    private Color keyTextActive = Color.white;

    private TMP_FontAsset defaultFont;
    private GameObject hudContainer;
    private CanvasGroup hudCanvasGroup;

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
        }
    }

    private void Start()
    {
        // Try to obtain the TMPro default font asset
        defaultFont = TMP_Settings.defaultFontAsset;
        SetupForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetupForCurrentScene();
    }

    private void SetupForCurrentScene()
    {
        // Clean up any existing HUD containers first
        if (hudContainer != null)
        {
            Destroy(hudContainer);
            hudContainer = null;
        }
        keycaps.Clear();

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "FilePickerScene")
        {
            Debug.Log("ControlsHUD: Controls overlay skipped in FilePickerScene");
            return;
        }

        // Find Canvas in current scene
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("ControlsHUD: No Canvas found in the current scene. Creating a fallback HUD Canvas...");
            GameObject canvasGo = new GameObject("HUDCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Link fallback canvas to HUD container lifecycle
            hudContainer = canvasGo;
        }

        CreateHUD(canvas.transform);
    }

    private void CreateHUD(Transform parentCanvas)
    {
        // If we didn't create a fallback canvas, let's make a container panel specifically for this HUD 
        // to facilitate easy cleanup on scene switch.
        if (hudContainer == null)
        {
            hudContainer = new GameObject("HUD_BorderPanel", typeof(RectTransform));
            hudContainer.transform.SetParent(parentCanvas, false);
        }
        else
        {
            // If hudContainer was created as a Canvas, rename it appropriately
            if (hudContainer.name == "HUDCanvas")
            {
                // Create the border panel inside the fallback Canvas
                GameObject panelGo = new GameObject("HUD_BorderPanel", typeof(RectTransform));
                panelGo.transform.SetParent(hudContainer.transform, false);
                hudContainer = panelGo;
            }
        }

        RectTransform borderRect = hudContainer.GetComponent<RectTransform>();
        
        // Position at bottom center
        borderRect.anchorMin = new Vector2(0.5f, 0f);
        borderRect.anchorMax = new Vector2(0.5f, 0f);
        borderRect.pivot = new Vector2(0.5f, 0f);
        borderRect.anchoredPosition = new Vector2(0f, 0f); // Stick to bottom
        borderRect.sizeDelta = new Vector2(800f, 42f); // Width=800, Height=42

        Image borderImg = hudContainer.GetComponent<Image>();
        if (borderImg == null) borderImg = hudContainer.AddComponent<Image>();
        borderImg.color = panelBorderColor;
        borderImg.raycastTarget = false;

        // Create Main Background Panel (nested inside outline panel)
        GameObject mainPanel = new GameObject("HUD_MainPanel", typeof(RectTransform));
        mainPanel.transform.SetParent(hudContainer.transform, false);
        RectTransform mainRect = mainPanel.GetComponent<RectTransform>();
        
        // Stretch inside border, offset by 1px
        mainRect.anchorMin = Vector2.zero;
        mainRect.anchorMax = Vector2.one;
        mainRect.pivot = new Vector2(0.5f, 0.5f);
        mainRect.offsetMin = new Vector2(1f, 1f);
        mainRect.offsetMax = new Vector2(-1f, -1f);

        Image mainImg = mainPanel.AddComponent<Image>();
        mainImg.color = panelBgColor;
        mainImg.raycastTarget = false;

        // Create Horizontal Layout Container
        GameObject layoutGo = new GameObject("LayoutContainer", typeof(RectTransform));
        layoutGo.transform.SetParent(mainPanel.transform, false);
        RectTransform layoutRect = layoutGo.GetComponent<RectTransform>();
        layoutRect.anchorMin = Vector2.zero;
        layoutRect.anchorMax = Vector2.one;
        layoutRect.offsetMin = new Vector2(15f, 0f);
        layoutRect.offsetMax = new Vector2(-15f, 0f);

        HorizontalLayoutGroup layoutGroup = layoutGo.AddComponent<HorizontalLayoutGroup>();
        layoutGroup.spacing = 15f;
        layoutGroup.childAlignment = TextAnchor.MiddleCenter;
        layoutGroup.childControlWidth = false;
        layoutGroup.childControlHeight = false;
        layoutGroup.childForceExpandWidth = false;
        layoutGroup.childForceExpandHeight = false;

        // Create UI Sections
        // Movement (Walk: W A S D)
        CreateSection(layoutGo.transform, "WALK", new KeyCode[] { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D }, new string[] { "W", "A", "S", "D" });
        
        // Interacttion (Open Door: E)
        CreateSection(layoutGo.transform, "INTERACT", new KeyCode[] { KeyCode.E }, new string[] { "E" });
        
        // Look (Look: Mouse)
        CreateSection(layoutGo.transform, "LOOK", new KeyCode[] { KeyCode.None }, new string[] { "Mouse" }, true);

        // Menu (Menu: ESC)
        CreateSection(layoutGo.transform, "MENU", new KeyCode[] { KeyCode.Escape }, new string[] { "ESC" });
        
        // Minimap (Toggle: M)
        CreateSection(layoutGo.transform, "MINIMAP", new KeyCode[] { KeyCode.M }, new string[] { "M" });

        // Add CanvasGroup for visibility control
        hudCanvasGroup = hudContainer.GetComponent<CanvasGroup>();
        if (hudCanvasGroup == null)
        {
            hudCanvasGroup = hudContainer.AddComponent<CanvasGroup>();
        }
    }

    private void CreateSection(Transform parent, string labelText, KeyCode[] codes, string[] keyLabels, bool isMouse = false)
    {
        // Container for this section
        GameObject sectionGo = new GameObject(labelText + "_Section", typeof(RectTransform));
        sectionGo.transform.SetParent(parent, false);
        HorizontalLayoutGroup layout = sectionGo.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        // Add Label Text
        GameObject labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(sectionGo.transform, false);
        TextMeshProUGUI labelMesh = labelGo.AddComponent<TextMeshProUGUI>();
        labelMesh.text = labelText;
        labelMesh.fontSize = 12f;
        labelMesh.color = labelTextColor;
        labelMesh.alignment = TextAlignmentOptions.Center;
        if (defaultFont != null) labelMesh.font = defaultFont;
        labelMesh.fontStyle = FontStyles.Bold;

        // Adjust Label RectTransform for layout
        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(labelMesh.preferredWidth + 5f, 30f);

        // Create keycaps
        for (int i = 0; i < codes.Length; i++)
        {
            CreateKeycap(sectionGo.transform, codes[i], keyLabels[i], isMouse);
        }

        // Adjust Section RectTransform based on horizontal layout preferred size
        RectTransform sectionRect = sectionGo.GetComponent<RectTransform>();
        float width = labelRect.sizeDelta.x + (codes.Length * 36f) + (codes.Length * 8f) + 10f;
        sectionRect.sizeDelta = new Vector2(width, 36f);
    }

    private void CreateKeycap(Transform parent, KeyCode code, string label, bool isMouse)
    {
        float keyWidth = (label.Length > 2) ? 50f : 30f;
        float keyHeight = 30f;

        // Container (acts as alignment base and holds shadow)
        GameObject keycapGo = new GameObject("Keycap_" + label, typeof(RectTransform));
        keycapGo.transform.SetParent(parent, false);
        RectTransform containerRect = keycapGo.GetComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(keyWidth, keyHeight);

        // Shadow GameObject
        GameObject shadowGo = new GameObject("Shadow", typeof(RectTransform));
        shadowGo.transform.SetParent(keycapGo.transform, false);
        RectTransform shadowRect = shadowGo.GetComponent<RectTransform>();
        shadowRect.anchorMin = Vector2.zero;
        shadowRect.anchorMax = Vector2.one;
        shadowRect.offsetMin = new Vector2(0f, -2f);
        shadowRect.offsetMax = new Vector2(0f, -2f);

        Image shadowImg = shadowGo.AddComponent<Image>();
        shadowImg.color = keyShadowDefault;
        shadowImg.raycastTarget = false;

        // Face GameObject
        GameObject faceGo = new GameObject("Face", typeof(RectTransform));
        faceGo.transform.SetParent(keycapGo.transform, false);
        RectTransform faceRect = faceGo.GetComponent<RectTransform>();
        faceRect.anchorMin = Vector2.zero;
        faceRect.anchorMax = Vector2.one;
        // Default hover height offset (positive Y)
        faceRect.offsetMin = new Vector2(0f, 2f);
        faceRect.offsetMax = new Vector2(0f, 2f);

        Image faceImg = faceGo.AddComponent<Image>();
        faceImg.color = keyFaceDefault;
        faceImg.raycastTarget = false;

        // Text GameObject inside Face
        GameObject textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(faceGo.transform, false);
        RectTransform textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI textMesh = textGo.AddComponent<TextMeshProUGUI>();
        textMesh.text = label;
        textMesh.fontSize = (label.Length > 2) ? 10f : 12f;
        textMesh.color = keyTextDefault;
        textMesh.alignment = TextAlignmentOptions.Center;
        if (defaultFont != null) textMesh.font = defaultFont;
        textMesh.fontStyle = FontStyles.Bold;

        // Record UI elements for update loop
        KeycapUI item = new KeycapUI();
        item.keyCode = code;
        item.faceRect = faceRect;
        item.faceImage = faceImg;
        item.textMesh = textMesh;
        item.isMouseTrigger = isMouse;
        
        item.defaultPos = new Vector2(0f, 2f);
        item.pressedPos = new Vector2(0f, -2f); // physically presses down past the center

        keycaps.Add(item);
    }

    private void Update()
    {
        // Hide/Show HUD based on settings UI
        if (hudCanvasGroup != null)
        {
            hudCanvasGroup.alpha = SettingsUI.IsSettingsOpen() ? 0f : 1f;
            hudCanvasGroup.blocksRaycasts = !SettingsUI.IsSettingsOpen();
        }

        for (int i = 0; i < keycaps.Count; i++)
        {
            KeycapUI key = keycaps[i];
            bool isPressed = false;

            if (key.isMouseTrigger)
            {
                // Mouse is just for documentation - never highlight it
                isPressed = false;
            }
            else
            {
                isPressed = Input.GetKey(key.keyCode);
            }

            // Update UI state based on pressure
            if (isPressed)
            {
                key.faceRect.offsetMin = new Vector2(0f, key.pressedPos.y);
                key.faceRect.offsetMax = new Vector2(0f, key.pressedPos.y);
                key.faceImage.color = keyFaceActive;
                key.textMesh.color = keyTextActive;
            }
            else
            {
                key.faceRect.offsetMin = new Vector2(0f, key.defaultPos.y);
                key.faceRect.offsetMax = new Vector2(0f, key.defaultPos.y);
                key.faceImage.color = keyFaceDefault;
                key.textMesh.color = keyTextDefault;
            }
        }
    }
}
