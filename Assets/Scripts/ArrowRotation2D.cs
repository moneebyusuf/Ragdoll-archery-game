using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ArrowRotation2D : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("عدل هذه القيمة إذا كان السهم يطير مقلوباً أو بزاوية 90 درجة")]
    public float angleOffset = 0f;

    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // يعمل هذا الكود في آخر لحظة ممكنة قبل عرض الإطار على الشاشة
    void LateUpdate()
    {
        // شرط: نعمل فقط إذا كان السهم يطير (Dynamic)
        if (_rb == null || _rb.bodyType != RigidbodyType2D.Dynamic) return;

        // ==================================================================
        // الحل النهائي: إجبار الـ Z على الصفر دائماً وبدون شروط
        // ==================================================================
        // نأخذ الموقع الحالي
        Vector3 currentPosition = transform.position;
        // نضبط الـ Z على صفر تماماً
        currentPosition.z = 0f;
        // نعيد تطبيق الموقع المعدل فوراً
        transform.position = currentPosition;
        // ==================================================================


        // --- كود تدوير السهم لاتباع مساره ---
        // ملاحظة: استخدم .velocity بدلاً من .linearVelocity لنسخ Unity الأقدم
        Vector2 velocity = _rb.linearVelocity;

        if (velocity.sqrMagnitude > 0.5f)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            // نستخدم Vector3.forward لضمان دوران نظيف على محور Z فقط
            transform.rotation = Quaternion.AngleAxis(angle + angleOffset, Vector3.forward);
        }
    }
}