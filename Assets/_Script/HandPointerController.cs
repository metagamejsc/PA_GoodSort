using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HandPointerController : MonoBehaviour
{
    [Header("Pointer")]
    public Transform handPointer;        // có thể là RectTransform hoặc Transform thường
    public bool pointerIsUI = true;      // true nếu handPointer nằm trong Canvas

    [Header("Canvas refs (chỉ cần nếu pointerIsUI = true)")]
    public Canvas canvas;                // canvas chứa handPointer
    public Camera uiCamera;              // để null nếu Canvas = Screen Space Overlay

    [Header("Move")]
    public float moveDuration = 0.5f;
    public float delayBetweenMoves = 1f;
    public bool loop = true;

    [Header("Targets (UI hoặc World)")]
    public Transform[] slots;

    [Header("Highlight")]
    public Color defaultColor = Color.black;
    public Color highlightColor = Color.cyan;
    public float highlightScale = 1.2f;
    public float defaultScale = 1.2f;

    private Transform currentSlot;
    private RectTransform pointerRT;
    private RectTransform canvasRT;

    void Awake()
    {
        pointerRT = handPointer as RectTransform;
        if (pointerIsUI && canvas != null) canvasRT = canvas.transform as RectTransform;
    }

    void Start()
    {
        if (handPointer == null || slots == null || slots.Length == 0) return;
        defaultScale = slots[0].localScale.x; // lấy scale mặc định từ slot đầu tiên
        StartCoroutine(TutorialLoop());
    }

    private void OnEnable()
    {
        if (handPointer == null || slots == null || slots.Length == 0) return;
        StartCoroutine(TutorialLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        /*if (handPointer != null) handPointer.gameObject.SetActive(false);
        if (currentSlot != null)
        {
            currentSlot.localScale = Vector3.one * defaultScale;
            SetTargetColor(currentSlot, defaultColor);
            currentSlot = null;
        }*/
    }

    private IEnumerator TutorialLoop()
    {
        handPointer.gameObject.SetActive(true);

        do
        {
            yield return new WaitForSeconds(delayBetweenMoves);

            foreach (var slot in slots)
            {
                if (slot == null) continue;
                if (!IsTargetOnScreen(slot)) continue;   // ✅ không hiển thị thì bỏ qua

                ChangeSlotVisual(slot);

                Vector3 dest = GetPointerDestinationForTarget(slot);
                yield return MovePointerTo(dest);

                yield return new WaitForSeconds(delayBetweenMoves);
            }

        } while (loop);
    }

    // ===== Visibility check =====
    private bool IsTargetOnScreen(Transform t)
    {
        if (!t.gameObject.activeInHierarchy) return false;

        // UI target (RectTransform)
        var rt = t as RectTransform;
        if (rt != null)
        {
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);

            for (int i = 0; i < 4; i++)
            {
                Vector3 sp = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[i]);
                if (sp.z >= 0 &&
                    sp.x >= 0 && sp.x <= Screen.width &&
                    sp.y >= 0 && sp.y <= Screen.height)
                    return true; // chỉ cần 1 góc nằm trong màn hình là coi như thấy
            }
            return false;
        }

        // World target
        Camera cam = Camera.main;
        if (cam == null) return true; // nếu không có camera main thì không thể check chuẩn, cho qua

        Vector3 vp = cam.WorldToViewportPoint(t.position);
        if (vp.z <= 0f) return false; // nằm sau camera
        if (vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) return false;

        return true;
    }

    // ===== Pointer destination =====
    private Vector3 GetPointerDestinationForTarget(Transform target)
    {
        if (!pointerIsUI) return target.position; // pointer world -> đi thẳng world pos

        // pointer UI -> đổi target về screen, rồi về local canvas
        Camera cam = uiCamera; // null nếu overlay
        Vector3 screenPos;

        var targetRT = target as RectTransform;
        if (targetRT != null)
            screenPos = RectTransformUtility.WorldToScreenPoint(cam, targetRT.position);
        else
            screenPos = Camera.main != null ? Camera.main.WorldToScreenPoint(target.position) : target.position;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRT, screenPos, cam, out localPoint
        );

        // MovePointerTo dùng Vector3, nên trả Vector3 local (anchoredPosition)
        return new Vector3(localPoint.x, localPoint.y, 0f);
    }

    // ===== Move pointer =====
    private IEnumerator MovePointerTo(Vector3 dest)
    {
        float elapsed = 0f;

        if (pointerIsUI && pointerRT != null)
        {
            Vector3 start = pointerRT.anchoredPosition3D;
            Vector3 end = dest;

            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                pointerRT.anchoredPosition3D = Vector3.Lerp(start, end, elapsed / moveDuration);
                yield return null;
            }
            pointerRT.anchoredPosition3D = end;
        }
        else
        {
            Vector3 start = handPointer.position;
            Vector3 end = dest;
            ConfigDatabase.Instance.AudioConfig.buttonPress.Play();
            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                handPointer.position = Vector3.Lerp(start, end, elapsed / moveDuration);
                yield return null;
            }
            handPointer.position = end;
        }
    }

    // ===== Visual Highlight (UI Image / SpriteRenderer / Renderer) =====
    private void ChangeSlotVisual(Transform newSlot)
    {
        if (currentSlot != null)
        {
            currentSlot.localScale = Vector3.one*defaultScale;
            SetTargetColor(currentSlot, defaultColor);
        }

        newSlot.localScale = Vector3.one * highlightScale;
        SetTargetColor(newSlot, highlightColor);
        currentSlot = newSlot;
    }

    private void SetTargetColor(Transform t, Color color)
    {
        var img = t.GetComponent<Image>();
        if (img != null) { img.color = color; return; }

        var sr = t.GetComponent<SpriteRenderer>();
        if (sr != null) { sr.color = color; return; }

        var r = t.GetComponent<Renderer>();
        if (r != null && r.material != null) r.material.color = color;
    }
}