using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopItemRuntime
{
    public shopItemData data;
    public int currentStock;

    public ShopItemRuntime(shopItemData data)
    {
        this.data = data;
        this.currentStock = data.baseStock;
    }

    public void restock(int amount)
    {
        currentStock += amount;
    }

    public bool BuyItem()
    {
        if (currentStock > 0)
        {
            currentStock--;
            return true;
        }
        return false;
    }

}
