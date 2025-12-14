using UnityEngine;

public class SmoothArmAim : MonoBehaviour
{
    [Header("إعدادات")]
    [Tooltip("النقطة التي تدور حولها اليد (عادة نفس كائن اليد أو الكتف)")]
    public Transform pivotPoint;
    [Tooltip("تعويض الزاوية إذا كان الرسم الأصلي ليس مستقيماً")]
    public float angleOffset = 0f;
    [Tooltip("أقصى زاوية للأعلى")]
    public float maxUpAngle = 80f;
    [Tooltip("أقصى زاوية للأسفل")]
    public float maxDownAngle = -80f;

    private Camera _cam;

    void Start()
    {
        _cam = Camera.main;
        if (pivotPoint == null) pivotPoint = transform;
    }

    void Update()
    {
        // 1. الحصول على موقع الماوس
        Vector3 mousePos = _cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        // 2. حساب الاتجاه من نقطة الارتكاز إلى الماوس
        Vector3 dir = mousePos - pivotPoint.position;

        // 3. حساب الزاوية
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // 4. إضافة التعويض وتقييد الزاوية
        angle += angleOffset;
        // هذا التقييد بسيط، يفترض أن اللاعب ينظر لليمين. 
        // إذا انقلب اللاعب، قد تحتاج لضبط هذه الحدود في كود قلب اللاعب.
        angle = Mathf.Clamp(angle, maxDownAngle, maxUpAngle);

        // 5. تطبيق الدوران مباشرة (هذا سر السلاسة)
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}