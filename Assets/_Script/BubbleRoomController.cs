using UnityEngine;
using System.Collections.Generic;

public class BubbleRoomController : MonoBehaviour
{
    [Header("Room")]
    [SerializeField] private GameObject roomRoot;
    [SerializeField] public List<BubbleTarget2D> bubbles;

    [Header("Mini Level")]
    [SerializeField] private ClassicLevelController classicLevelController;
    [SerializeField] private GameObject levelRoot;

    [Header("Completion UI")]
    [SerializeField] private BubbleCompletionView completionView;

    [Header("Config")]
    [SerializeField] private int defaultItemId = 101;
    [SerializeField] private GameObject tutorialHand;

    private BubbleTarget2D currentSelectedBubble;
    private bool isPlayingMiniLevel;

    private void Start()
    {
        foreach (var b in bubbles)
        {
            if (b != null) b.Initialize(this);
        }

        ShowRoom();
        HideLevel();
    }

    public void OnBubbleClicked(BubbleTarget2D bubble)
    {
        if (bubble == null || isPlayingMiniLevel|| LunaManager.ins.isCreativeEnd) return;
        if (!bubble.gameObject.activeInHierarchy) return;
        if (bubble.IsCompleted) return;
        tutorialHand.SetActive(false);
        isPlayingMiniLevel = true;
        currentSelectedBubble = bubble;

        HideRoom();
        ShowLevel();

        classicLevelController.StartBubbleMiniLevel(
            defaultItemId,
            bubble.BubbleElementId,
            3,
            onWin: OnMiniLevelWin,
            onLose: OnMiniLevelLose
        );
    }

    private void OnMiniLevelWin()
    {
        HideLevel();

        if (currentSelectedBubble == null)
        {
            ShowRoom();
            isPlayingMiniLevel = false;
            return;
        }

        // LẤY ICON TỪ BUBBLE (KHÔNG DÙNG ID / ElementData)
        Sprite rewardIcon = currentSelectedBubble.GetCompletionIcon();

        if (completionView != null)
        {
            completionView.Show(rewardIcon, () =>
            {
                CompleteBubbleAndReturnToRoom();
            });
        }
        else
        {
            CompleteBubbleAndReturnToRoom();
        }
    }

    private void CompleteBubbleAndReturnToRoom()
    {
        if (currentSelectedBubble != null)
        {
            currentSelectedBubble.ApplyCompletedState();
            currentSelectedBubble = null;
        }

        ShowRoom();
        isPlayingMiniLevel = false;
    }

    private void OnMiniLevelLose()
    {
        HideLevel();
        ShowRoom();

        currentSelectedBubble = null;
        isPlayingMiniLevel = false;
    }

    private void ShowRoom() => roomRoot?.SetActive(true);
    private void HideRoom() => roomRoot?.SetActive(false);
    private void ShowLevel() => levelRoot?.SetActive(true);
    private void HideLevel() => levelRoot?.SetActive(false);
}