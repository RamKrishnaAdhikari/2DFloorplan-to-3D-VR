using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteAlways]
[DisallowMultipleComponent]
public class FilePickerUIStyler : MonoBehaviour
{
    // ── Palette ───────────────────────────────────────────────────────────

    static readonly Color BgTop  = new Color(0.043f, 0.055f, 0.078f);
    static readonly Color BgBot  = new Color(0.071f, 0.090f, 0.118f);

    // File picker card — "Pick your floorplan"  →  near-black, blends with background
    static readonly Color CardFill   = new Color(0.063f, 0.075f, 0.098f); // dark slate, close to bg
    static readonly Color CardBorder = new Color(0.200f, 0.216f, 0.255f); // subtle gray edge

    // Start — disabled
    static readonly Color DisabledFill   = new Color(0.094f, 0.102f, 0.122f);
    static readonly Color DisabledBorder = new Color(0.180f, 0.196f, 0.235f);
    static readonly Color DisabledText   = new Color(0.318f, 0.345f, 0.400f);

    // Start — enabled  (keep blue — it reads as "go / confirm")
    static readonly Color BlueFill   = new Color(0.063f, 0.298f, 0.816f);
    static readonly Color BlueBorder = new Color(0.255f, 0.533f, 0.976f);

    // Example buttons  →  warm amber / gold family
    static readonly Color ExFill   = new Color(0.137f, 0.082f, 0.020f); // dark burnt-amber
    static readonly Color ExBorder = new Color(0.729f, 0.443f, 0.118f); // warm gold border
    static readonly Color ExText   = new Color(0.945f, 0.800f, 0.510f); // warm cream-gold

    static readonly Color PrimaryText   = new Color(0.878f, 0.910f, 0.953f);
    static readonly Color SecondaryText = new Color(0.565f, 0.624f, 0.722f);

    // ── Entry point ───────────────────────────────────────────────────────

    private void OnEnable()
    {
        foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (canvas.name == "FPV Canvas" || canvas.name == "VR Canvas")
                StyleCanvas(canvas.transform);
    }

    public void RefreshStartButton(GameObject go, bool fileLoaded)
    {
        if (fileLoaded)
            RebuildButton(go, BlueFill, BlueBorder, Color.white, ButtonStyle.Primary);
        else
            RebuildButton(go, DisabledFill, DisabledBorder, DisabledText, ButtonStyle.Disabled);
    }

    // ── Per-canvas ────────────────────────────────────────────────────────

    private void StyleCanvas(Transform root)
    {
        StyleBackground(root.Find("RawImage"));
        StyleTitle(root.Find("Title"));
        RebuildButton(Go(root, "InputFile Button"), CardFill,    CardBorder, PrimaryText,   ButtonStyle.Card);
        StyleStartButton(root.Find("Start Button"));
        RebuildButton(Go(root, "Example Button (1)"), ExFill, ExBorder, ExText, ButtonStyle.Secondary);
        RebuildButton(Go(root, "Example Button (2)"), ExFill, ExBorder, ExText, ButtonStyle.Secondary);
    }

    private void StyleBackground(Transform t)
    {
        if (t == null) return;
        RawImage bg = t.GetComponent<RawImage>();
        if (bg == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        bg.texture = MakeBackground(512, 512);
        bg.color = Color.white;
        bg.raycastTarget = false;
    }

    private static void StyleTitle(Transform t)
    {
        if (t == null) return;
        TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
        if (tmp == null) return;
        tmp.color        = PrimaryText;
        tmp.fontStyle    = FontStyles.Bold;
        tmp.outlineWidth = 0f;
    }

    private void StyleStartButton(Transform t)
    {
        if (t == null) return;
        RebuildButton(t.gameObject, DisabledFill, DisabledBorder, DisabledText, ButtonStyle.Disabled);
        if (Application.isPlaying && t.GetComponent<StartButtonStateController>() == null)
            t.gameObject.AddComponent<StartButtonStateController>();
    }

    // ── Button styles ─────────────────────────────────────────────────────

    private enum ButtonStyle { Card, Primary, Secondary, Disabled }

    private void RebuildButton(GameObject go, Color fill, Color border, Color textColor, ButtonStyle style)
    {
        if (go == null) return;
        RemoveInjectedLayers(go.transform);

        Image rootImg = go.GetComponent<Image>();
        if (rootImg != null) { rootImg.color = Color.clear; rootImg.raycastTarget = true; }

        // Disable color-block transitions so Button.OnEnable can't override our transparent root Image
        Button btn = go.GetComponent<Button>();
        if (btn != null) btn.transition = Selectable.Transition.None;

        bool isWide = style == ButtonStyle.Card;
        int w = 512, h = isWide ? 200 : 100, r = 8;

        // Border
        GameObject borderGo = Inject(go, "_Border", 0);
        borderGo.AddComponent<Image>().sprite = BuildSprite(MakeFlat(w, h, r, border));
        borderGo.GetComponent<Image>().raycastTarget = false;
        Stretch(borderGo, 0, 0);

        // Body
        GameObject bodyGo = Inject(go, "_Body", 1);
        bodyGo.AddComponent<Image>().sprite = BuildSprite(MakeBody(w, h, r, fill, style));
        bodyGo.GetComponent<Image>().raycastTarget = false;
        Stretch(bodyGo, 1, 1);

        // Left accent stripe — all except disabled
        if (style != ButtonStyle.Disabled)
        {
            Color accentCol = style switch
            {
                ButtonStyle.Card      => new Color(0.280f, 0.300f, 0.350f), // subtle gray accent
                ButtonStyle.Primary   => new Color(0.431f, 0.686f, 1.000f), // lighter blue (start btn)
                _                    => new Color(0.800f, 0.510f, 0.160f),  // amber glow for examples
            };

            GameObject accent = new GameObject("_Accent", typeof(RectTransform));
            accent.layer = go.layer;
            accent.transform.SetParent(go.transform, false);
            accent.transform.SetSiblingIndex(2);
            RectTransform ar = accent.GetComponent<RectTransform>();
            ar.anchorMin = new Vector2(0f, 0f);
            ar.anchorMax = new Vector2(0f, 1f);
            ar.pivot = new Vector2(0f, 0.5f);
            ar.offsetMin = new Vector2(4f, 4f);
            ar.offsetMax = new Vector2(10f, -4f);
            Image ai = accent.AddComponent<Image>();
            ai.sprite = BuildSprite(MakeFlat(6, h, 3, accentCol));
            ai.raycastTarget = false;
        }

        // Text
        foreach (Transform child in go.transform)
        {
            TextMeshProUGUI tmp = child.GetComponent<TextMeshProUGUI>();
            if (tmp == null) continue;
            tmp.color        = textColor;
            tmp.fontStyle    = style == ButtonStyle.Secondary ? FontStyles.Normal : FontStyles.Bold;
            tmp.outlineWidth = 0f;
            child.SetAsLastSibling();
        }

        if (Application.isPlaying && go.GetComponent<ButtonHoverEffect>() == null)
            go.AddComponent<ButtonHoverEffect>();
    }

    // ── Texture generators ────────────────────────────────────────────────

    // Rough dark concrete/stone texture using layered Perlin noise
    private static Texture2D MakeBackground(int w, int h)
    {
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float nx = x / (float)w;
            float ny = y / (float)h;

            // Four noise octaves — large shapes + fine grain
            float n = Mathf.PerlinNoise(nx * 3.5f,        ny * 3.5f)        * 0.48f
                    + Mathf.PerlinNoise(nx * 8f  + 0.5f,  ny * 8f  + 0.5f)  * 0.28f
                    + Mathf.PerlinNoise(nx * 18f + 1.3f,  ny * 18f + 1.3f)  * 0.14f
                    + Mathf.PerlinNoise(nx * 38f + 2.9f,  ny * 38f + 2.9f)  * 0.10f;

            // Keep very dark: brightness 0.06–0.17
            float b = 0.06f + n * 0.11f;

            // Vignette — corners are darkest
            float vx = (nx - 0.5f) * 2f;
            float vy = (ny - 0.5f) * 2f;
            float vig = Mathf.Clamp01(1f - (vx * vx * 0.7f + vy * vy * 0.5f) * 0.75f);
            b *= 0.45f + vig * 0.65f;

            // Slight cool (blue-gray) tint — concrete feel
            px[y * w + x] = new Color(b * 0.90f, b * 0.93f, b, 1f);
        }
        return Make(w, h, px);
    }

    // Button body — visible gradient + top-edge highlight (Steam/Epic style)
    private static Texture2D MakeBody(int w, int h, int r, Color fill, ButtonStyle style)
    {
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float t = (float)y / (h - 1); // 0 = bottom, 1 = top

            float lift;
            if (y >= h - 2)
                // Thin bright highlight at very top edge — gives physical button depth
                lift = 0.30f;
            else
            {
                lift = style switch
                {
                    ButtonStyle.Primary   => t * 0.22f,
                    ButtonStyle.Card      => t * 0.18f,  // deeper fill = more visible gradient
                    ButtonStyle.Secondary => t * 0.14f,  // was 0.10 — more depth on example buttons
                    _                     => t * 0.06f,
                };
            }

            Color c = new Color(
                Mathf.Clamp01(fill.r + lift),
                Mathf.Clamp01(fill.g + lift),
                Mathf.Clamp01(fill.b + lift));

            for (int x = 0; x < w; x++)
                px[y * w + x] = new Color(c.r, c.g, c.b, RoundAlpha(x, y, w, h, r));
        }
        return Make(w, h, px);
    }

    // Flat solid rounded rectangle
    private static Texture2D MakeFlat(int w, int h, int r, Color col)
    {
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
            px[y * w + x] = new Color(col.r, col.g, col.b, RoundAlpha(x, y, w, h, r));
        return Make(w, h, px);
    }

    private static float RoundAlpha(int x, int y, int w, int h, int r)
    {
        float dx = 0, dy = 0; bool corner = false;
        if      (x < r    && y < r)    { dx = r - x;     dy = r - y;     corner = true; }
        else if (x >= w-r && y < r)    { dx = x-(w-r-1); dy = r - y;     corner = true; }
        else if (x < r    && y >= h-r) { dx = r - x;     dy = y-(h-r-1); corner = true; }
        else if (x >= w-r && y >= h-r) { dx = x-(w-r-1); dy = y-(h-r-1); corner = true; }
        if (!corner) return 1f;
        return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static Texture2D Make(int w, int h, Color[] px)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        tex.SetPixels(px); tex.Apply();
        return tex;
    }

    private static Sprite BuildSprite(Texture2D tex) =>
        Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);

    private static GameObject Inject(GameObject parent, string name, int index)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.layer;
        go.transform.SetParent(parent.transform, false);
        go.transform.SetSiblingIndex(index);
        return go;
    }

    private static void Stretch(GameObject go, float h, float v)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2( h,  v);
        rt.offsetMax = new Vector2(-h, -v);
    }

    private static void RemoveInjectedLayers(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform c = parent.GetChild(i);
            if (c.name is "_Border" or "_Body" or "_Gloss" or "_Dot" or "_Accent")
            {
                if (Application.isPlaying) Destroy(c.gameObject);
                else DestroyImmediate(c.gameObject);
            }
        }
    }

    private static GameObject Go(Transform root, string name)
    {
        Transform t = root.Find(name);
        return t != null ? t.gameObject : null;
    }
}
