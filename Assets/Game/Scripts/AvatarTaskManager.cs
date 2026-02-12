// Updated AvatarTaskManager.cs with fixed Transform-based edge checking
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using HAVIGAME;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AvatarTaskManager : MonoBehaviour
{
    public static AvatarTaskManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public ClassicLevelController classicLevelController;
    public bool isTutorial = false;
    public float timeSpawn = 3f;

    public AvatarTask avatarTaskPrefab;

    [Header("Avatars (Spine SkeletonDataAsset)")]
    public SkeletonDataAsset[] avatarTaskSkeletonAssets;

    public Transform transSpawnAvatarTask;
    public Transform posSpawnAvatarTask;
    public Dictionary<int, int> taskDataListLayer;

    public List<AvatarTask> avatarTasks;
    public RectTransform posLineUpAvatarTask;
    private RectTransform canvasRect;
    public Canvas canvas;
    public Transform lineMove;
    public float speedLine;
    public GameObject warningObject;
    //--
    public GameObject BlurTutorial;

    private bool _loseTriggered;

    public Transform leftEdgeTransform; // Transform mốc kiểm tra endgame

    public void InitTask()
    {
        taskDataListLayer = new Dictionary<int, int>();
        for (int i = 0; i < classicLevelController.Cells.Count; i++)
        {
            for (int j = 0; j < classicLevelController.Cells[i].Slots.Length; j++)
            {
                if (classicLevelController.Cells[i].Slots[j].View.Data == null)
                {
                    Debug.LogWarning($"Cell {i}, Slot {j} has no data.");
                    continue;
                }
                if (taskDataListLayer.ContainsKey(classicLevelController.Cells[i].Slots[j].View.Data.Id))
                {
                    taskDataListLayer[classicLevelController.Cells[i].Slots[j].View.Data.Id]++;
                }
                else
                {
                    taskDataListLayer.Add(classicLevelController.Cells[i].Slots[j].View.Data.Id, 1);
                }
            }
        }

        foreach (var VARIABLE in taskDataListLayer)
        {
            Debug.Log($"Group: {VARIABLE.Key}, Count: {VARIABLE.Value}");
        }
    }

    void Start()
    {
        _loseTriggered = false;
        speedLine = LunaManager.ins.speedLineMoving;
        canvasRect = canvas.GetComponent<RectTransform>();

        //StartCoroutine(SpawnAvatarTask());
    }
    public void CheckTutorial()
    {
        if (!isTutorial)
        {
            isTutorial = true;
            BlurTutorial.SetActive(false);
            lineMove.DOMoveX(-(-lineMove.position.x + speedLine), 1f).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear);
        }
        else
        {
            print("Đã hoàn thành tutorial rồi");
        }
    }

    public bool CheckFillTarget(int id, out AvatarTask avatarTask)
    {
        Debug.LogWarning(id);
        for (int i = 0; i < avatarTasks.Count; i++)
        {
            if (avatarTasks[i].FillItem(id))
            {
                avatarTask = avatarTasks[i];
                return true;
            }
        }
        avatarTask = null;
        return false;
    }

    IEnumerator SpawnAvatarTask()
    {
        yield return new WaitForSeconds(0.05f);
        Vector3 worldObject = new Vector3(classicLevelController.Generator.Bounds.center.x, classicLevelController.Generator.Ymax, 0);
        if (posLineUpAvatarTask != null)
        {
            Vector2 screenPos = Camera.main.WorldToScreenPoint(worldObject);
            Vector2 anchoredPos;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPos,
                canvas.worldCamera,
                out anchoredPos);

            posLineUpAvatarTask.anchoredPosition = anchoredPos;
        }

        yield return new WaitForSeconds(0.1f);
        //lineMove.DOMoveX(-(-lineMove.position.x + speedLine), 1f).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear);

        InitTask();

        var rand = 0;
        _loseTriggered = false;

        while (HasAvailableTasks(taskDataListLayer) && !LunaManager.ins.isCreativeEnd)
        {
            AvatarTask avatarTask = Instantiate(avatarTaskPrefab, posSpawnAvatarTask.position, Quaternion.identity, transSpawnAvatarTask);
            int amountToTake = 3;

            for (int j = 0; j < amountToTake && HasAvailableTasks(taskDataListLayer); j++)
            {
                int selectedKey = GetRandomKeyWithRemainingCount(taskDataListLayer);
                if (selectedKey != -1)
                {
                    int qlt = 1;
                    qlt = Mathf.Min(qlt, taskDataListLayer[selectedKey]);

                    avatarTask.taskDataList.Add(new TaskData(selectedKey, qlt));
                    taskDataListLayer[selectedKey] -= qlt;
                }
            }

            if (avatarTaskSkeletonAssets != null && avatarTaskSkeletonAssets.Length > 0)
            {
                avatarTask.SetAvatarSkeleton(avatarTaskSkeletonAssets[rand]);
                rand++;
                if (rand >= avatarTaskSkeletonAssets.Length) rand = 0;
            }
            else
            {
                Debug.LogWarning("avatarTaskSkeletonAssets is empty - please assign SkeletonDataAsset in Inspector.");
            }

            avatarTask.Init();
            avatarTasks.Add(avatarTask);

            yield return new WaitForSeconds(timeSpawn);
        }

        Debug.Log("Không còn nhiệm vụ khả dụng.");
    }

    bool HasAvailableTasks(Dictionary<int, int> dict)
    {
        foreach (var pair in dict)
        {
            if (pair.Value > 0) return true;
        }
        return false;
    }

    int GetRandomKeyWithRemainingCount(Dictionary<int, int> dict)
    {
        List<int> availableKeys = new List<int>();
        foreach (var pair in dict)
        {
            if (pair.Value > 0) availableKeys.Add(pair.Key);
        }

        if (availableKeys.Count == 0) return -1;
        return availableKeys[Random.Range(0, availableKeys.Count)];
    }

    void Update()
    {
        foreach (var task in avatarTasks)
        {
            task.UpdateDistanceToEdge();
        }
        if (IsUIOutOfLeftEdge() && !LunaManager.ins.isCreativeEnd)
        {
            if (!_loseTriggered && avatarTasks != null && avatarTasks.Count > 0)
            {
                avatarTasks[0].PlayLoseOnce();
                _loseTriggered = true;
            }

            lineMove.DOKill();
            LunaManager.ins.ShowEndCard();
        }

        if (LunaManager.ins.isCreativeEnd)
        {
            warningObject.GetComponent<AudioSource>().mute = true;
        }
        warningObject.SetActive(IsUINearLeftEdge(3));
    }

    public bool IsUIOutOfLeftEdge()
    {
        if (avatarTasks.Count == 0 || avatarTasks[0].taskDataList.Count == 0 || leftEdgeTransform == null) return false;

        RectTransform uiElement = avatarTasks[0].GetComponent<RectTransform>();
        Vector3[] corners = new Vector3[4];
        uiElement.GetWorldCorners(corners);

        float leftMostX = corners[0].x;
        for (int i = 1; i < corners.Length; i++)
        {
            if (corners[i].x < leftMostX)
                leftMostX = corners[i].x;
        }

        return leftMostX < leftEdgeTransform.position.x;
    }

    public bool IsUINearLeftEdge(float threshold = 1f) // threshold = khoảng cách world space (VD: 0.5 đơn vị Unity)
    {
        if (avatarTasks.Count == 0 || avatarTasks[0].taskDataList.Count == 0 || leftEdgeTransform == null) return false;

        RectTransform uiElement = avatarTasks[0].GetComponent<RectTransform>();
        Vector3[] corners = new Vector3[4];
        uiElement.GetWorldCorners(corners);

        float leftMostX = corners[0].x;
        for (int i = 1; i < corners.Length; i++)
        {
            if (corners[i].x < leftMostX)
                leftMostX = corners[i].x;
        }

        float markerX = leftEdgeTransform.position.x;
        float distance = leftMostX - markerX;

        return distance >= 0f && distance <= threshold;
    }


    public void PlayTaskCompleteVfx(Vector3 worldPosition, int comboIndex = -1)
    {
        if (ConfigDatabase.Instance == null || ConfigDatabase.Instance.VfxConfig == null) return;

        var vfxCfg = ConfigDatabase.Instance.VfxConfig;
        var arr = vfxCfg.mergeComboText;

        if (arr != null && arr.Length > 0)
        {
            int idx = comboIndex >= 0 ? Mathf.Clamp(comboIndex, 0, arr.Length - 1) : Random.Range(0, arr.Length);
            var vfx = arr[idx];
            if (vfx != null)
            {
                vfx.Play(worldPosition, Quaternion.identity);
                return;
            }
        }

        if (vfxCfg.merge != null)
        {
            vfxCfg.merge.Play(worldPosition, Quaternion.identity);
        }
    }
}
