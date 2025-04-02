using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class TextZoomTween : MonoBehaviour
{
    [Header("References")]
    public Image textToZoom;

    [Header("Animation Settings")]
    public float zoomDuration = 1f;
    public float minScale = 0.8f;    // Increased minimum scale for subtler effect
    public float maxScale = 1.2f;    // Reduced maximum scale for subtler effect
    public Ease easeType = Ease.InOutQuad;  // Smooth easing
    public float delayBetweenLoops = 0.1f;  // Small delay between animations

    private Sequence zoomSequence;

    void Start()
    {
        InitializeZoomAnimation();
    }

    void InitializeZoomAnimation()
    {
        // Kill any existing sequence
        zoomSequence?.Kill();

        // Create new sequence
        zoomSequence = DOTween.Sequence();

        // Set initial scale
        textToZoom.transform.localScale = Vector3.one * minScale;

        // Create smooth loop
        zoomSequence
            .Append(textToZoom.transform
                .DOScale(maxScale, zoomDuration)
                .SetEase(easeType))
            .AppendInterval(delayBetweenLoops)
            .Append(textToZoom.transform
                .DOScale(minScale, zoomDuration)
                .SetEase(easeType))
            .AppendInterval(delayBetweenLoops)
            .SetLoops(-1);  // Infinite loops
    }

    void OnDisable()
    {
        // Clean up
        zoomSequence?.Kill();
        zoomSequence = null;
    }
}
