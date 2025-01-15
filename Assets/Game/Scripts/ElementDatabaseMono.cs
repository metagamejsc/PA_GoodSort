using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementDatabaseMono : MonoBehaviour
{
    public static ElementDatabaseMono Instance;
    public List<ElementData> lstElementDatas;
    private void Awake()
    {
        Instance = this;
    }
    
    public bool TryGetDataById(int id, out ElementData data) {
        Debug.Log("dfdfdfdfdf");
        for (int i = 0; i < lstElementDatas.Count; i++)
        {
            if (id==lstElementDatas[i].Id)
            {
                data = lstElementDatas[i];
                return true;
            }
        }
        data=null;
        return false;
    }
}
