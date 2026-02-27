using System;
using System.Collections.Generic;
using DG.Tweening;
using HAVIGAME.UI;
using UnityEngine;

public class DragDropTutorial : Tutorial {
    public static DragDropTutorial Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField] private TutorialPointer pointer;
    [SerializeField]private ClassicLevelController classicLevelController;
    public override bool Playable => true;
    public override bool IsPlaying => delayTween != null || pointer.IsPlaying;

    private Tween delayTween;
    [SerializeField] private List<Cell> hintCells;
    public override void OnLevelStarted() {
        base.OnLevelStarted();
    }

    private void Start()
    {
       StartTutorial(0.3f);
    }
    [ContextMenu("Find")]
    public void Find()
    {
        StartTutorial(2f);
    }
    
    public override void StartTutorial(float delay) {
        delayTween?.Kill();
        delayTween = null;

        delayTween = DOVirtual.DelayedCall(delay, () => {
            

            if (classicLevelController == null) return;
            
            var cellsSource = (hintCells != null && hintCells.Count > 0)
                ? hintCells
                : classicLevelController.Cells;
            if (LevelHelper.FindHints(cellsSource, out Slot from, out Slot to))
            {
                pointer.Show(
                    classicLevelController,
                    from.transform.position + new Vector3(0, 0.5f, 0),
                    to.transform.position + new Vector3(0, 0.5f, 0),
                    1
                );
            }
            /*if (LevelHelper.FindHints(classicLevelController.Cells, out Slot from, out Slot to)) {
                pointer.Show(classicLevelController, from.transform.position + new Vector3(0, 0.5f, 0), to.transform.position + new Vector3(0, 0.5f, 0), 1);
            }*/

            delayTween = null;
        });
    }

    private void OnDisable()
    {
        //StopTutorial();
    }

    public override void StopTutorial() {
        pointer.Stop();
        delayTween?.Kill();
        delayTween = null;
    }
}
