using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image healthFillImage;
    // يمكنك إضافة نص إذا أردت، لكن عادة الأعداء يكتفون بالشريط

    public void UpdateHealth(int current, int max)
    {
        float fillValue = (float)current / max;
        healthFillImage.fillAmount = fillValue;

        // (اختياري) إخفاء الشريط إذا كانت الصحة كاملة لإبقاء الشاشة نظيفة
        // gameObject.SetActive(current < max);
    }
}