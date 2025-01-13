using UnityEngine;

public abstract class DragItem : MonoBehaviour {
    public static readonly Vector3 normalOffset = Vector3.zero;
    public static readonly Vector3 draggingOffset = new Vector3(0, 0, -1f);
    public static readonly Vector3 normalScale = Vector3.one;
    public static readonly Vector3 draggingScale = Vector3.one;
    public const float smoothSpeed = 20f;

    protected Vector3 targetPosition;
    protected Vector3 targetScale;
    private bool isMoving;

    [SerializeField] private Transform dragTarget;

    public Transform DragTarget => dragTarget;
    public virtual Vector3 NormalScale => normalScale;
    public virtual Vector3 DraggingScale => draggingScale;

    public virtual void ResetPositions() {
        isMoving = false;
        targetPosition = normalOffset;
        targetScale = NormalScale;
        dragTarget.localRotation = Quaternion.identity;
        dragTarget.localScale = targetScale;
        dragTarget.localPosition = targetPosition;
    }

    public virtual void BeginMove(Vector3 position) {
        isMoving = true;
        targetPosition = position + draggingOffset;
        targetScale = DraggingScale;
    }

    public virtual void Move(Vector3 position) {
        targetPosition = position + draggingOffset;
        targetScale = DraggingScale;
    }

    public virtual void EndMove(Vector3 position) {
        isMoving = false;
        targetPosition = normalOffset;
        targetScale = NormalScale;
    }

    private void Update() {
        if (dragTarget != null) {
            if (isMoving) {
                dragTarget.position = Vector3.Lerp(DragTarget.position, targetPosition, smoothSpeed * Time.deltaTime);
                dragTarget.localScale = Vector3.Lerp(DragTarget.localScale, targetScale, smoothSpeed * Time.deltaTime);
            }
            else {
                dragTarget.localPosition = Vector3.Lerp(DragTarget.localPosition, targetPosition, smoothSpeed * Time.deltaTime);
                dragTarget.localScale = Vector3.Lerp(DragTarget.localScale, targetScale, smoothSpeed * Time.deltaTime);
            }
        }
    }
}
