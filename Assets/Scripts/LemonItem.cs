using UnityEngine;

public class LemonItem : BonusItemBase
{
    [Header("Lemon Settings")]
    public int healthAmount = 50;
    public float staminaAmount = 50f;

    protected override void ApplyEffect(Transform arrowHit)
    {
        if (!arrowHit.CompareTag("PlayerArrow"))
        {
            Debug.Log($"[Lemon] Hit by {arrowHit.tag}, not PlayerArrow → no effect.");
            return;
        }

        HealthController targetHealth = null;
        StaminaController targetStamina = null;

        if (PlayerRefs.instance != null)
        {
            targetHealth = PlayerRefs.instance.health;
            targetStamina = PlayerRefs.instance.stamina;
        }

        // احتياطي بـ Tag لو الـ instance مش مضبوط
        if (targetHealth == null || targetStamina == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (targetHealth == null)
                    targetHealth = player.GetComponent<HealthController>();
                if (targetStamina == null)
                    targetStamina = player.GetComponent<StaminaController>();
            }
        }

        if (targetHealth != null)
        {
            targetHealth.Heal(healthAmount);
            Debug.Log($"[Lemon] +{healthAmount} HP → {targetHealth.currentHealth}");
        }
        else
        {
            Debug.LogWarning("[Lemon] targetHealth is NULL → no health applied!");
        }

        if (targetStamina != null)
        {
            targetStamina.AddStamina(staminaAmount);
            Debug.Log($"[Lemon] +{staminaAmount} Stamina → {targetStamina.currentStamina}");
        }
        else
        {
            Debug.LogWarning("[Lemon] targetStamina is NULL → no stamina applied!");
        }
    }
}
