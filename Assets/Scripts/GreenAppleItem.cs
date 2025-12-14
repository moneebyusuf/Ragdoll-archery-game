using UnityEngine;

public class GreenAppleItem : BonusItemBase
{
    [Header("Green Apple Settings")]
    public float staminaAmount = 75f;

    protected override void ApplyEffect(Transform arrowHit)
    {
        if (!arrowHit.CompareTag("PlayerArrow"))
        {
            Debug.Log($"[GreenApple] Hit by {arrowHit.tag}, not PlayerArrow → no effect.");
            return;
        }

        StaminaController targetStamina = null;

        if (PlayerRefs.instance != null)
        {
            targetStamina = PlayerRefs.instance.stamina;
        }

        if (targetStamina == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                targetStamina = player.GetComponent<StaminaController>();
        }

        if (targetStamina != null)
        {
            targetStamina.AddStamina(staminaAmount);
            Debug.Log($"[GreenApple] +{staminaAmount} Stamina → {targetStamina.currentStamina}");
        }
        else
        {
            Debug.LogWarning("[GreenApple] targetStamina is NULL → no stamina applied!");
        }
    }
}
