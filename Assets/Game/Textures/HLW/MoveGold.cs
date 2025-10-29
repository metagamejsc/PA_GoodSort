using System;
using System.Collections;
using UnityEngine;

public class ArcMover : MonoBehaviour
{
    public Transform Target;

    [Header("Timing")]
    [Min(0f)] public float Duration = 1.0f;
    [Min(0f)] public float Delay = 0.0f;
    public bool AutoStart = true;

    [Header("Curve / Arc")]
    [Tooltip("Độ cong của vòng cung. Tăng lên để cong nhiều hơn.")]
    public float ArcStrength = 0.3f;

    [Tooltip("Trục tham chiếu để xác định 'trái'. Với game 3D đi trên mặt đất, để Vector3.up.")]
    public Vector3 UpAxis = Vector3.up;

    [Header("Ease")]
    public EaseMode Ease = EaseMode.EaseInOut;
    public AnimationCurve CustomEase = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("Gizmos")]
    public bool ShowPreviewGizmo = true;
    [Range(6, 64)] public int GizmoSegments = 24;
    public Color GizmoColor = new Color(0.3f, 0.8f, 1f, 0.9f);

    public Action OnComplete;   // Callback khi xong

    Coroutine _running;

    public enum EaseMode
    {
        Linear,
        EaseIn,        // t^2
        EaseOut,       // 1 - (1 - t)^2
        EaseInOut,     // smoothstep
        EaseOutCubic,  // cubic gentle finish
        Custom
    }

    void Start()
    {
        Target = GameTutorial.ins.targetGold;
        if (AutoStart && Target != null)
            StartMove();
    }

    [ContextMenu("Start Move")]
    public void StartMove()
    {
        if (Target == null)
        {
            Debug.LogWarning("[ArcMover] Target is null.");
            return;
        }

        if (_running != null) StopCoroutine(_running);
        _running = StartCoroutine(IE_MoveArc(transform, Target.position));
    }

    public void StartMoveTo(Vector3 worldDestination)
    {
        if (_running != null) StopCoroutine(_running);
        _running = StartCoroutine(IE_MoveArc(transform, worldDestination));
    }

    IEnumerator IE_MoveArc(Transform mover, Vector3 end)
    {
        Vector3 start = mover.position;

        if (Delay > 0f)
            yield return new WaitForSeconds(Delay);

        // Tính control point để tạo vòng cung sang TRÁI
        Vector3 dir = (end - start);
        float dist = dir.magnitude;
        Vector3 dirNorm = dist > 1e-5f ? dir / dist : Vector3.forward;

        // "Trái" = UpAxis x Dir (quy tắc bàn tay phải)
        Vector3 left = Vector3.Cross(UpAxis.normalized, dirNorm).normalized;
        if (left.sqrMagnitude < 1e-5f) left = Vector3.left; // fallback

        // Control point ở giữa đường + đẩy sang trái theo ArcStrength
        Vector3 mid = (start + end) * 0.5f;
        Vector3 control = mid + left * (ArcStrength * dist);

        float t = 0f;
        float dur = Mathf.Max(0.0001f, Duration);

        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = ApplyEase(Mathf.Clamp01(t));
            mover.position = BezierQuadratic(start, control, end, e);
            yield return null;
        }

        mover.position = end;

        // Callback & log
        OnComplete?.Invoke();
        MoveDone();
        _running = null;
    }
    void MoveDone()
    {
        //Debug.Log("movedone");
        Destroy(gameObject);
        GameTutorial.ins.UpdateGold(15);
    }
    // Quadratic Bézier: B(t) = (1−t)^2 P0 + 2(1−t)t C + t^2 P2
    static Vector3 BezierQuadratic(Vector3 p0, Vector3 c, Vector3 p2, float t)
    {
        float u = 1f - t;
        return (u * u) * p0 + 2f * u * t * c + (t * t) * p2;
    }

    float ApplyEase(float t)
    {
        switch (Ease)
        {
            case EaseMode.Linear:
                return t;
            case EaseMode.EaseIn:
                return t * t;
            case EaseMode.EaseOut:
                {
                    float u = 1f - t;
                    return 1f - u * u;
                }
            case EaseMode.EaseInOut:
                // smoothstep
                return t * t * (3f - 2f * t);
            case EaseMode.EaseOutCubic:
                {
                    float u = 1f - t;
                    return 1f - u * u * u;
                }
            case EaseMode.Custom:
                return CustomEase != null ? Mathf.Clamp01(CustomEase.Evaluate(t)) : t;
            default:
                return t;
        }
    }

    void OnDrawGizmos()
    {
        if (!ShowPreviewGizmo) return;
        if (Target == null) return;

        Vector3 start = Application.isPlaying ? transform.position : transform.position;
        Vector3 end = Target.position;

        Vector3 dir = (end - start);
        float dist = dir.magnitude;
        if (dist < 1e-4f) return;

        Vector3 dirNorm = dir / Mathf.Max(dist, 1e-5f);
        Vector3 left = Vector3.Cross(UpAxis.normalized, dirNorm).normalized;
        if (left.sqrMagnitude < 1e-5f) left = Vector3.left;

        Vector3 mid = (start + end) * 0.5f;
        Vector3 control = mid + left * (ArcStrength * dist);

        Gizmos.color = GizmoColor;
        Vector3 prev = start;
        int segs = Mathf.Max(6, GizmoSegments);

        for (int i = 1; i <= segs; i++)
        {
            float t = i / (float)segs;
            Vector3 p = BezierQuadratic(start, control, end, t);
            Gizmos.DrawLine(prev, p);
            prev = p;
        }
    }
}
