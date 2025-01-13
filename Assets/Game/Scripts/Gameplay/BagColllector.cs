using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BagColllector
{
    private Dictionary<int, int> inventory = new Dictionary<int, int>();
    

 

    public void AddItem(int id, int amount)
    {
        if (inventory.ContainsKey(id))
        {
            inventory[id] += amount;
        }

        else
        {
            inventory.Add(id, amount);
        }
    }

    public int GetAmountById(int id) 
    {
        return inventory.ContainsKey(id) ? inventory[id] : -1;
    }
}
