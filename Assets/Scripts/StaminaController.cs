using UnityEngine;

public class StaminaController : MonoBehaviour
{
    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float drainRate = 30f;

    [Header("Regeneration Settings")]
    public bool regenerate = true;
    public float regenInterval = 0.25f;
    public float regenAmount = 2f;

    private float _regenTimer = 0f;
    private bool isDraining = false;

    void Start()
    {
        currentStamina = maxStamina;
        _regenTimer = 0f;
    }

    void Update()
    {
        if (!isDraining && regenerate && currentStamina < maxStamina)
        {
            _regenTimer += Time.deltaTime;

            if (_regenTimer >= regenInterval)
            {
                currentStamina += regenAmount;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
                _regenTimer -= regenInterval;
            }
        }
        else
        {
            _regenTimer = 0f;
        }

        isDraining = false;

        if (PlayerUIManager.instance != null)
        {
            PlayerUIManager.instance.UpdateStaminaBar(currentStamina, maxStamina);
        }
    }

    public void DrainStamina()
    {
        isDraining = true;
        currentStamina -= drainRate * Time.deltaTime;
        currentStamina = Mathf.Max(currentStamina, 0f);
    }

    // 🟢 اللي هتستخدمها الفواكه:
    public void AddStamina(float amount)
    {
        currentStamina = Mathf.Clamp(currentStamina + amount, 0f, maxStamina);

        if (PlayerUIManager.instance != null)
        {
            PlayerUIManager.instance.UpdateStaminaBar(currentStamina, maxStamina);
        }
    }

    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }
}
