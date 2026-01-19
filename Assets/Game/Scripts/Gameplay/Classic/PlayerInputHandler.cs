using UnityEngine;
using UnityEngine.EventSystems;

public interface IPlayerInputListener {
    void OnPointerDown(Vector3 screenPoint);
    void OnPointerMove(Vector3 screenPoint);
    void OnPointerUp(Vector3 screenPoint);
    void OnPointerClick(Vector3 screenPoint);
    void OnFocus(bool isFocus);
}

public class PlayerInputHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerClickHandler {
    public bool active = true;

    [SerializeField]private IPlayerInputListener listener;
    [SerializeField]private int pointerId;

    public IPlayerInputListener Listener => listener;
    public bool IsDragging => pointerId != int.MinValue;

    private void OnEnable() {
        pointerId = int.MinValue;
    }


    public void SetListener(IPlayerInputListener listener) {
        this.listener = listener;
        this.pointerId = int.MinValue;
    }

    public void RemoveListener() {
        this.listener = null;
    }

    public void ResetState() {
        pointerId = int.MinValue;
    }

    public void OnFocus(bool isFocus) {
        ResetState();

        if (!active) return;

        if (listener != null) {
            listener.OnFocus(isFocus);
        }
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (!active) return;
        if (pointerId != int.MinValue) return;
        LunaManager.ins.HideStartCard();
        
        pointerId = eventData.pointerId;

        if (listener != null) {
            listener.OnPointerDown(eventData.position);
            
        }
        else
        {
            Debug.Log("listener = null");
        }
    }


    public void OnPointerUp(PointerEventData eventData) {
        if (!active) return;
        if (eventData.pointerId != pointerId) return;
        
        ResetState();

        if (listener != null) {
            listener.OnPointerUp(eventData.position);
        }
    }

    public void OnPointerClick(PointerEventData eventData) {
        if (!active) return;

        if (listener != null) {
            listener.OnPointerClick(eventData.position);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!active) return;

        if (eventData.pointerId != pointerId) return;

        if (listener != null) {
            listener.OnPointerMove(eventData.position);
        }
    }
}
