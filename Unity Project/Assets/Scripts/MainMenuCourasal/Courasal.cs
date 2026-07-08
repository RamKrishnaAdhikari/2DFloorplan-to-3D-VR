using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Courasal : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private RawImage targetImage;
    [SerializeField] private float swapInterval = 5f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float zoomAmount = 0.18f;
    [SerializeField] private float zoomDuration = 3f;

    [Header("Image Source")]
    [SerializeField] private string imageFolderPath = "Assets/Courasal Images";

    private readonly List<Texture2D> images = new List<Texture2D>();
    private int currentIndex = 0;
    private bool isTransitioning = false;
    private RectTransform imageRectTransform;
    private RectTransform zoomContainer;

    private void Start()
    {
        if (targetImage == null)
            targetImage = GetComponent<RawImage>();

        if (targetImage == null)
        {
            Debug.LogError("No RawImage assigned to Courasal script.");
            enabled = false;
            return;
        }

        imageRectTransform = targetImage.GetComponent<RectTransform>();
        CreateZoomContainer();
        LoadImages();

        if (images.Count == 0)
        {
            Debug.LogWarning("No carousel images found. Make sure JPG/PNG files exist in the configured image folder.");
            return;
        }

        targetImage.texture = images[0];
        targetImage.color = Color.white;
        StartCoroutine(RunCarousel());
    }

    private void LoadImages()
    {
        images.Clear();

        var discoveredImages = DiscoverImagesFromDisk();
        if (discoveredImages.Count > 0)
        {
            images.AddRange(discoveredImages);
            return;
        }

        var resourcesImages = Resources.LoadAll<Texture2D>("Courasal Images");
        images.AddRange(resourcesImages);
    }

    private List<Texture2D> DiscoverImagesFromDisk()
    {
        var loadedImages = new List<Texture2D>();

        foreach (string directory in GetCandidateDirectories())
        {
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                continue;

            foreach (string filePath in Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly)
                         .Where(path => IsSupportedImageFile(path))
                         .OrderBy(path => path))
            {
                byte[] imageBytes = File.ReadAllBytes(filePath);
                Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (texture.LoadImage(imageBytes))
                {
                    loadedImages.Add(texture);
                }
            }

            if (loadedImages.Count > 0)
                break;
        }

        return loadedImages;
    }

    private IEnumerable<string> GetCandidateDirectories()
    {
        var candidates = new List<string>();

        if (!string.IsNullOrWhiteSpace(imageFolderPath))
        {
            string normalizedPath = imageFolderPath.Replace("\\", "/").Trim('/');
            candidates.Add(imageFolderPath);

            if (normalizedPath.StartsWith("Assets/"))
            {
                normalizedPath = normalizedPath.Substring("Assets/".Length);
            }

            candidates.Add(Path.Combine(Application.dataPath, normalizedPath));
            candidates.Add(Path.Combine(Application.dataPath, "..", imageFolderPath));
        }

        candidates.Add(Path.Combine(Application.dataPath, "Courasal Images"));
        candidates.Add(Path.Combine(Application.dataPath, "..", "Assets", "Courasal Images"));
        candidates.Add(Path.Combine(Application.streamingAssetsPath, "Courasal Images"));
        candidates.Add(Path.Combine(Application.dataPath, "Resources", "Courasal Images"));

        return candidates.Where(path => !string.IsNullOrWhiteSpace(path)).Distinct();
    }

    private bool IsSupportedImageFile(string path)
    {
        string extension = Path.GetExtension(path).ToLowerInvariant();
        return extension == ".png" || extension == ".jpg" || extension == ".jpeg" || extension == ".bmp" || extension == ".tif" || extension == ".tiff";
    }

    private void CreateZoomContainer()
    {
        if (imageRectTransform == null)
            return;

        var parent = imageRectTransform.parent;
        if (parent == null)
            return;

        var containerGo = new GameObject("CarouselZoomContainer");
        var rectTransform = containerGo.AddComponent<RectTransform>();
        zoomContainer = rectTransform;
        zoomContainer.SetParent(parent, false);
        CopyRectTransform(imageRectTransform, zoomContainer);
        containerGo.AddComponent<RectMask2D>();

        targetImage.transform.SetParent(zoomContainer, false);
        targetImage.rectTransform.anchorMin = Vector2.zero;
        targetImage.rectTransform.anchorMax = Vector2.one;
        targetImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        targetImage.rectTransform.sizeDelta = Vector2.zero;
        targetImage.rectTransform.anchoredPosition = Vector2.zero;
        targetImage.rectTransform.localRotation = Quaternion.identity;
        targetImage.rectTransform.localScale = Vector3.one;
    }

    private void CopyRectTransform(RectTransform source, RectTransform target)
    {
        target.localPosition = source.localPosition;
        target.localRotation = source.localRotation;
        target.localScale = source.localScale;
        target.anchorMin = source.anchorMin;
        target.anchorMax = source.anchorMax;
        target.pivot = source.pivot;
        target.sizeDelta = source.sizeDelta;
        target.anchoredPosition = source.anchoredPosition;
    }

    private void ResetZoom()
    {
        if (targetImage != null)
            targetImage.rectTransform.localScale = Vector3.one;
    }

    private IEnumerator RunCarousel()
    {
        while (true)
        {
            yield return new WaitForSeconds(swapInterval);
            yield return StartCoroutine(SwitchToNextImage());
        }
    }

    private IEnumerator SwitchToNextImage()
    {
        if (isTransitioning || images.Count == 0)
            yield break;

        isTransitioning = true;

        int nextIndex = (currentIndex + 1) % images.Count;
        Texture2D nextTexture = images[nextIndex];

        float elapsed = 0f;
        float transitionDuration = fadeDuration * 2f;
        float displayTime = Mathf.Max(0.0001f, swapInterval - transitionDuration);

        Vector3 startScale = targetImage.rectTransform.localScale;
        Vector3 endScale = new Vector3(Mathf.Max(1f, startScale.x + zoomAmount), Mathf.Max(1f, startScale.y + zoomAmount), 1f);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            targetImage.color = Color.Lerp(Color.white, Color.clear, t);
            yield return null;
        }

        targetImage.texture = nextTexture;
        targetImage.color = Color.clear;

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            targetImage.color = Color.Lerp(Color.clear, Color.white, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < displayTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / displayTime);
            if (targetImage != null)
            {
                float scale = Mathf.Lerp(startScale.x, endScale.x, t);
                targetImage.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < displayTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / displayTime);
            if (targetImage != null)
            {
                float scale = Mathf.Lerp(endScale.x, startScale.x, t);
                targetImage.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
            yield return null;
        }

        currentIndex = nextIndex;
        isTransitioning = false;
    }
}
