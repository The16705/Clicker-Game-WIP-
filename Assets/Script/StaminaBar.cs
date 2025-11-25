using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Needed for UI Image components

public class StaminaBar : MonoBehaviour
{
    [Header("UI Setup")]
    public Image fillImage; // Drag your StaminaProgressBarFill image here

    [Header("Settings")]
    public float maxStamina = 10f;
    public float currentStamina;

    private RectTransform fillRect; // We'll use this to change width
    private float fullWidth;

    void Start()
    {
        // Set initial stamina
        currentStamina = maxStamina;

        // Get the RectTransform of the fill image
        fillRect = fillImage.GetComponent<RectTransform>();

        // Save its starting width
        fullWidth = fillRect.rect.width;
    }

    void Update()
    {
        // Test feature: reduce stamina slowly over time
        // (You can remove this and call DecreaseStamina() manually later)
        currentStamina -= Time.deltaTime * 0.1f; // drains half as fast

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        UpdateStaminaUI();
    }

    // Function to update UI fill width
    void UpdateStaminaUI()
    {
        float fillPercent = currentStamina / maxStamina;
        fillRect.sizeDelta = new Vector2(fullWidth * fillPercent, fillRect.sizeDelta.y);
    }

    // Call this from another script or button
    public void DecreaseStamina(float amount)
    {
        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        UpdateStaminaUI();
    }

    public void RestoreStamina(float amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        UpdateStaminaUI();
    }
}
