using System;
using DG.Tweening;
using HAVIGAME.UI;
using UnityEngine;

public class DragDropTutorial : Tutorial
{
    [SerializeField] private TutorialPointer pointer;
    [SerializeField] private ClassicLevelController classicLevelController;
    [SerializeField] private Transform startTransform; // Changed to Transform
    [SerializeField] private Transform endTransform;
    public override bool Playable => true;
    public override bool IsPlaying => delayTween != null || pointer.IsPlaying;

    private Tween delayTween;

    public override void OnLevelStarted()
    {
        base.OnLevelStarted();
    }

    private void Start()
    {
        StartTutorial(1f);
    }
    [ContextMenu("Find")]
    public void Find()
    {
        StartTutorial(1f);
    }

    public override void StartTutorial(float delay)
    {
        // delayTween?.Kill();
        // delayTween = null;

        // delayTween = DOVirtual.DelayedCall(delay, () =>
        // {

        //     Slot sourceSlot = sourceSlot = classicLevelController.Cells[15].Slots[1];
        //     if (classicLevelController == null) return;

        //     if (LevelHelper.FindHints(classicLevelController.Cells, out sourceSlot, out Slot to))
        //     {
        //         pointer.Show(classicLevelController, sourceSlot.transform.position + new Vector3(0, 0.5f, 0), to.transform.position + new Vector3(0, 0.5f, 0), 1);
        //     }

        //     delayTween = null;
        // });
        delayTween?.Kill();
        delayTween = null;

        delayTween = DOVirtual.DelayedCall(delay, () =>
        {
            if (classicLevelController == null) return;

            // Use predefined positions instead of finding slots
            pointer.Show(
                classicLevelController,
                startTransform.position + new Vector3(0, 0.5f, 0),
                endTransform.position + new Vector3(0, 0.5f, 0),
                1
            );

            delayTween = null;
        });
    }
    //----------------------------------------------
    // public override void StartTutorial(float delay)
    // {
    //     delayTween?.Kill();
    //     delayTween = null;

    //     delayTween = DOVirtual.DelayedCall(delay, () =>
    //     {
    //         if (classicLevelController == null) return;

    //         // Only look at slot 15
    //         Slot sourceSlot = FindSlot15();
    //         if (sourceSlot != null)
    //         {
    //             Slot targetSlot = FindMatchingSlotBelow14(sourceSlot);
    //             if (targetSlot != null)
    //             {
    //                 pointer.Show(classicLevelController,
    //                            sourceSlot.transform.position + new Vector3(0, 0.5f, 0),
    //                            targetSlot.transform.position + new Vector3(0, 0.5f, 0),
    //                            1);
    //             }
    //         }

    //         delayTween = null;
    //     });
    // }

    // private Slot FindSlot15()
    // {
    //     foreach (var cell in classicLevelController.Cells)
    //     {
    //         // Only check slot 15
    //         if (cell.Slots.Length > 15)
    //         {
    //             var slot = cell.Slots[15];
    //             if (!slot.IsEmpty && !slot.Cell.IsLocked)
    //             {
    //                 return slot;
    //             }
    //         }
    //     }
    //     return null;
    // }

    // private Slot FindMatchingSlotBelow14(Slot sourceSlot)
    // {
    //     if (sourceSlot == null) return null;

    //     foreach (var cell in classicLevelController.Cells)
    //     {
    //         // Only check slots 0-14
    //         for (int i = 0; i < 14; i++)
    //         {
    //             if (i >= cell.Slots.Length) continue;

    //             var slot = cell.Slots[i];
    //             if (slot.IsEmpty && !slot.Cell.IsLocked)
    //             {
    //                 // Check if this would create a match
    //                 if (LevelHelper.FindHints(classicLevelController.Cells, out sourceSlot, out slot))
    //                 {
    //                     return slot;
    //                 }
    //             }
    //         }
    //     }
    //     return null;
    // }
    //----------------------------------------------
    private void OnDisable()
    {
        StopTutorial();
    }

    public override void StopTutorial()
    {
        LunaManager.ins.canMove = true;
        pointer.Stop();
        delayTween?.Kill();
        delayTween = null;
    }
}
