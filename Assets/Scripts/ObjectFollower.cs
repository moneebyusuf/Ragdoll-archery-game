using UnityEngine;

// === ضعي هذا السكريبت على كائن القوس الرئيسي (BowRoot) ===
public class ObjectFollower : MonoBehaviour
{
    [Header("الهدف الذي نتبعه")]
    [Tooltip("اسحب كائن اليد (ForarmL) التي عليها سكريبت التصويب هنا")]
    public Transform targetToFollow;

    [Header("إعدادات دقيقة")]
    [Tooltip("إزاحة للموقع (لضبط مكان القوس في اليد بدقة)")]
    public Vector3 positionOffset;
    [Tooltip("إزاحة للدوران (لضبط زاوية القوس في اليد بدقة)")]
    public float rotationOffsetAngle = 0f;

    // نستخدم LateUpdate لضمان أن اليد قد أنهت حركتها تماماً في هذا الفريم
    void LateUpdate()
    {
        if (targetToFollow == null) return;

        // 1. تتبع الموقع
        // نستخدم TransformPoint لتحويل الإزاحة المحلية إلى عالمية بناءً على دوران اليد
        // هذا يضمن أن الإزاحة "تدور" مع اليد
        transform.position = targetToFollow.TransformPoint(positionOffset);

        // 2. تتبع الدوران
        // نأخذ زاوية دوران اليد الحالية ونضيف عليها الإزاحة
        float currentTargetAngle = targetToFollow.eulerAngles.z;
        transform.rotation = Quaternion.Euler(0, 0, currentTargetAngle + rotationOffsetAngle);
    }
}