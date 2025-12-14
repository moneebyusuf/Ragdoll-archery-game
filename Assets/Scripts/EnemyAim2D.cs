using UnityEngine;

public class EnemyAim2D : MonoBehaviour
{
    [Header("Rigidbody of the shoulder (Enemy Arm)")]
    public Rigidbody2D shoulderRb;

    [Header("Origin we aim from (Enemy Chest)")]
    public Transform chest;

    [Header("Angle limits (degrees)")]
    public float minAngle = -40f;
    public float maxAngle = 140f;

    [Header("Offsets")]
    public float angleOffset = 0f; // إذا كان السبرايت مقلوباً (للعدو المواجه لليسار مثلاً استخدم 180)

    [Header("Smoothing")]
    public float rotateSpeed = 5f; // سرعة دوران أبطأ قليلاً للعدو لتبدو واقعية

    // الهدف الحالي الذي يصوب عليه العدو (سيتم تعيينه من سكريبت التحكم الرئيسي)
    public Transform currentTarget { get; set; }
    [HideInInspector]
    public Vector2 currentAimOffset = Vector2.zero;

    private float _targetAngle;

    void Start()
    {
        if (shoulderRb == null) shoulderRb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (shoulderRb == null || chest == null || currentTarget == null)
            return;

        // ✅ استخدم الهدف + الـ Offset
        Vector2 targetPos = (Vector2)currentTarget.position + currentAimOffset;
        Vector2 dir = targetPos - (Vector2)chest.position;

        if (transform.root.localScale.x < 0)
        {
            dir.x = -dir.x;
        }

        if (dir.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        angle += angleOffset;

        angle = Mathf.Clamp(angle, minAngle, maxAngle);
        _targetAngle = angle;
    }

    void FixedUpdate()
    {
        // تدوير ذراع العدو بنعومة نحو الزاوية المحسوبة
        float current = shoulderRb.rotation;
        float newAngle = Mathf.LerpAngle(current, _targetAngle, rotateSpeed * Time.fixedDeltaTime);
        shoulderRb.MoveRotation(newAngle);
    }
}