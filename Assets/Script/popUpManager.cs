using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class popUpManager : MonoBehaviour
{

    public static popUpManager Instance;

    [SerializeField] public GameObject popUpPanel;

    [Header("Button Popup References")]

    public Transform buttonContainer;
    public Transform newContainer;
    public Button buttonPrefab;

    [Header("Inventory Popup References")]
    [SerializeField] private Transform inventoryContainer;
    [SerializeField] private Transform newinventoryContainer;
    [SerializeField] private InventoryUI inventoryItemPrefab;

    [Header("Shop Popup References")]
    [SerializeField] private Transform shopContainer;
    [SerializeField] private Transform newshopContainer;
    [SerializeField] private shopInventoryUI shopItemPrefab;
    [SerializeField] private shopInventory shopInventory;
    [SerializeField] private Player player;
    // Start is called before the first frame update
    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        popUpPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

     //button popup
    public void ShowPopUp(Vector3 position, List<System.Action> actions, List<string> labels,List<GameObject> particleEffects = null)
    {
        popUpPanel.SetActive(true);

        buttonContainer.gameObject.SetActive(true);
        inventoryContainer.gameObject.SetActive(false);
        shopContainer.gameObject.SetActive(false);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.openPopupSound);

        foreach (Transform child in newContainer)
            Destroy(child.gameObject);


        for (int i = 0; i < actions.Count; i++)
        {

            Button newBtn = Instantiate(buttonPrefab, newContainer);
            newBtn.GetComponentInChildren<TMP_Text>().text = labels[i];

            int index = i;
            newBtn.onClick.RemoveAllListeners();
            newBtn.onClick.AddListener(() =>
           {
            Debug.Log($"[POPUP] Action {index} clicked");


            try
            {
                actions[index]?.Invoke();
                Debug.Log($"[POPUP] Action {index} completed");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[POPUP] Error in action {index}: {e.Message}");
            }
            finally
            {
                ClosePopup();
            }
        });
        }

        Button closeBtn = Instantiate(buttonPrefab, newContainer);
        closeBtn.GetComponentInChildren<TextMeshProUGUI>().text = "Close";
        closeBtn.onClick.RemoveAllListeners();
        closeBtn.onClick.AddListener(ClosePopup);
    }
    public void ClosePopup()
    {
        popUpPanel.SetActive(false);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.closePopupSound);
    }


    //popup Inventory

    public void showInventory(List<Item> items)
    {
        popUpPanel.SetActive(true);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.openPopupSound);

        buttonContainer.gameObject.SetActive(false);
        inventoryContainer.gameObject.SetActive(true);
        shopContainer.gameObject.SetActive(false);


        foreach (Transform child in newinventoryContainer)
            Destroy(child.gameObject);

        foreach (Item item in items)
        {
            InventoryUI newItem = Instantiate(inventoryItemPrefab, newinventoryContainer);
            newItem.Setup(item.icon, item.itemName, item.itemDesc, item.itemCount, () =>
            {
                player.useItem(item);
            });
        }
    }

   public void ShowShop(List<ShopItemRuntime> shopItems, Player player)
{
    if (shopInventory == null)
    {
        shopInventory = FindObjectOfType<shopInventory>();
        if (shopInventory == null)
        {
            Debug.LogError("[POPUP] No shopInventory found in scene!");
            return;
        }
    }

    if (player == null)
    {
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("[POPUP] No Player found in scene!");
            return;
        }
    }

        popUpPanel.SetActive(true);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.openPopupSound);
        buttonContainer.gameObject.SetActive(false);
        inventoryContainer.gameObject.SetActive(false);
        shopContainer.gameObject.SetActive(true);

    

    foreach (Transform child in newshopContainer)
        Destroy(child.gameObject);

    foreach (ShopItemRuntime item in shopItems)
    {
        shopInventoryUI newShopItemUI = Instantiate(shopItemPrefab, newshopContainer);
        newShopItemUI.Setup(
            item.data.icon,
            item.data.itemName,
            item.data.itemDesc,
            item.currentStock,
            item.data.price,
            () =>
            {
                bool success = shopInventory.TryBuyItem(item, player);

                if (success)
                {
                    Debug.Log("[SHOP UI] Purchase successful, refreshing UI...");
                    ShowShop(shopInventory.runtimeItems, player);
                }
                else
                {
                    Debug.Log("[SHOP UI] Purchase failed!");
                }
            }
        );
    }
}

    
    public void CloseInventory()
    {
        popUpPanel.SetActive(false);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.closePopupSound);
    }

}
