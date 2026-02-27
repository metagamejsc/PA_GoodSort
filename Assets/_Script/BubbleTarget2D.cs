using System.Collections.Generic;
using UnityEngine;

public class BubbleTarget2D : MonoBehaviour
{
    [Header("Mini level item")]
    [SerializeField] private int bubbleElementId; // item id dùng cho mini-level

    [Header("Completion Icon (show after win)")]
    [SerializeField] private Sprite completionIcon;                 // icon muốn show sau khi hoàn thành
    [SerializeField] private SpriteRenderer fallbackSpriteRenderer; // nếu không set completionIcon thì lấy từ đây

    [Header("Visual")]
    [SerializeField] private GameObject bubbleVisual;
    [SerializeField] private bool hideBubbleOnComplete = true;

    [Header("Room state switch after complete")]
    [SerializeField] private List<GameObject> disableOnComplete = new List<GameObject>();
    [SerializeField] private List<GameObject> enableOnComplete = new List<GameObject>();

    private BubbleRoomController roomController;
    private bool isDisabled;
    private bool isCompleted;

    public int BubbleElementId => bubbleElementId;
    public bool IsCompleted => isCompleted;
    public GameObject BubbleVisual => bubbleVisual != null ? bubbleVisual : gameObject;

    public void Initialize(BubbleRoomController controller)
    {
        roomController = controller;

        // auto fill fallback nếu chưa gán
        if (fallbackSpriteRenderer == null)
            fallbackSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetDisabled(bool value)
    {
        isDisabled = value;
    }
    public void HandleClick()
    {
        if (isDisabled || isCompleted || LunaManager.ins.isCreativeEnd) return;
        roomController?.OnBubbleClicked(this);
    }
    private void OnMouseDown()
    {
        /*if (isDisabled || isCompleted || LunaManager.ins.isCreativeEnd) return;
        roomController?.OnBubbleClicked(this);*/
    }

    /// <summary>
    /// Lấy icon để show popup sau khi win:
    /// ưu tiên completionIcon, nếu null thì lấy sprite của bubble
    /// </summary>
    public Sprite GetCompletionIcon()
    {
        if (completionIcon != null) return completionIcon;
        if (fallbackSpriteRenderer != null) return fallbackSpriteRenderer.sprite;
        return null;
    }

    public void ApplyCompletedState()
    {
        isCompleted = true;
        isDisabled = true;

        if (hideBubbleOnComplete && BubbleVisual != null)
            BubbleVisual.SetActive(false);

        foreach (var go in disableOnComplete)
        {
            if (go != null) go.SetActive(false);
        }

        foreach (var go in enableOnComplete)
        {
            if (go != null) go.SetActive(true);
        }
    }
}