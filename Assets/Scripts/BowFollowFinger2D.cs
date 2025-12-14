using UnityEngine;

public class BowFollowFinger2D : MonoBehaviour
{
    public float moveRangeY = 1f;       // كم يمكن أن يتحرك القوس فوق/تحت من مكانه الأصلي
    public float minAngle = -60f;       // أقل زاوية (تحت)
    public float maxAngle = 60f;        // أكبر زاوية (فوق)
    public float rotationOffset = 0f;   // لو القوس مقلوب عدّل هنا

    private Camera _cam;
    private Vector3 _restPos;           // مكان القوس في الراحة (نقطة المرجع)

    void Start()
    {
        _cam = Camera.main;
        _restPos = transform.position;
    }

    void Update()
    {
        if (_cam == null) return;

        // موضع الإصبع / الماوس في العالم
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = _cam.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        // ===== 1) حركة فوق/تحت =====
        // نحسب الفرق في Y بين الماوس ومكان القوس الأصلي
        float dy = worldPos.y - _restPos.y;

        // نحدّد مدى الحركة
        dy = Mathf.Clamp(dy, -moveRangeY, moveRangeY);

        // نحافظ على X و Z للمكان الأصلي، ونغيّر Y فقط
        Vector3 newPos = new Vector3(_restPos.x, _restPos.y + dy, _restPos.z);
        transform.position = newPos;

        // ===== 2) تدوير القوس باتجاه الماوس =====
        Vector2 dir = (worldPos - newPos);
        dir.Normalize();

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // نقيّد الزاوية بين minAngle و maxAngle
        angle = Mathf.Clamp(angle, minAngle, maxAngle);

        transform.rotation = Quaternion.AngleAxis(angle + rotationOffset, Vector3.forward);
    }
}
