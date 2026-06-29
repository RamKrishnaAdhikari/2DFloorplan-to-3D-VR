using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// Attach to any UI button. Smoothly scales up on hover and squishes on press.
[DisallowMultipleComponent]
public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler,  IPointerUpHandler
{
    [Tooltip("Scale when hovering")]
    public float hoverScale = 1.08f;
    [Tooltip("Scale when pressed")]
    public float pressScale = 0.93f;
    [Tooltip("Seconds to reach the target scale")]
    public float duration   = 0.10f;

    private Vector3 _baseScale;
    private Coroutine _anim;

    private void Awake()           => _baseScale = transform.localScale;
    public void OnPointerEnter(PointerEventData _) => Animate(_baseScale * hoverScale);
    public void OnPointerExit(PointerEventData _)  => Animate(_baseScale);
    public void OnPointerDown(PointerEventData _)  => Animate(_baseScale * pressScale);
    public void OnPointerUp(PointerEventData _)    => Animate(_baseScale * hoverScale);

    private void Animate(Vector3 target)
    {
        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(ScaleTo(target));
    }

    private IEnumerator ScaleTo(Vector3 target)
    {
        Vector3 from = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            // Cubic ease-out so it feels snappy
            float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
            transform.localScale = Vector3.LerpUnclamped(from, target, e);
            yield return null;
        }
        transform.localScale = target;
    }
}
