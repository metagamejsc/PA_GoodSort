using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BubbleCompletionView : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image iconImage;
    [SerializeField] private float showDuration = 0.8f;
    [SerializeField] private float fadeDuration = 0.25f;

    private Tween currentTween;

    private void Awake()
    {
        HideImmediate();
    }

    public void Show(Sprite icon, Action onComplete = null)
    {
        if (root != null) root.SetActive(true);

        if (iconImage != null)
            iconImage.sprite = icon;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = true;

            currentTween?.Kill();
            Sequence seq = DOTween.Sequence();
            seq.Append(canvasGroup.DOFade(1f, fadeDuration));
            seq.AppendInterval(showDuration);
            seq.Append(canvasGroup.DOFade(0f, fadeDuration));
            seq.OnComplete(() =>
            {
                if (root != null) root.SetActive(false);
                canvasGroup.blocksRaycasts = false;
                onComplete?.Invoke();
            });
            currentTween = seq;
        }
        else
        {
            // fallback nếu chưa setup CanvasGroup
            onComplete?.Invoke();
        }
    }

    public void HideImmediate()
    {
        currentTween?.Kill();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        if (root != null) root.SetActive(false);
    }
}