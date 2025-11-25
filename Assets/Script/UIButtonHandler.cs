using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonHandler : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Player player;
    [SerializeField] private shopInventory shop;

    public void OnOpenInventory()
    {
        popUpManager.Instance.showInventory(player.playerInventory.items);
    }

    public void OnOpenShop()
    {
        popUpManager.Instance.ShowShop(shop.runtimeItems, player);
    }
}
