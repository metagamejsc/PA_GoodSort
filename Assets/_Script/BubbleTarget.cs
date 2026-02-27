using UnityEngine;
using UnityEngine.EventSystems;

public class BubbleTarget : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private int bubbleElementId; // item id theo hình bong bóng
    [SerializeField] private GameObject bubbleVisual; // optional: object muốn ẩn sau khi win

    private BubbleRoomController roomController;

    public int BubbleElementId => bubbleElementId;
    public GameObject BubbleVisual => bubbleVisual != null ? bubbleVisual : gameObject;

    public void Initialize(BubbleRoomController controller)
    {
        roomController = controller;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //roomController?.OnBubbleClicked(this);
    }
}