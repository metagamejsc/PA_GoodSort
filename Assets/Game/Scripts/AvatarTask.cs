using System.Collections.Generic;
using DG.Tweening;
using HAVIGAME;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvatarTask : MonoBehaviour
{
    [Header("Task Data")]
    public List<TaskData> taskDataList = new List<TaskData>();

    [Header("Avatar (Spine UI)")]
    public SkeletonGraphic avatarSkeleton;

    [SpineAnimation()]
    public string animIdle;

    [SpineAnimation()]
    public string animWin;

    [SpineAnimation()]
    public string animLose;

    [Header("Task UI")]
    public List<Image> lstImage;
    public List<TextMeshProUGUI> lstQlt;
    public List<GameObject> tickObjects;
    public AnimationCurve moveCurve;

    private bool _losePlayed;

    public void SetAvatarSkeleton(SkeletonDataAsset dataAsset)
    {
        if (avatarSkeleton == null || dataAsset == null) return;

        avatarSkeleton.skeletonDataAsset = dataAsset;
        avatarSkeleton.Initialize(true);
        PlayIdle();
    }

    public void PlayIdle()
    {
        if (avatarSkeleton == null) return;
        avatarSkeleton.AnimationState.SetAnimation(0, animIdle, true);
    }

    /// <summary>
    /// Play win 1 lần, xong tự quay lại idle.
    /// </summary>
    public void PlayWin()
    {
        if (avatarSkeleton == null) return;

        avatarSkeleton.AnimationState.SetAnimation(0, animWin, false);
        avatarSkeleton.AnimationState.AddAnimation(0, animIdle, true, 0f);
    }

    public void PlayLose(bool loop = true)
    {
        if (avatarSkeleton == null) return;
        avatarSkeleton.AnimationState.SetAnimation(0, animLose, loop);
    }

    public void PlayLoseOnce()
    {
        if (_losePlayed) return;
        _losePlayed = true;
        PlayLose(loop: true);
    }

    public void Init()
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            lstImage[i].gameObject.SetActive(true);
            ElementDatabase.Instance.TryGetDataById(taskDataList[i].id, out ElementData elementData);
            var a = Instantiate(elementData.Prefab, lstImage[i].transform);
            lstImage[i].sprite = a.spriteRenderer.sprite;
            //lstImage[i].color=new Color(1,1,1,0.7f);
            a.gameObject.SetActive(false);
            lstQlt[i].text = taskDataList[i].qlt.ToString();
        }
    }

    public bool FillItem(int id, float timeDelay = 0)
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            if (id == taskDataList[i].id)
            {
                taskDataList[i].qlt--;
                UpdateText();

                // ✅ Win khi FillItem = true
                PlayWin();

                if (taskDataList[i].qlt <= 0)
                {
                    lstImage[i].material = null;
                    tickObjects[i].SetActive(true);
                    taskDataList.RemoveAt(i);
                    lstImage.RemoveAt(i);
                    lstQlt.RemoveAt(i);
                    tickObjects.RemoveAt(i);
                }
                return true;
            }
        }
        return false;
    }

    public void UpdateText()
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            lstQlt[i].text = taskDataList[i].qlt.ToString();
        }
    }

    public void RemoveTaskData()
    {
        if (taskDataList.Count == 0)
        {
            TaskComplete();
        }
    }

    public void TaskComplete()
    {
        // ✅ Win khi TaskComplete
        PlayWin();
        
        AvatarTaskManager.Instance.PlayTaskCompleteVfx(transform.position);
        AvatarTaskManager.Instance.avatarTasks.Remove(this);
        // Giữ nguyên logic scale/destroy như cũ
        transform.DOMoveX(transform.position.x-15, 1f).SetEase(moveCurve).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}

[System.Serializable]
public class TaskData
{
    public int id;
    public int qlt;
    public TaskData(int id, int qlt)
    {
        this.id = id;
        this.qlt = qlt;
    }
}
