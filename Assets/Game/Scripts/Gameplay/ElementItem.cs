using UnityEngine;
using DG.Tweening;
using HAVIGAME;

public class ElementItem : MonoBehaviour
{
    public static readonly Color normalColor = Color.white;
    public static readonly Color disabledColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    public static readonly int baseColorHash = Shader.PropertyToID("_BaseColor");

    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer shader;
    [SerializeField] bool is3D = false;

    private Tween scaleTween;
    private Tween moveTween;

    private void OnEnable()
    {
        meshRenderer.gameObject.SetActive(is3D);
        if (spriteRenderer != null)
        {
            spriteRenderer?.gameObject.SetActive(!is3D);
            shader.color = new Color(0, 0, 0, 0);
            //shader.sprite = spriteRenderer.sprite;
        }
    }

    public Bounds GetBounds()
    {
        return meshRenderer.bounds;
    }

    public void ShowNormalState()
    {
        meshRenderer.material.SetColor(baseColorHash, normalColor);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
            shader.gameObject.SetActive(true);
        }
    }

    public void ShowDisabledState()
    {
        meshRenderer.material.SetColor(baseColorHash, disabledColor);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = disabledColor;
            shader.gameObject.SetActive(false);
        }
    }
    public Sprite GetSprite()
    {
        return spriteRenderer != null ? spriteRenderer.sprite : null;
    }

    Tween bounceTween;
    public void PlayBounce(Vector3 scale, float duration, float delay = 0, Ease ease = Ease.Linear, bool instant = false, TweenCallback onCompleted = null)
    {
        bounceTween?.Kill(true);
        bounceTween = null;

        if (instant || transform.localScale == scale)
        {
            bounceTween = null;
            transform.localScale = scale;
            onCompleted?.Invoke();
        }
        else
        {
            Vector3 originScale = transform.localScale;
            bounceTween = transform.DOScale(scale, duration)
                .SetEase(ease)
                .SetRecyclable(true)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(() =>
                {
                    bounceTween = null;
                    transform.localScale = originScale;
                    onCompleted?.Invoke();
                });
        }
    }

    public void LocalScale(Vector3 scale, float duration, float delay = 0, Ease ease = Ease.Linear, bool instant = false, TweenCallback onCompleted = null)
    {
        bounceTween?.Kill(true);
        scaleTween?.Kill();
        scaleTween = null;

        if (instant || transform.localScale == scale)
        {
            scaleTween = null;
            transform.localScale = scale;
            onCompleted?.Invoke();
        }
        else
        {
            scaleTween = transform.DOScale(scale, duration)
                .SetDelay(delay)
                .SetEase(ease)
                .SetRecyclable(true)
                .OnComplete(() =>
                {
                    scaleTween = null;
                    transform.localScale = scale;
                    onCompleted?.Invoke();
                });
        }
    }

    public void Move(Vector3 position, float duration, float delay = 0, Ease ease = Ease.Linear, bool instant = false, TweenCallback onCompleted = null)
    {
        moveTween?.Kill();
        moveTween = null;

        if (instant || transform.position == position)
        {
            moveTween = null;
            transform.position = position;
            onCompleted?.Invoke();
        }
        else
        {
            moveTween = transform.DOMove(position, duration)
                .SetDelay(delay)
                .SetEase(ease)
                .SetRecyclable(true)
                .OnComplete(() =>
                {
                    moveTween = null;
                    transform.position = position;
                    onCompleted?.Invoke();
                });
        }
    }

    public void LocalMove(Vector3 position, float duration, float delay = 0, Ease ease = Ease.Linear, bool instant = false, TweenCallback onCompleted = null)
    {
        moveTween?.Kill();
        moveTween = null;

        if (instant || transform.localPosition == position)
        {
            moveTween = null;
            transform.localPosition = position;
            onCompleted?.Invoke();
        }
        else
        {
            moveTween = transform.DOLocalMove(position, duration)
                .SetDelay(delay)
                .SetEase(ease)
                .SetRecyclable(true)
                .OnComplete(() =>
                {
                    moveTween = null;
                    transform.localPosition = position;
                    onCompleted?.Invoke();
                });
        }
    }

    public void Destroy()
    {
        scaleTween?.Kill();
        scaleTween = null;

        moveTween?.Kill();
        moveTween = null;

        this.Recycle();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(1, 2, 1));
    }
}
