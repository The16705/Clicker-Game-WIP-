using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{

    public int stamina = 100;
    public int maxStamina = 100;//max stamina player
    public int time = 0; //0 = pagi 1= siang 2=sore 3=malam
    public int maxTime = 3;
    [SerializeField] private GameObject sun;
    [SerializeField] private UnityEngine.UI.Image staminaBarFill;
    public int playerMoney;
    private int playerSubscriber;
    [SerializeField] private TMP_Text staminaText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text subscriberText;
    [SerializeField] public Inventory playerInventory;
    private Light sunLight;

    public shopInventory shop;

    [SerializeField] public float transitionSpeed = 1f; 
    private Quaternion targetRotation;
    private float targetIntensity;
    private Color targetColor;

    private float targetFill;
    private float fillSpeed = 1f;


    void Awake()
    {
        if (playerInventory == null)
            playerInventory = GetComponent<Inventory>();
    }

    // Start is called before the first frame update
    void Start()
    {
        updateUI();

        sunLight = sun.GetComponent<Light>();
        UpdateLighting();

    }

    // Update is called once per frame
    void Update()
    {
        //smooth lighting change
        sun.transform.rotation = Quaternion.Lerp(sun.transform.rotation, targetRotation, Time.deltaTime * transitionSpeed);

        sunLight.intensity = Mathf.Lerp(sunLight.intensity, targetIntensity, Time.deltaTime * transitionSpeed);

        sunLight.color = Color.Lerp(sunLight.color, targetColor, Time.deltaTime * transitionSpeed); 

        //smooth stamina transition

        targetFill = (float)stamina / maxStamina;

        staminaBarFill.fillAmount = Mathf.MoveTowards(staminaBarFill.fillAmount, targetFill, Time.deltaTime * fillSpeed);
    }

    public bool Work(int staminaCost)
    {
        if (stamina < staminaCost)
    {
        Debug.LogWarning("[PLAYER] Not enough stamina to Work!");
        return false;
    }
        stamina -= staminaCost;

        //tambah waktu 1 point kalau sudah sampai malem reset lagi ke awal
        changeTime();

        int baseIncome = 1;
        float incomeMultiplier = 1f + (playerSubscriber / 100f * 0.1f);
        int income = Mathf.RoundToInt(baseIncome * incomeMultiplier);

        float growthMultiplier = subscriberGrowthMltiplier();
        int baseSubGain = Random.Range(1, 3);
        int subsGained = Mathf.RoundToInt(baseSubGain * growthMultiplier);


        playerMoney += income;
        playerSubscriber += subsGained;
        if (time > maxTime)
        {
            newDay();
        }

        Debug.Log("Time = " + time + " stamina = " + stamina);

        updateUI();

        UpdateLighting();

        return true;


    }
    
    public bool Watch(int staminaCost){
        if (stamina < staminaCost)
    {
        Debug.LogWarning("[PLAYER] Not enough stamina to Work!");
        return false;
    }
        stamina -= staminaCost;

        //tambah waktu 1 point kalau sudah sampai malem reset lagi ke awal
        changeTime();
        float growthMultiplier = subscriberGrowthMltiplier();
        int baseSubLoss = Random.Range(1, 2);
        int subsLoss = Mathf.RoundToInt(baseSubLoss * growthMultiplier);

        playerSubscriber -= 1;
        if (playerSubscriber < 1)
            playerSubscriber = 0;

        if(time > maxTime)
        {
            newDay();
        }

        Debug.Log("Time = " + time + " stamina = " + stamina);

        updateUI();

        UpdateLighting();

        return true;


    }
    //ganti hari + restock shop
    public void newDay()
    {
        time = 0;
        UpdateLighting();
        shop.RestockShop();
    }

    public bool sleepThrough(int staminaRecovered)
    {
        stamina += staminaRecovered;

        if (stamina > maxStamina)
        {
            stamina = maxStamina;
        }
        
        updateUI();
        newDay();

        

        return true;
    }

    public bool Nap(int staminaRecovered)
    {
        stamina += staminaRecovered;

        if (stamina > maxStamina)
        {
            stamina = maxStamina;
        }
        
        changeTime();

        updateUI();

        UpdateLighting();

        return true;
    }

    public void DebugStatus(string actionName = "")
    {
        string actionInfo = string.IsNullOrEmpty(actionName) ? "" : $"Action: {actionName} | ";
        Debug.Log($"[PLAYER] {actionInfo}Stamina: {stamina}/{maxStamina}, Time: {time}/{maxTime}");
    }
    //update UI
    public void updateUI()
    {
        if (staminaText != null)
            staminaText.text = $"{stamina}/{maxStamina}";

        if (moneyText != null)
            moneyText.text = $"${playerMoney}";

        if (subscriberText != null)
            subscriberText.text = $"{playerSubscriber}";

        if (staminaBarFill != null)
        {
            float fillAmount = (float)stamina / (float)maxStamina;
            staminaBarFill.fillAmount = fillAmount;
        }
    }
    //multiplier subscriber(makin banyak makin gamppang)
    public float subscriberGrowthMltiplier()
    {
        if (playerSubscriber < 100)
            return 0.5f;
        else if (playerSubscriber < 500)
            return 1f;
        else if (playerSubscriber < 1000)
            return 1.5f;
        else if (playerSubscriber < 10000)
            return 2.5f;
        else
            return 3f;
    }

    public void changeTime()
    {
        time += 1;
    }


    public void useItem(Item item)
    {
        if (item == null) return;

        switch (item.itemName)
        {
            case "Meat":
                stamina += 20;
                updateUI();
                break;

            case "Apple":
                stamina += 10;
                updateUI();
                break;

            case "Coffee":
                stamina += 5;
                updateUI();
                break;

            case "Energy Drink":
                stamina += 25;
                updateUI();
                break;

            default:
                Debug.Log("No effect defined for this item.");
                break;
        }

        item.itemCount--;

        if (item.itemCount <= 0)
        {
            playerInventory.removeItem(item);
        }

        popUpManager.Instance.showInventory(playerInventory.items);
    }
    //buat update lighting
    private void UpdateLighting()
    {
            switch (time)
        {
        case 0: // pagi
            targetRotation = Quaternion.Euler(30f, -43f, 0f);
            targetIntensity = 0.8f;
            targetColor = new Color(1f, 0.95f, 0.8f);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MusicDay, true);
            break;

        case 1: // siang
            targetRotation = Quaternion.Euler(60f, -43f, 0f);
            targetIntensity = 1.2f;
            targetColor = Color.white;
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MusicNoon, true);
            break;

        case 2: // sore
            targetRotation = Quaternion.Euler(120f, -43f, 0f);
            targetIntensity = 0.6f;
            targetColor = new Color(1f, 0.7f, 0.5f);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MusicAfterNoon, true);
            break;

        case 3: // malem
            targetRotation = Quaternion.Euler(200f, -43f, 0f);
            targetIntensity = 0.2f;
            targetColor = new Color(0.4f, 0.5f, 0.8f);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MusicNight, true);
            break;
        }
    }
    //cek bisa beli / nda
    public bool CanAfford(int cost)
    {
        return playerMoney >= cost;
    }

    // ngurangin uang
    public void SpendMoney(int cost)
    {
        playerMoney -= cost;
        updateUI();
    }
    //tambah item
    public void AddItem(Item item)
    {
        playerInventory.AddItem(item);
    }

    //player mati
    public bool playerDies()
    {
        if(stamina <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
}
