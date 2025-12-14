using UnityEngine;
using UnityEngine.UI;
using TMPro; // إذا كنت تستخدم TextMeshPro للأرقام

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager instance; // Singleton لسهولة الوصول

    [Header("Health Bar Refs")]
    public Image healthFillImage;
    public TextMeshProUGUI healthText; // اختياري

    [Header("Stamina Bar Refs")]
    public Image staminaFillImage;
    public TextMeshProUGUI staminaText; // اختياري

    void Awake()
    {
        if (instance == null) instance = this;
    }

    // دالة لتحديث شريط الصحة
    public void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        // حساب النسبة المئوية (بين 0 و 1)
        float fillValue = (float)currentHealth / maxHealth;

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = fillValue;
        }

        // تحديث النص إذا وجد
        if (healthText != null)
        {
            healthText.text = currentHealth + " / " + maxHealth;
        }
    }

    // دالة لتحديث شريط الستامينا
    public void UpdateStaminaBar(float currentStamina, float maxStamina)
    {
        float fillValue = currentStamina / maxStamina;

        if (staminaFillImage != null)
        {
            staminaFillImage.fillAmount = fillValue;
        }

        if (staminaText != null)
        {
            // نستخدم "F0" لعرض الرقم بدون فواصل عشرية
            staminaText.text = currentStamina.ToString("F0");
        }
    }
}