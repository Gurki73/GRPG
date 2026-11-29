using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField]
    private List<Item> items = new List<Item>();

    public List<Item> Items => items;

    public void AddItem(Item item)
    {
        if (item == null) return;
        items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        if (item == null) return;
        items.Remove(item);
    }

    public void ClearInventory()
    {
        items.Clear();
    }
}
