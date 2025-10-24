using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TargetItem : MonoBehaviour
{
    public ElementData[] items;
    public GameObject ItemGO;
    public Image imageItem;
    public int idTarget = 0;
    public bool isRandom = false;
    void Start()
    {
        //imageItem.sprite = items[0].Prefab.GetSprite();
        // print("ID" + items[0].Id);
        //isRandom = false;
        RandomItem();
    }
    public void RandomItem()
    {
        ItemGO.transform.localScale = Vector3.zero;
        int randomIndex;
        if (!isRandom)
        {
            isRandom = true;
            if (int.Parse(LunaManager.ins.elementGroup) == 1)
            {
                randomIndex = 7;
            }
            else if (int.Parse(LunaManager.ins.elementGroup) == 4)
            {
                randomIndex = 26;
            }
            else if (int.Parse(LunaManager.ins.elementGroup) == 9)
            {
                randomIndex = 42;
            }
            else
            {
                randomIndex = 8;
            }
        }
        else
        {
            if (int.Parse(LunaManager.ins.elementGroup) == 1)
            {
                //1
                randomIndex = UnityEngine.Random.Range(0, 19);
            }
            else if (int.Parse(LunaManager.ins.elementGroup) == 4)
            {
                //4
                randomIndex = UnityEngine.Random.Range(20, 41);
            }
            else if (int.Parse(LunaManager.ins.elementGroup) == 9)
            {
                //9
                randomIndex = UnityEngine.Random.Range(42, items.Length);
            }
            else
            {
                //9
                randomIndex = UnityEngine.Random.Range(0, 32);
            }
        }
        print("Random Index Target: " + randomIndex);
        //randomIndex = Mathf.Min(randomIndex, items.Length - 1);
        idTarget = items[randomIndex].Id;
        imageItem.sprite = items[randomIndex].Prefab.GetSprite();
        ItemGO.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.Linear);
    }
    public void CheckItemTarget(int id)
    {
        if (id == idTarget)
        {
            RandomItem();
            //plus score
            LunaManager.ins.scoreFillBar.AddMergePoints();
        }
    }
}
