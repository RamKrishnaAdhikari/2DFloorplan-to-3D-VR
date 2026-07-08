using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerSettingsPanel : MonoBehaviour
{
    private const string SLIDER_PREFAB_PATH = "SliderTemplate";

    public static void CreateContent(Transform contentAreaParent)
    {
        if (contentAreaParent == null)
            return;

        // Ensure Content area has proper layout
        SetupContentLayout(contentAreaParent);

        // Title
        var titleGO = new GameObject("Title");
        titleGO.transform.SetParent(contentAreaParent, false);
        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "Player Settings";
        titleText.fontSize = 18;
        titleText.alignment = TextAlignmentOptions.TopLeft;
        var titleLayout = titleGO.AddComponent<LayoutElement>();
        titleLayout.preferredHeight = 35;
        titleLayout.preferredWidth = 400;

        // Ensure PlayerSettingsManager is available
        if (PlayerSettingsManager.Instance == null)
        {
            Debug.LogError("PlayerSettingsManager instance not found!");
            return;
        }

        // Walk Speed Slider
        CreateSliderFromPrefab(contentAreaParent, "Walk Speed", 
            PlayerSettingsManager.Instance.GetWalkSpeed(), 1f, 15f,
            (value) => PlayerSettingsManager.Instance.SetWalkSpeed(value));

        // Sprint Speed Slider
        CreateSliderFromPrefab(contentAreaParent, "Sprint Speed", 
            PlayerSettingsManager.Instance.GetSprintSpeed(), 1f, 25f,
            (value) => PlayerSettingsManager.Instance.SetSprintSpeed(value));

        // Mouse Sensitivity Slider
        CreateSliderFromPrefab(contentAreaParent, "Mouse Sensitivity", 
            PlayerSettingsManager.Instance.GetMouseSensitivity(), 0.1f, 10f,
            (value) => PlayerSettingsManager.Instance.SetMouseSensitivity(value));

        // Field of View Slider
        CreateSliderFromPrefab(contentAreaParent, "Field of View", 
            PlayerSettingsManager.Instance.GetFieldOfView(), 30f, 120f,
            (value) => PlayerSettingsManager.Instance.SetFieldOfView(value));

        // Jump Force Slider
        CreateSliderFromPrefab(contentAreaParent, "Jump Force", 
            PlayerSettingsManager.Instance.GetJumpForce(), 1f, 20f,
            (value) => PlayerSettingsManager.Instance.SetJumpForce(value));
    }

    private static void CreateSliderFromPrefab(Transform parent, string label, float currentValue, 
        float minValue, float maxValue, System.Action<float> onValueChanged)
    {
        // Load prefab from Resources
        GameObject sliderPrefab = Resources.Load<GameObject>(SLIDER_PREFAB_PATH);
        if (sliderPrefab == null)
        {
            Debug.LogError($"Slider prefab not found at Resources/{SLIDER_PREFAB_PATH}");
            return;
        }

        // Create container for label + slider
        var containerGO = new GameObject(label + "Container");
        containerGO.transform.SetParent(parent, false);
        var containerLayout = containerGO.AddComponent<LayoutElement>();
        containerLayout.preferredHeight = 60;
        containerLayout.preferredWidth = 400;

        var containerVL = containerGO.AddComponent<VerticalLayoutGroup>();
        containerVL.spacing = 4;
        containerVL.childForceExpandWidth = false;
        containerVL.childForceExpandHeight = false;

        // Label
        var labelGO = new GameObject("Label");
        labelGO.transform.SetParent(containerGO.transform, false);
        var labelText = labelGO.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 11;
        labelText.fontStyle = FontStyles.Bold;
        var labelLayout = labelGO.AddComponent<LayoutElement>();
        labelLayout.preferredHeight = 16;
        labelLayout.preferredWidth = 380;

        // Slider + Value container (horizontal)
        var sliderRowGO = new GameObject("SliderRow");
        sliderRowGO.transform.SetParent(containerGO.transform, false);
        
        // Add RectTransform to SliderRow (required for UI)
        var sliderRowRect = sliderRowGO.AddComponent<RectTransform>();
        sliderRowRect.anchorMin = Vector2.zero;
        sliderRowRect.anchorMax = Vector2.one;
        sliderRowRect.offsetMin = Vector2.zero;
        sliderRowRect.offsetMax = Vector2.zero;
        
        var sliderRowLayout = sliderRowGO.AddComponent<LayoutElement>();
        sliderRowLayout.preferredHeight = 24;
        sliderRowLayout.preferredWidth = 380;

        var sliderRowHL = sliderRowGO.AddComponent<HorizontalLayoutGroup>();
        sliderRowHL.spacing = 6;
        sliderRowHL.childForceExpandWidth = true;
        sliderRowHL.childForceExpandHeight = false;

        // Instantiate prefab as child of SliderRow
        var sliderInstance = Object.Instantiate(sliderPrefab, sliderRowGO.transform, false);
        sliderInstance.name = "Slider";
        
        // Ensure RectTransform exists and is properly configured
        var sliderRect = sliderInstance.GetComponent<RectTransform>();
        if (sliderRect == null)
        {
            sliderRect = sliderInstance.AddComponent<RectTransform>();
        }
        
        // Reset anchors to fill parent
        sliderRect.anchorMin = Vector2.zero;
        sliderRect.anchorMax = Vector2.one;
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;
        
        var sliderInstanceLayout = sliderInstance.AddComponent<LayoutElement>();
        sliderInstanceLayout.preferredWidth = 220;
        sliderInstanceLayout.preferredHeight = 24;

        // Get the Slider component from the prefab
        var slider = sliderInstance.GetComponentInChildren<Slider>();
        if (slider == null)
        {
            Debug.LogError("Slider component not found in prefab!");
            Object.Destroy(containerGO);
            return;
        }

        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.value = currentValue;

        // Value display
        var valueGO = new GameObject("Value");
        valueGO.transform.SetParent(sliderRowGO.transform, false);
        var valueText = valueGO.AddComponent<TextMeshProUGUI>();
        valueText.text = currentValue.ToString("F1");
        valueText.fontSize = 11;
        valueText.alignment = TextAlignmentOptions.Center;
        var valueLayout = valueGO.AddComponent<LayoutElement>();
        valueLayout.preferredWidth = 50;
        valueLayout.preferredHeight = 16;

        // Add listeners
        slider.onValueChanged.AddListener((value) => 
        {
            valueText.text = value.ToString("F1");
            onValueChanged(value);
        });
        
        //Debug.Log($"Created slider for {label}");
    }

    private static void SetupContentLayout(Transform contentAreaParent)
    {
        // Remove existing layout if present
        var existingLayout = contentAreaParent.GetComponent<VerticalLayoutGroup>();
        if (existingLayout != null)
            Object.DestroyImmediate(existingLayout);

        // Add Vertical Layout Group
        var layoutGroup = contentAreaParent.gameObject.AddComponent<VerticalLayoutGroup>();
        layoutGroup.spacing = 10;
        layoutGroup.padding = new RectOffset(20, 20, 20, 20);
        layoutGroup.childForceExpandWidth = false;
        layoutGroup.childForceExpandHeight = false;

        // Add Layout Element to content
        var layoutElement = contentAreaParent.GetComponent<LayoutElement>();
        if (layoutElement == null)
            layoutElement = contentAreaParent.gameObject.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = 400;
    }
}
