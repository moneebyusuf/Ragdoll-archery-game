using UnityEngine;

public class ArcherAim2D : MonoBehaviour
{
    [Header("Rigidbody of the shoulder (ForarmL)")]
    public Rigidbody2D shoulderRb;

    [Header("We aim around this point (usually Chest)")]
    public Transform chest;

    [Header("Angle limits (degrees)")]
    public float minAngle = -40f;   // نزول
    public float maxAngle = 140f;   // رفع

    [Header("Offsets")]
    public float angleOffset = 0f;  // لو السبرايت مقلوب

    [Header("Idle")]
    [Tooltip("زاوية اليد في بداية اللعبة")]
    public float idleAngle = -30f;

    [Header("Feeling")]
    [Tooltip("كم درجة يدور القوس لكل 1 بيكسل تحريك عمودي")]
    public float degreesPerPixel = 0.2f;   // كبّرها = أسرع، صغّرها = أبطأ

    private Camera _cam;
    private float _targetAngle;

    // للتحكم بالسحب النسبي
    private bool _isAiming = false;
    private float _startPointerY;
    private float _startArmAngle;

    void Start()
    {
        if (shoulderRb == null)
            shoulderRb = GetComponent<Rigidbody2D>();

        _cam = Camera.main;

        // نبدأ من وضعية الخمول (مع الأوفست)
        _targetAngle = idleAngle + angleOffset;
        shoulderRb.rotation = _targetAngle;
    }

    void Update()
    {
        if (_cam == null || shoulderRb == null || chest == null)
            return;

        Vector3 screenPos;
        bool pointerDown = GetPointerScreenPos(out screenPos);

        // ما في لمس/ضغط -> لا نغيّر الزاوية، تبقى آخر شيء
        if (!pointerDown)
        {
            _isAiming = false;
            return;
        }

        // أول فريم في اللمسة الجديدة
        if (!_isAiming)
        {
            _isAiming = true;
            _startPointerY = screenPos.y;
            _startArmAngle = shoulderRb.rotation;   // خزّن زاوية اليد الحالية
            return; // لا نغيّر الاتجاه في نفس الفريم عشان ما "يطقش" لتحت
        }

        // بعد ذلك: نحسب الفرق في الـY فقط
        float deltaY = screenPos.y - _startPointerY;

        // زاوية جديدة = زاوية بداية السحب + الفرق * الحساسية
        float newAngle = _startArmAngle + deltaY * degreesPerPixel;

        // حدود الزاوية (نضيف الأوفست مرة واحدة للعالم)
        float minWorld = minAngle + angleOffset;
        float maxWorld = maxAngle + angleOffset;
        newAngle = Mathf.Clamp(newAngle, minWorld, maxWorld);

        _targetAngle = newAngle;
    }

    void FixedUpdate()
    {
        if (shoulderRb == null) return;

        // دوران مباشر بدون تأخير
        shoulderRb.angularVelocity = 0f;
        shoulderRb.MoveRotation(_targetAngle);
    }

    // قراءة المؤشر فقط عندما يكون اللاعب "ضاغط ويحاول يهدف"
    bool GetPointerScreenPos(out Vector3 screenPos)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButton(0))
        {
            screenPos = Input.mousePosition;
            return true;
        }
        screenPos = Vector3.zero;
        return false;
#else
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began ||
                t.phase == TouchPhase.Moved ||
                t.phase == TouchPhase.Stationary)
            {
                screenPos = t.position;
                return true;
            }
        }
        screenPos = Vector3.zero;
        return false;
#endif
    }

    // لو بدك ترجّع اليد لوضعية الخمول من سكربت آخر (مثلاً عند بداية ليفل)
    public void ResetToIdle()
    {
        _targetAngle = idleAngle + angleOffset;
        if (shoulderRb != null)
        {
            shoulderRb.angularVelocity = 0f;
            shoulderRb.rotation = _targetAngle;
        }
        _isAiming = false;
    }
}
