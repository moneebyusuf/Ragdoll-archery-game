using UnityEngine;

public class RedAppleItem : BonusItemBase
{
    [Header("Red Apple Settings")]
    public int healthAmount = 75;

    protected override void ApplyEffect(Transform arrowHit)
    {
        // نسمح فقط لسهم اللاعب
        if (!arrowHit.CompareTag("PlayerArrow"))
        {
            Debug.Log($"[RedApple] Hit by {arrowHit.tag}, not PlayerArrow → no effect.");
            return;
        }

        HealthController targetHealth = null;

        // نأخذ المرجع من PlayerRefs (اللاعب في الـ Hierarchy)
        if (PlayerRefs.instance != null)
        {
            targetHealth = PlayerRefs.instance.health;
        }

        // fallback احتياطي لو الـ instance مش موجود لأي سبب
        if (targetHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                targetHealth = player.GetComponent<HealthController>();
        }

        if (targetHealth != null)
        {
            targetHealth.Heal(healthAmount);
            Debug.Log($"[RedApple] +{healthAmount} HP → {targetHealth.currentHealth}");
        }
        else
        {
            Debug.LogWarning("[RedApple] targetHealth is NULL → Heal not applied!");
        }
    }
}
