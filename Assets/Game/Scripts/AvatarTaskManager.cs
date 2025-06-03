using System;
using System.Collections;
using System.Collections.Generic;
using HAVIGAME;
using UnityEngine;
using Random = UnityEngine.Random;

public class AvatarTaskManager : MonoBehaviour
{
    public static AvatarTaskManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public ClassicLevelController classicLevelController;
    public int[] group;
    public float timeSpawn = 3f;
    
    public AvatarTask avatarTaskPrefab;
    public Transform transSpawnAvatarTask;
    public Transform posSpawnAvatarTask;
    public Dictionary<int,int> taskDataListLayer;

    public List<AvatarTask> avatarTasks;
    public RectTransform posLineUpAvatarTask;
    private RectTransform canvasRect;
    public Canvas canvas;
    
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
    public IEnumerator IeSpawmAvatarTask()
    {
        yield return new WaitForSeconds(timeSpawn);
        InitTask();
        AvatarTask avatarTask = Instantiate(avatarTaskPrefab, posSpawnAvatarTask);
        int a = Random.Range(1, 4);
        for (int j = 0; j < a; j++)
        {
            int id = Random.Range(0, taskDataListLayer.Count);
            int qlt = Random.Range(1, 4);
            if (qlt> taskDataListLayer[id])
            {
                qlt= taskDataListLayer[id];
            }
            else
            {
                taskDataListLayer[id] -= qlt;
            }
            avatarTask.taskDataList.Add(new TaskData(id,qlt));
            avatarTask.Init();
        }
        avatarTasks.Add(avatarTask);
        /*while (true)
        {
            yield return new WaitForSeconds(timeSpawn);
            AvatarTask avatarTask = Instantiate(avatarTaskPrefab, transform);
            int a = Random.Range(1, 4);
            for (int j = 0; j < a; j++)
            {
                avatarTask.taskDataList.Add(new TaskData()
                {
                    id = bag.Next().Id,
                    qlt = Random.Range(1, 4)
                });
                avatarTask.Init();
            }
            avatarTasks.Add(avatarTask);
        }*/
    }
    
    
    IEnumerator SpawnAvatarTask()
    {
        yield return new WaitForSeconds(1);
        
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
        
        InitTask();
        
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
}
