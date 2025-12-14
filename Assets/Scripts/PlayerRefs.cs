using UnityEngine;

public class PlayerRefs : MonoBehaviour
{
    public static PlayerRefs instance;

    [Header("Player Components")]
    public HealthController health;
    public StaminaController stamina;

    void Awake()
    {
        instance = this;
    }
}
