using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetItem : MonoBehaviour
{
    public ElementData[] items;
    public Image imageItem;
    public int idTarget = 0;
    bool isRandom = false;
    void Start()
    {
        //imageItem.sprite = items[0].Prefab.GetSprite();
        // print("ID" + items[0].Id);
        isRandom = false;
        RandomItem();
    }
    public void RandomItem()
    {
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
            else
            {
                randomIndex = 42;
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
            else
            {
                //9
                randomIndex = UnityEngine.Random.Range(42, items.Length);
            }
        }

        //randomIndex = Mathf.Min(randomIndex, items.Length - 1);
        idTarget = items[randomIndex].Id;
        imageItem.sprite = items[randomIndex].Prefab.GetSprite();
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
