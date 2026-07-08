using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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

    private class TooltipSection
    {
        public string contextTag;
        public GameObject rootObject;
        public List<KeycapUI> keycaps = new List<KeycapUI>();

        public void SetVisible(bool visible)
        {
            if (rootObject != null)
                rootObject.SetActive(visible);
        }
    }

    private List<TooltipSection> tooltipSections = new List<TooltipSection>();

    // ── Dark theme palette ────────────────────────────────────────────────
    private Color panelBgColor     = new Color(0.047f, 0.047f, 0.051f, 1.00f); // near-pure black
    private Color panelBorderColor = new Color(0.157f, 0.157f, 0.173f, 1.00f); // neutral dark gray divider
    private Color labelTextColor   = new Color(0.720f, 0.745f, 0.780f, 1.00f); // clear light gray label

    private Color keyFaceDefault   = new Color(0.122f, 0.137f, 0.169f, 1f);    // dark keycap face
    private Color keyShadowDefault = new Color(0.047f, 0.055f, 0.071f, 1f);    // darker bottom edge
    private Color keyTextDefault   = new Color(0.941f, 0.953f, 0.965f, 1f);    // bright white key text

    private Color keyFaceActive    = new Color(0.055f, 0.216f, 0.510f, 1f);    // blue when pressed
    private Color keyShadowActive  = new Color(0.024f, 0.094f, 0.235f, 1f);
    private Color keyTextActive    = Color.white;

    // ── Layout constants ──────────────────────────────────────────────────
    private const float BarHeight      = 30f;
    private const float KeyHeight      = 18f;
    private const float KeyNarrowW     = 20f;   // single char: W A S D E M
    private const float KeyWideW       = 36f;   // multi char: Mouse ESC
    private const float SectionSpacing = 5f;
    private const float GroupSpacing   = 14f;
    private const float LabelFontSize  = 11f;
    private const float KeyFontSize    = 10f;

    private const string VRSceneName = "MainVRScene";

    private TMP_FontAsset defaultFont;
    private GameObject hudContainer;
    private CanvasGroup hudCanvasGroup;
    private bool isVRScene;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        defaultFont = TMP_Settings.defaultFontAsset;
        SetupForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => SetupForCurrentScene();

    private void SetupForCurrentScene()
    {
        if (hudContainer != null) { Destroy(hudContainer); hudContainer = null; }
        tooltipSections.Clear();

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "FilePickerScene") return;

        isVRScene = sceneName == VRSceneName;

        Canvas canvas = null;
        if (isVRScene)
        {
            GameObject canvasGo = new GameObject("HUDCanvas_VR");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            var rect = canvasGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(400f, 120f);
        }
        else
        {
            canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("HUDCanvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
            }
        }

        CreateHUD(canvas.transform);

        if (isVRScene)
            PositionVRHUD();
    }

    private void CreateHUD(Transform parentCanvas)
    {
        if (hudContainer == null)
        {
            hudContainer = new GameObject("HUD_BorderPanel", typeof(RectTransform));
            hudContainer.transform.SetParent(parentCanvas, false);
        }
        else if (hudContainer.name == "HUDCanvas")
        {
            GameObject panelGo = new GameObject("HUD_BorderPanel", typeof(RectTransform));
            panelGo.transform.SetParent(hudContainer.transform, false);
            hudContainer = panelGo;
        }

        // ── Full-width bar pinned to bottom ───────────────────────────────
        RectTransform borderRect = hudContainer.GetComponent<RectTransform>();
        borderRect.anchorMin = new Vector2(0f, 0f);
        borderRect.anchorMax = new Vector2(1f, 0f);
        borderRect.pivot     = new Vector2(0.5f, 0f);
        borderRect.anchoredPosition = Vector2.zero;
        borderRect.sizeDelta = new Vector2(0f, BarHeight);

        Image borderImg = hudContainer.GetComponent<Image>() ?? hudContainer.AddComponent<Image>();
        borderImg.color = panelBorderColor;
        borderImg.raycastTarget = false;

        // ── Inner background (inset 1px for top border line) ─────────────
        GameObject mainPanel = new GameObject("HUD_MainPanel", typeof(RectTransform));
        mainPanel.transform.SetParent(hudContainer.transform, false);
        RectTransform mainRect = mainPanel.GetComponent<RectTransform>();
        mainRect.anchorMin = Vector2.zero;
        mainRect.anchorMax = Vector2.one;
        mainRect.offsetMin = new Vector2(0f, 0f);
        mainRect.offsetMax = new Vector2(0f, -1f); // 1px top border line

        Image mainImg = mainPanel.AddComponent<Image>();
        mainImg.color = panelBgColor;
        mainImg.raycastTarget = false;

        // ── Horizontal layout ─────────────────────────────────────────────
        GameObject layoutGo = new GameObject("LayoutContainer", typeof(RectTransform));
        layoutGo.transform.SetParent(mainPanel.transform, false);
        RectTransform layoutRect = layoutGo.GetComponent<RectTransform>();
        layoutRect.anchorMin = Vector2.zero;
        layoutRect.anchorMax = Vector2.one;
        layoutRect.offsetMin = new Vector2(16f, 0f);
        layoutRect.offsetMax = new Vector2(-16f, 0f);

        HorizontalLayoutGroup layoutGroup = layoutGo.AddComponent<HorizontalLayoutGroup>();
        layoutGroup.spacing              = GroupSpacing;
        layoutGroup.childAlignment       = TextAnchor.MiddleCenter;
        layoutGroup.childControlWidth    = false;
        layoutGroup.childControlHeight   = false;
        layoutGroup.childForceExpandWidth  = false;
        layoutGroup.childForceExpandHeight = false;

        if (isVRScene)
        {
            CreateSection(layoutGo.transform, "main", "TELEPORT", new[] { KeyCode.None, KeyCode.None }, new[] { "Left", "Thumb" }, true);
            CreateSection(layoutGo.transform, "main", "GRAB",     new[] { KeyCode.None }, new[] { "Grip" }, true);
            CreateSection(layoutGo.transform, "main", "MENU",     new[] { KeyCode.Escape }, new[] { "ESC" });
            CreateSection(layoutGo.transform, "main", "SETTINGS", new[] { KeyCode.None }, new[] { "Right", "Menu" }, true);
        }
        else
        {
            CreateSection(layoutGo.transform, "main", "WALK",     new[] { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D }, new[] { "W","A","S","D" });
            CreateSection(layoutGo.transform, "main", "INTERACT", new[] { KeyCode.E },      new[] { "E" });
            CreateSection(layoutGo.transform, "main", "LOOK",     new[] { KeyCode.None },   new[] { "Mouse" }, true);
            CreateSection(layoutGo.transform, "main", "MENU",     new[] { KeyCode.Escape }, new[] { "ESC" });
            CreateSection(layoutGo.transform, "main", "MINIMAP",  new[] { KeyCode.M },      new[] { "M" });

            CreateSection(layoutGo.transform, "minimap", "ZOOM", new[] { KeyCode.None, KeyCode.None }, new[] { "Scroll", "+/-" });
            CreateSection(layoutGo.transform, "minimap", "PAN",  new[] { KeyCode.None }, new[] { "Mouse" }, true);
            CreateSection(layoutGo.transform, "minimap", "CLOSE", new[] { KeyCode.M }, new[] { "M" });
        }

        hudCanvasGroup = hudContainer.GetComponent<CanvasGroup>() ?? hudContainer.AddComponent<CanvasGroup>();
    }

    private void PositionVRHUD()
    {
        if (hudContainer == null)
            return;

        Transform anchor = GameObject.Find("Left Controller")?.transform ?? GameObject.Find("Right Controller")?.transform;
        if (anchor != null)
        {
            hudContainer.transform.SetParent(anchor, false);
            hudContainer.transform.localPosition = new Vector3(0.05f, 0.03f, 0.08f);
            hudContainer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            hudContainer.transform.localScale = Vector3.one * 0.0015f;
        }
        else if (Camera.main != null)
        {
            hudContainer.transform.SetParent(Camera.main.transform, false);
            hudContainer.transform.localPosition = new Vector3(0.2f, -0.15f, 0.6f);
            hudContainer.transform.localRotation = Quaternion.identity;
            hudContainer.transform.localScale = Vector3.one * 0.003f;
        }
    }

    private TooltipSection CreateSection(Transform parent, string contextTag, string labelText, KeyCode[] codes, string[] keyLabels, bool isMouse = false)
    {
        GameObject sectionGo = new GameObject(labelText + "_Section", typeof(RectTransform));
        sectionGo.transform.SetParent(parent, false);

        HorizontalLayoutGroup layout = sectionGo.AddComponent<HorizontalLayoutGroup>();
        layout.spacing              = SectionSpacing;
        layout.childAlignment       = TextAnchor.MiddleCenter;
        layout.childControlWidth    = false;
        layout.childControlHeight   = false;
        layout.childForceExpandWidth  = false;
        layout.childForceExpandHeight = false;

        // Label
        GameObject labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(sectionGo.transform, false);
        TextMeshProUGUI labelMesh = labelGo.AddComponent<TextMeshProUGUI>();
        labelMesh.text      = labelText;
        labelMesh.fontSize  = LabelFontSize;
        labelMesh.color     = labelTextColor;
        labelMesh.alignment = TextAlignmentOptions.Center;
        labelMesh.fontStyle = FontStyles.Bold;
        if (defaultFont != null) labelMesh.font = defaultFont;

        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(labelMesh.preferredWidth + 4f, KeyHeight);

        TooltipSection section = new TooltipSection
        {
            contextTag = contextTag,
            rootObject = sectionGo,
        };

        // Keycaps
        for (int i = 0; i < codes.Length; i++)
            section.keycaps.Add(CreateKeycap(sectionGo.transform, codes[i], keyLabels[i], isMouse));

        // Size the section
        float keysW = 0f;
        foreach (var lbl in keyLabels) keysW += (lbl.Length > 2 ? KeyWideW : KeyNarrowW) + SectionSpacing;
        RectTransform sectionRect = sectionGo.GetComponent<RectTransform>();
        sectionRect.sizeDelta = new Vector2(labelRect.sizeDelta.x + keysW + SectionSpacing, KeyHeight);

        tooltipSections.Add(section);
        return section;
    }

    private KeycapUI CreateKeycap(Transform parent, KeyCode code, string label, bool isMouse)
    {
        float keyW = label.Length > 2 ? KeyWideW : KeyNarrowW;

        GameObject keycapGo = new GameObject("Keycap_" + label, typeof(RectTransform));
        keycapGo.transform.SetParent(parent, false);
        keycapGo.GetComponent<RectTransform>().sizeDelta = new Vector2(keyW, KeyHeight);

        // Shadow (bottom edge gives keycap depth)
        GameObject shadowGo = new GameObject("Shadow", typeof(RectTransform));
        shadowGo.transform.SetParent(keycapGo.transform, false);
        RectTransform shadowRect = shadowGo.GetComponent<RectTransform>();
        shadowRect.anchorMin = Vector2.zero; shadowRect.anchorMax = Vector2.one;
        shadowRect.offsetMin = new Vector2(0f, -1f); shadowRect.offsetMax = new Vector2(0f, -1f);
        shadowGo.AddComponent<Image>().color = keyShadowDefault;
        shadowGo.GetComponent<Image>().raycastTarget = false;

        // Face
        GameObject faceGo = new GameObject("Face", typeof(RectTransform));
        faceGo.transform.SetParent(keycapGo.transform, false);
        RectTransform faceRect = faceGo.GetComponent<RectTransform>();
        faceRect.anchorMin = Vector2.zero; faceRect.anchorMax = Vector2.one;
        faceRect.offsetMin = new Vector2(0f, 1f); faceRect.offsetMax = new Vector2(0f, 1f);

        Image faceImg = faceGo.AddComponent<Image>();
        faceImg.color = keyFaceDefault;
        faceImg.raycastTarget = false;

        // Key label text
        GameObject textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(faceGo.transform, false);
        RectTransform textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI textMesh = textGo.AddComponent<TextMeshProUGUI>();
        textMesh.text      = label;
        textMesh.fontSize  = KeyFontSize;
        textMesh.color     = keyTextDefault;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.fontStyle = FontStyles.Bold;
        if (defaultFont != null) textMesh.font = defaultFont;

        return new KeycapUI
        {
            keyCode       = code,
            faceRect      = faceRect,
            faceImage     = faceImg,
            textMesh      = textMesh,
            isMouseTrigger = isMouse,
            defaultPos    = new Vector2(0f,  1f),
            pressedPos    = new Vector2(0f, -1f),
        };
    }

    private void Update()
    {
        if (hudCanvasGroup != null)
        {
            hudCanvasGroup.alpha         = SettingsUI.IsSettingsOpen() ? 0f : 1f;
            hudCanvasGroup.blocksRaycasts = !SettingsUI.IsSettingsOpen();
        }

        string activeContext = MinimapSystem.IsMinimapExpanded() ? "minimap" : "main";
        foreach (var section in tooltipSections)
        {
            section.SetVisible(section.contextTag == activeContext);
        }

        foreach (var section in tooltipSections)
        {
            if (!section.rootObject.activeSelf)
                continue;

            for (int i = 0; i < section.keycaps.Count; i++)
            {
                KeycapUI key = section.keycaps[i];
                bool pressed = !key.isMouseTrigger && Input.GetKey(key.keyCode);

                key.faceRect.offsetMin = new Vector2(0f, pressed ? key.pressedPos.y : key.defaultPos.y);
                key.faceRect.offsetMax = new Vector2(0f, pressed ? key.pressedPos.y : key.defaultPos.y);
                key.faceImage.color    = pressed ? keyFaceActive  : keyFaceDefault;
                key.textMesh.color     = pressed ? keyTextActive  : keyTextDefault;
            }
        }
    }
}
