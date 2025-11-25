using System.Collections.Generic;
using UnityEngine;


public class shopInventory : MonoBehaviour
{
    [Header("Base Items (from ScriptableObjects)")]
    [SerializeField] private List<shopItemData> baseItems;

    [Header("Runtime Inventory")]
    public List<ShopItemRuntime> runtimeItems = new List<ShopItemRuntime>();

    public Player player;

    void Awake()
    {
        InitializeShop();
    }

    public void InitializeShop()
    {
        runtimeItems.Clear();
        foreach (var itemData in baseItems)
        {
            runtimeItems.Add(new ShopItemRuntime(itemData));
        }
    }

    public void RestockShop()
    {
        foreach (var item in runtimeItems)
        {
            item.restock(Random.Range(1, 3));
        }
        Debug.Log("[Shop] Restocked all items.");
    }

    public bool TryBuyItem(ShopItemRuntime item, Player player)
    {
        if (item.currentStock > 0 && player.CanAfford(item.data.price))
        {
            // Cek apakah player sudah punya item ini
            Item existingItem = player.playerInventory.items.Find(i => i.itemName == item.data.itemName);

            if (existingItem != null)
            {
                // Sudah punya → tambahkan count
                existingItem.itemCount += 1;
                Debug.Log($"[Shop] Increased count of {existingItem.itemName} to {existingItem.itemCount}");
            }
            else
            {
                // Belum punya → buat item baru
                Item newItem = new Item(
                    item.data.itemName,
                    item.data.icon,
                    item.data.itemDesc,
                    1);
            

                player.AddItem(newItem);
                Debug.Log($"[Shop] Added new item {newItem.itemName} to inventory");
            }


            item.BuyItem();
            player.SpendMoney(item.data.price);
            return true;
        } else {
            return false;
        }
    }
}
