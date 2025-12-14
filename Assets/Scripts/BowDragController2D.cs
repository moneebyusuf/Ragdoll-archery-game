using UnityEngine;

public class BowDragController2D : MonoBehaviour
{
    [Header("Hand that holds the bow")]
    public Transform hand;              // اليد (ArmL أو ForearmL)

    [Header("Offsets")]
    public Vector2 restOffsetFromHand;  // مكان القوس بالنسبة لليد في وضع الراحة
    public float baseRotationOffset = 0f; // دوران القوس بالنسبة لليد في الراحة

    [Header("Drag Settings")]
    public float maxVerticalMove = 1f;      // أعلى/أسفل بالنسبة لوضع الراحة
    public float maxHorizontalDrag = 2f;    // مسافة سحب الماوس يمين/يسار للوصول لأقصى ميلان
    public float maxTiltAngle = 45f;        // أقصى ميلان للقوس (درجة)

    private Camera _cam;
    private bool _dragging = false;
    private Vector3 _startMouseWorld;
    private float _currentDy = 0f;          // إزاحة عمودية من السحب
    private float _currentTiltFactor = 0f;  // من -1 إلى 1 حسب السحب الأفقي

    void Start()
    {
        _cam = Camera.main;

        if (hand == null)
        {
            Debug.LogError("Assign hand Transform (ArmL/ForearmL) في الـ Inspector");
            enabled = false;
            return;
        }

        // لو ما عبيت restOffsetFromHand يدويًا، نستخدم الوضع الحالي كبداية
        if (restOffsetFromHand == Vector2.zero)
        {
            Vector3 local = hand.InverseTransformPoint(transform.position);
            restOffsetFromHand = new Vector2(local.x, local.y);
        }
    }

    void Update()
    {
        if (_cam == null || hand == null) return;

        // بداية السحب
        if (Input.GetMouseButtonDown(0))
        {
            _dragging = true;
            _startMouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
            _startMouseWorld.z = 0f;

            _currentDy = 0f;
            _currentTiltFactor = 0f;
        }

        // أثناء السحب
        if (_dragging && Input.GetMouseButton(0))
        {
            Vector3 mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;

            Vector3 delta = mouseWorld - _startMouseWorld;

            // حركة رأسية (فوق/تحت)
            _currentDy = Mathf.Clamp(delta.y, -maxVerticalMove, maxVerticalMove);

            // ميلان حسب السحب الأفقي
            float maxH = Mathf.Max(0.001f, maxHorizontalDrag);
            _currentTiltFactor = Mathf.Clamp(delta.x / maxH, -1f, 1f);
        }

        // نهاية السحب
        if (_dragging && Input.GetMouseButtonUp(0))
        {
            _dragging = false;
            // لو بدك يرجع لوضع الراحة:
            // _currentDy = 0f;
            // _currentTiltFactor = 0f;
        }
    }

    void LateUpdate()
    {
        if (hand == null) return;

        // 1) حساب مكان القوس انطلاقاً من اليد
        Vector3 basePos = hand.TransformPoint(restOffsetFromHand);
        basePos.y += _currentDy; // نضيف الإزاحة الرأسية من السحب
        basePos.z = transform.position.z;  // نحافظ على Z الحالي (كاميرا 2D)

        transform.position = basePos;

        // 2) حساب زاوية القوس
        float handAngle = hand.eulerAngles.z;
        float tiltAngle = -_currentTiltFactor * maxTiltAngle; // يمين → تحت, يسار → فوق

        float finalAngle = handAngle + baseRotationOffset + tiltAngle;
        transform.rotation = Quaternion.AngleAxis(finalAngle, Vector3.forward);
    }
}
