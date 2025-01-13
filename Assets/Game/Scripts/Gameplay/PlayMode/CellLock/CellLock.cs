using TMPro;
using UnityEngine;
using Spine.Unity;
using DG.Tweening;

public class CellLock : MonoBehaviour
{
    [Tooltip("Value must be greater than 4!!!")]
    [SerializeField] private int hitsToBreak = 0;
    [SerializeField] private GameObject hitsToBreakGameObj;
    [SerializeField] private TextMeshProUGUI hitsToBreakText;

    [SerializeField] private SkeletonGraphicUI skeletonGraphicUI;
    [SerializeField, SpineAnimation] string[] animationQueue;

    private CellLockManager cellLockManager;
    public bool IsLocked
    {
        get
        {
            return hitsToBreak > 0;
        }
    }

    public void Init(CellLockManager cellLockManager)
    {
        this.cellLockManager = cellLockManager;
    }

    private void OnEnable()
    {
        hitsToBreakGameObj.SetActive(true);
        UpdateUI();
    }

    private void OnValidate()
    {
        if (hitsToBreak >= 4)
        {
            hitsToBreakGameObj.SetActive(true);
            gameObject.SetActive(true);
        }
        else
        {
            hitsToBreak = 0;
            hitsToBreakGameObj.SetActive(false);
            gameObject.SetActive(false);
        }
        UpdateUI();
    }

    private void BreakSeft()
    {
        Break();
    }

    public bool Break(bool isAds = false)
    {
        hitsToBreak = isAds ? 0 : hitsToBreak - 1;

        bool isBreaked = !IsLocked;
        UpdateUI();

        if(isBreaked)
        {
           //ConfigDatabase.Instance.AudioConfig.breakSound.Play();
            if(isAds)
            {
                cellLockManager?.ResestQueue();
            }
        }
        return isBreaked;
    }

    private void UpdateUI()
    {
        hitsToBreakText?.SetText(hitsToBreak.ToString());

        switch(hitsToBreak)
        {
            case 4:
                skeletonGraphicUI.PlayAnimation(animationQueue[0], true);
                break;
            case 3:
                skeletonGraphicUI.PlayAnimation(animationQueue[1], false, () =>
                {
                    skeletonGraphicUI.PlayAnimation(animationQueue[2], true);
                });
                break;
            case 2:
                skeletonGraphicUI.PlayAnimation(animationQueue[3], false, () =>
                {
                    skeletonGraphicUI.PlayAnimation(animationQueue[4], true);
                });
                break;
            case 1:
                skeletonGraphicUI.PlayAnimation(animationQueue[5], false, () =>
                {
                    skeletonGraphicUI.PlayAnimation(animationQueue[6], true);
                });
                break;
            case 0:
                DOVirtual.DelayedCall(2f, () =>
                {
                    this.gameObject.SetActive(false);
                });
                hitsToBreakGameObj.SetActive(false);
                skeletonGraphicUI.PlayAnimation(animationQueue[7], false, () =>
                {
                    this.gameObject.SetActive(false);
                });
                break;
        }
    }

    [ContextMenu("Check in bound")]
    public void IsCanBreak()
    {
        /*ClassicLevelController classicLevelController = GameController.Instance.LevelController as ClassicLevelController;

        Log.Debug(classicLevelController.Generator.Bounds.Contains((Vector2)this.transform.position).ToString());*/
    }
}
