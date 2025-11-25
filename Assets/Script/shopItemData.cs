using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Shop Item", menuName = "Shop/Shop Item Data")]
public class shopItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    [TextArea] public string itemDesc;
    public int baseStock;
    public int price;
}
