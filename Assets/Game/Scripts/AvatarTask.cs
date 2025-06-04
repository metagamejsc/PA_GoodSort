using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using HAVIGAME;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvatarTask : MonoBehaviour
{
    public List<TaskData> taskDataList=new List<TaskData>();
    public Image avatarImage;
    public List<Image> lstImage;
    public List<TextMeshProUGUI> lstQlt;
    public List<GameObject> tickObjects;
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

    public bool FillItem(int id,float timeDelay=0)
    {
        for (int i = 0; i < taskDataList.Count; i++)
        {
            if (id== taskDataList[i].id)
            {
                taskDataList[i].qlt--;
                UpdateText();
                if (taskDataList[i].qlt <= 0)
                {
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
        //AvatarTaskManager.Instance.avatarTasks.RemoveAt(this.transform.GetSiblingIndex());
        AvatarTaskManager.Instance.avatarTasks.Remove(this);
        ConfigDatabase.Instance.VfxConfig.merge.Play(transform.position, Quaternion.identity);
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(() =>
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
