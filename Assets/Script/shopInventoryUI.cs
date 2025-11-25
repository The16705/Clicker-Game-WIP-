using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class shopInventoryUI : MonoBehaviour
{

    [SerializeField] public Image icon;
    [SerializeField] public TMP_Text itemNameText;
    [SerializeField] public TMP_Text itemDescText;
    [SerializeField] public TMP_Text itemStockText;
    [SerializeField] public TMP_Text itemPriceText;
    [SerializeField] public Button buyButton;

    private System.Action onUseAction;
    // Start is called before the first frame update
    public void Setup(Sprite iconImage, string itemName, string itemDesc, int itemStock,int itemPrice, System.Action onUse)
    {
        icon.sprite = iconImage;
        itemNameText.text = itemName;
        itemDescText.text = itemDesc;
        itemPriceText.text = "$" + itemPrice.ToString();
        itemStockText.text = "Stock : " + itemStock.ToString();

        onUseAction = onUse;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() =>
        {
            onUseAction?.Invoke();
        }
        );
    }
}
