using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{

    [SerializeField] public Image icon;
    [SerializeField] public TMP_Text itemNameText;
    [SerializeField] public TMP_Text itemDescText;
    [SerializeField] public TMP_Text itemCountText;
    [SerializeField] public Button useButton;

    private System.Action onUseAction;
    public void Setup(Sprite iconImage, string itemName, string itemDesc, int itemCount, System.Action onUse)
    {
        icon.sprite = iconImage;
        itemNameText.text = itemName;
        itemDescText.text = itemDesc;
        itemCountText.text = "x" + itemCount.ToString();

        onUseAction = onUse;

        useButton.onClick.RemoveAllListeners();
        useButton.onClick.AddListener(() =>
        {
            onUseAction?.Invoke();
        }
        );
    }
}
