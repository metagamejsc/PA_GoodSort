using System.Collections;
using System.Collections.Generic;
using HAVIGAME;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvatarTask : MonoBehaviour
{
    public List<TaskData> taskDataList=new List<TaskData>();
    public List<Image> lstImage;
    public List<TextMeshProUGUI> lstQlt;
    public void Init()
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            lstImage[i].gameObject.SetActive(true);
            ElementDatabase.Instance.TryGetDataById(taskDataList[i].id, out ElementData elementData);
            var a=Instantiate(elementData.Prefab,lstImage[i].transform);
            lstImage[i].sprite = a.spriteRenderer.sprite;
            a.gameObject.SetActive(false);
            lstQlt[i].text = taskDataList[i].qlt.ToString();
        }
    }

    public bool FillItem(int id)
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            if (id== taskDataList[i].id)
            {
                taskDataList[i].qlt--;
                UpdateText();
                if (taskDataList[i].qlt <= 0)
                {
                    RemoveTaskData(i);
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

    public void RemoveTaskData(int i)
    {
        taskDataList.RemoveAt(i);
        lstImage.RemoveAt(i);
        lstQlt.RemoveAt(i);
        if (taskDataList.Count == 0)
        {
            TaskComplete();
            AvatarTaskManager.Instance.avatarTasks.RemoveAt(this.transform.GetSiblingIndex());
            Destroy(gameObject);
        }
    }

    public void TaskComplete()
    {
        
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
