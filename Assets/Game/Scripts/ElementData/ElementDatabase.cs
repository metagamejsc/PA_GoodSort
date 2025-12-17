using System.Collections.Generic;using UnityEngine;
using HAVIGAME;

[CreateAssetMenu(fileName = "ElementDatabase", menuName = "Database/ElementDatabase")]
public class ElementDatabase : MonoBehaviour{
    
    public static ElementDatabase Instance;

    public List<ElementData> lstElementDatas;

    private void Awake()
    {
        Instance = this;
    }

    public bool TryGetDataById(int id, out ElementData data)
    {
        for (int i = 0; i < lstElementDatas.Count; i++)
        {
            if (id == lstElementDatas[i].Id)
            {
                data = lstElementDatas[i];
                return true;
            }
        }
        data = null;
        return false;
    }
    public ElementData GetDataByIndex(int index)
    {
        if (lstElementDatas == null || index < 0 || index >= lstElementDatas.Count)
        {
            Debug.LogWarning($"Invalid index: {index}");
            return null;
        }

        return lstElementDatas[index];
    }

    public int GetCount()
    {
        return lstElementDatas != null ? lstElementDatas.Count : 0;
    }

    public List<ElementData> GetAll()
    {
        return lstElementDatas;
    }
    public ElementData GetDataById(int id)
    {
        for (int i = 0; i < lstElementDatas.Count; i++)
        {
            if (lstElementDatas[i].Id == id)
            {
                return lstElementDatas[i];
            }
        }
        Debug.LogWarning($"Element with id {id} not found.");
        return null;
    }
}
