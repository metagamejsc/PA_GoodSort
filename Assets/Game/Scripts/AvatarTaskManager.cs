using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using HAVIGAME;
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
    public float timeSpawn = 3f;
    
    public AvatarTask avatarTaskPrefab;
    public Sprite[] avatarTaskImages;
    public Transform transSpawnAvatarTask;
    public Transform posSpawnAvatarTask;
    public Dictionary<int,int> taskDataListLayer;

    public List<AvatarTask> avatarTasks;
    public RectTransform posLineUpAvatarTask;
    private RectTransform canvasRect;
    public Canvas canvas;
    public Transform lineMove;
    public float speedLine;
    public GameObject warningObject;
    
    public void InitTask()
    {
        taskDataListLayer = new Dictionary<int, int>();
        for (int i = 0; i < classicLevelController.Cells.Count; i++)
        {
            for (int j = 0; j < classicLevelController.Cells[i].Slots.Length; j++)
            {
                if (classicLevelController.Cells[i].Slots[j].View.Data==null)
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

    private void Start()
    {
        speedLine = LunaManager.ins.speedLineMoving;
        canvasRect = canvas.GetComponent<RectTransform>();
        StartCoroutine(SpawnAvatarTask());
        
    }

    public bool CheckFillTarget(int id,out AvatarTask avatarTask)
    {
        Debug.LogWarning(id);
        for (int i = 0; i < avatarTasks.Count; i++)
        {
            if (avatarTasks[i].FillItem(id))
            {
                avatarTask= avatarTasks[i];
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
        if (worldObject != null && posLineUpAvatarTask != null)
        {
            Vector2 screenPos = Camera.main.WorldToScreenPoint(worldObject);
            Vector2 anchoredPos;

            // Chuyển từ screen space sang local position của canvas
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPos,
                canvas.worldCamera,
                out anchoredPos);
            // Gán trực tiếp vào anchoredPosition
            posLineUpAvatarTask.anchoredPosition = anchoredPos;
        }
        yield return new WaitForSeconds(1);
        lineMove.DOMoveX(-(-lineMove.position.x+speedLine), 1f).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear);
        InitTask();
        var rand=0;
        while (HasAvailableTasks(taskDataListLayer))
        {
            AvatarTask avatarTask = Instantiate(avatarTaskPrefab, posSpawnAvatarTask.position,Quaternion.identity,transSpawnAvatarTask);
            int amountToTake = Random.Range(1, 4); // Muốn lấy 1–3 nhiệm vụ mỗi lần

            for (int j = 0; j < amountToTake && HasAvailableTasks(taskDataListLayer); j++)
            {
                int selectedKey = GetRandomKeyWithRemainingCount(taskDataListLayer);
                if (selectedKey != -1)
                {
                    int qlt = Random.Range(1, 4);
                    qlt = Mathf.Min(qlt, taskDataListLayer[selectedKey]); // Đảm bảo qlt <= value

                    avatarTask.taskDataList.Add(new TaskData(selectedKey, qlt));
                    taskDataListLayer[selectedKey] -= qlt; // Trừ đi số lượng đã lấy
                }
            }
            avatarTask.avatarImage.sprite = avatarTaskImages[rand];
            rand++;
            if (rand >= avatarTaskImages.Length)
            {
                rand = 0; // Reset nếu đã dùng hết ảnh
            }
            avatarTask.Init();
            avatarTasks.Add(avatarTask);
            yield return new WaitForSeconds(timeSpawn);
        }

        Debug.Log("Không còn nhiệm vụ khả dụng.");
    }

// Hàm kiểm tra xem còn nhiệm vụ nào khả dụng không
    bool HasAvailableTasks(Dictionary<int, int> dict)
    {
        foreach (var pair in dict)
        {
            if (pair.Value > 0) return true;
        }
        return false;
    }

// Hàm lấy ngẫu nhiên một Key có Value > 0
    int GetRandomKeyWithRemainingCount(Dictionary<int, int> dict)
    {
        List<int> availableKeys = new List<int>();
        foreach (var pair in dict)
        {
            if (pair.Value > 0)
            {
                availableKeys.Add(pair.Key);
            }
        }

        if (availableKeys.Count == 0) return -1;
        return availableKeys[Random.Range(0, availableKeys.Count)];
    }

    void Update()
    {
        if (IsUIOutOfLeftEdge() && !LunaManager.ins.isCreativeEnd)
        {
            lineMove.DOKill();
            LunaManager.ins.ShowEndCard();
        }

        if (LunaManager.ins.isCreativeEnd)
        {
            warningObject.GetComponent<AudioSource>().mute = true;
        }
        if (IsUINearLeftEdge())
        {
            warningObject.SetActive(true);
        }
        else
        {
            warningObject.SetActive(false);
        }
    }

    public bool IsUIOutOfLeftEdge()
    {
        if (avatarTasks.Count==0)
        {
            return false;
        }

        if (avatarTasks[0].taskDataList.Count==0)
        {
            return false;
        }
        
        // Lấy rect của Canvas (giả sử Canvas là root)
        RectTransform canvasRect = this.canvas.GetComponent<RectTransform>();
        RectTransform uiElement = avatarTasks[0].GetComponent<RectTransform>();

        // Tính toán vị trí world của 4 góc UI element
        Vector3[] corners = new Vector3[4];
        uiElement.GetWorldCorners(corners);

        // Chuyển từ world space → screen space
        Camera canvasCamera = null;
        Canvas canvas = uiElement.GetComponentInParent<Canvas>();
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            // Overlay thì dùng trực tiếp position
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = RectTransformUtility.WorldToScreenPoint(null, corners[i]);
            }
        }
        else
        {
            canvasCamera = canvas.worldCamera;
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = RectTransformUtility.WorldToScreenPoint(canvasCamera, corners[i]);
            }
        }

        // So sánh x của góc trái (corners[0]) với mép trái màn hình
        float leftMostX = corners.Min(c => c.x); // Góc trái nhất

        return leftMostX < 0f;
    }
    public bool IsUINearLeftEdge(float threshold = 50f)
    {
        if (avatarTasks.Count==0)
        {
            return false;
        }

        if (avatarTasks[0].taskDataList.Count==0)
        {
            return false;
        }
        
        RectTransform canvas = this.canvas.GetComponent<RectTransform>();
        RectTransform uiElement = avatarTasks[0].GetComponent<RectTransform>();

        Vector3[] corners = new Vector3[4];
        uiElement.GetWorldCorners(corners);

        Camera canvasCamera = null;
        Canvas canvasComponent = uiElement.GetComponentInParent<Canvas>();

        if (canvasComponent.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = RectTransformUtility.WorldToScreenPoint(null, corners[i]);
            }
        }
        else
        {
            canvasCamera = canvasComponent.worldCamera;
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = RectTransformUtility.WorldToScreenPoint(canvasCamera, corners[i]);
            }
        }

        float leftMostX = corners.Min(c => c.x);
        
        threshold = canvasCamera.pixelWidth / 6;
        // Trả về true nếu UI nằm trong khoảng [0, threshold] tính từ mép trái
        return leftMostX >= 0 && leftMostX <= threshold;
    }
}
