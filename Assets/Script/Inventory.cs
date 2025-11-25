using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item
    {
    public string itemName;
    public Sprite icon;
    public string itemDesc;
    public int itemCount;

        public Item() {}

        public Item(string name, Sprite icon, string desc, int count)
        {
            this.itemName = name;
            this.icon = icon;
            this.itemDesc = desc;
            this.itemCount = count;
        }
    }

public class Inventory : MonoBehaviour
{
    public List<Item> items = new List<Item>();

    public void AddItem(Item newItem)
    {
        items.Add(newItem);
        Debug.Log($"[Inventory] Added: {newItem.itemName}");
    }

    public void removeItem(Item itemRemove)
    {
        if (items.Contains(itemRemove))
        {
            items.Remove(itemRemove);
            Debug.Log($"[Inventory] Removed: {itemRemove.itemName}");
        }
        else
        {
            Debug.Log($"[Inventory] There is no item such as: {itemRemove.itemName}");
        }
    }
    
}
