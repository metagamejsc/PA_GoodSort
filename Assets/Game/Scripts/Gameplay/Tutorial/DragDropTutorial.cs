using System;
using DG.Tweening;
using HAVIGAME.UI;
using UnityEngine;

public class DragDropTutorial : Tutorial {
    [SerializeField] private TutorialPointer pointer;
    [SerializeField]private ClassicLevelController classicLevelController;
    public override bool Playable => true;
    public override bool IsPlaying => delayTween != null || pointer.IsPlaying;

    private Tween delayTween;

    public override void OnLevelStarted() {
        base.OnLevelStarted();
    }

    private void Start()
    {
       //Invoke(nameof(StartTutorial2),1.1f);
    }
    [ContextMenu("Find")]
    public void Find()
    {
        //StartTutorial(2f);
    }
    
    public override void StartTutorial(float delay) {
        delayTween?.Kill();
        delayTween = null;

        delayTween = DOVirtual.DelayedCall(delay, () => {
            

            if (classicLevelController == null) return;

            if (LevelHelper.FindHints(classicLevelController.Cells, out Slot from, out Slot to)) {
                pointer.Show(classicLevelController, from.transform.position + new Vector3(0, 0.5f, 0), to.transform.position + new Vector3(0, 0.5f, 0), 1);
            }

            delayTween = null;
        });
    }
    public void StartTutorial2() {
      
            if (classicLevelController == null) return;
            
            for (int i = 0; i < classicLevelController.Cells.Count; i++)
            {
                for (int j = 0; j < classicLevelController.Cells[i].Slots.Length; j++)
                {
                    if (classicLevelController.Cells[i].Slots[j].View.HasElement)
                    {
                        Debug.Log("____"+classicLevelController.Cells[i].Slots[j].View.Data.Id);
                        Debug.Log(AvatarTaskManager.Instance.avatarTasks[0].taskDataList[0].id);
                        if (classicLevelController.Cells[i].Slots[j].View.Data.Id==AvatarTaskManager.Instance.avatarTasks[0].taskDataList[0].id)
                        {
                            pointer.transform.position=classicLevelController.Cells[i].Slots[j].transform.position;
                            Debug.Log("StartTutorial2"+classicLevelController.Cells[i].name);
                            return;
                        }
                    }
                }
            };
    }
    private void OnDisable()
    {
        StopTutorial();
    }

    public override void StopTutorial() {
        pointer.Stop();
        delayTween?.Kill();
        delayTween = null;
    }
}
