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

    [Header("UI - Distance")]
    public Slider distanceSlider;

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
        AvatarTaskManager.Instance.CheckTutorial();
        PlayWin();
        AvatarTaskManager.Instance.PlayTaskCompleteVfx(transform.position);
        LunaManager.ins.CheckTaskShowEndCard();
        AvatarTaskManager.Instance.avatarTasks.Remove(this);
        transform.DOMoveX(transform.position.x - 15, 1f).SetEase(moveCurve).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    public void UpdateDistanceToEdge()
    {
        if (distanceSlider == null || AvatarTaskManager.Instance.leftEdgeTransform == null || AvatarTaskManager.Instance.posSpawnAvatarTask == null) return;

        RectTransform rt = GetComponent<RectTransform>();
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        float leftMostX = corners[0].x;
        for (int i = 1; i < corners.Length; i++)
        {
            if (corners[i].x < leftMostX)
                leftMostX = corners[i].x;
        }

        float spawnX = AvatarTaskManager.Instance.posSpawnAvatarTask.position.x;
        float endX = AvatarTaskManager.Instance.leftEdgeTransform.position.x;

        float totalDistance = spawnX - endX;
        float currentDistance = Mathf.Clamp(leftMostX - endX, 0, totalDistance);
        float normalized = Mathf.Clamp01(currentDistance / totalDistance);

        distanceSlider.value = normalized;

        // Đổi màu theo khoảng cách
        Image fillImage = distanceSlider.fillRect.GetComponent<Image>();
        if (normalized <= 0.2f)
            fillImage.color = Color.red;
        else if (normalized <= 0.5f)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.green;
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
