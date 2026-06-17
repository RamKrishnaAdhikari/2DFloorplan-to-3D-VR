using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VRSwitchPanel : MonoBehaviour
{
    public static void CreateContent(Transform contentAreaParent)
    {
        if (contentAreaParent == null)
            return;

        // Setup layout
        SetupContentLayout(contentAreaParent);

        // Title
        var titleGO = new GameObject("Title");
        titleGO.transform.SetParent(contentAreaParent, false);
        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "Switch to VR";
        titleText.fontSize = 18;
        titleText.alignment = TextAlignmentOptions.TopLeft;
        var titleLayout = titleGO.AddComponent<LayoutElement>();
        titleLayout.preferredHeight = 35;
        titleLayout.preferredWidth = 400;

        // Info Text
        var infoGO = new GameObject("Info");
        infoGO.transform.SetParent(contentAreaParent, false);
        var infoText = infoGO.AddComponent<TextMeshProUGUI>();
        infoText.text = "Available VR Headsets:";
        infoText.fontSize = 14;
        var infoLayout = infoGO.AddComponent<LayoutElement>();
        infoLayout.preferredHeight = 25;
        infoLayout.preferredWidth = 400;

        // Placeholder for headset detection
        var placeholderGO = new GameObject("HeadsetPlaceholder");
        placeholderGO.transform.SetParent(contentAreaParent, false);
        var placeholderText = placeholderGO.AddComponent<TextMeshProUGUI>();
        placeholderText.text = "[Colleague will add headset detection UI here]";
        placeholderText.fontSize = 12;
        placeholderText.color = new Color(0.7f, 0.7f, 0.7f);
        var placeholderLayout = placeholderGO.AddComponent<LayoutElement>();
        placeholderLayout.preferredHeight = 50;
        placeholderLayout.preferredWidth = 400;

        // Connect Button
        var buttonGO = new GameObject("ConnectButton");
        buttonGO.transform.SetParent(contentAreaParent, false);
        var buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 1f);
        var buttonComponent = buttonGO.AddComponent<Button>();
        var buttonLayout = buttonGO.AddComponent<LayoutElement>();
        buttonLayout.preferredHeight = 40;
        buttonLayout.preferredWidth = 400;

        // Button Text
        var buttonTextGO = new GameObject("Text");
        buttonTextGO.transform.SetParent(buttonGO.transform, false);
        var buttonText = buttonTextGO.AddComponent<TextMeshProUGUI>();
        buttonText.text = "Connect to VR Headset";
        buttonText.fontSize = 14;
        buttonText.alignment = TextAlignmentOptions.Center;
        var buttonTextRect = buttonTextGO.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;

        buttonComponent.onClick.AddListener(() => 
        {
            Debug.Log("Connect to VR clicked - Colleague will implement VR detection here");
        });
    }

    private static void SetupContentLayout(Transform contentAreaParent)
    {
        // Remove existing layout if present
        var existingLayout = contentAreaParent.GetComponent<VerticalLayoutGroup>();
        if (existingLayout != null)
            Object.DestroyImmediate(existingLayout);

        // Add Vertical Layout Group
        var layoutGroup = contentAreaParent.gameObject.AddComponent<VerticalLayoutGroup>();
        layoutGroup.spacing = 15;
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
