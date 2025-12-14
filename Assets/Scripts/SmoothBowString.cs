using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SmoothBowString : MonoBehaviour
{
    [Header("نقاط الوتر")]
    public Transform stringTop;
    public Transform stringBottom;
    [Tooltip("نقطة الراحة (منتصف الوتر وهو مرتخي)")]
    public Transform stringRest;
    [Tooltip("أقصى نقطة يصل لها الوتر عند السحب الكامل (ضع كائناً فارغاً خلف القوس)")]
    public Transform stringMaxPull;
    [Tooltip("النقطة المتحركة التي يمسكها اللاعب (يجب أن يكون عليها السهم)")]
    public Transform stringHand;

    [Header("إعدادات السحب والإطلاق")]
    public GameObject arrowPrefab;
    public float maxLaunchForce = 30f;
    [Tooltip("الوقت اللازم بالثواني لسحب الوتر بالكامل")]
    public float timeToFullDraw = 1.0f;
    public float arrowAngleOffset = -90f; // زاوية لضبط اتجاه السهم

    private LineRenderer _line;
    private GameObject _currentArrow;
    private float _pullProgress = 0f; // من 0 (مرتخي) إلى 1 (مشدود بالكامل)
    private bool _isPulling = false;
    public bool IsPulling => _isPulling;
    void Start()
    {
        _line = GetComponent<LineRenderer>();
        _line.positionCount = 3;
        SpawnArrow(); // تجهيز سهم أولي
    }

    void Update()
    {
        HandleInput();
        UpdateStringGraphics();
        UpdateArrowTransform();
    }
    public void ForceRelease()
    {
        if (_isPulling)
        {
            Fire();
            _isPulling = false;
            _pullProgress = 0f;
        }
    }

    private void HandleInput()
    {
        // عند بداية الضغط
        if (Input.GetMouseButtonDown(0))
        {
            _isPulling = true;
            _pullProgress = 0f;
            if (_currentArrow == null) SpawnArrow();
        }

        // أثناء الاستمرار بالضغط (عملية السحب)
        if (Input.GetMouseButton(0) && _isPulling)
        {
            // زيادة نسبة السحب مع الوقت بلاسة
            _pullProgress += Time.deltaTime / timeToFullDraw;
            _pullProgress = Mathf.Clamp01(_pullProgress);
        }

        // عند الإفلات (الإطلاق)
        if (Input.GetMouseButtonUp(0) && _isPulling)
        {
            Fire();
            _isPulling = false;
            _pullProgress = 0f;
        }
    }

    private void UpdateStringGraphics()
    {
        // تحريك نقطة اليد بين الراحة وأقصى سحب بناءً على نسبة التقدم
        stringHand.position = Vector3.Lerp(stringRest.position, stringMaxPull.position, _pullProgress);

        // رسم الخط
        _line.SetPosition(0, stringTop.position);
        _line.SetPosition(1, stringHand.position);
        _line.SetPosition(2, stringBottom.position);
    }

    private void UpdateArrowTransform()
    {
        if (_currentArrow != null && _isPulling)
        {
            // السهم يتبع نقطة اليد
            _currentArrow.transform.position = stringHand.position;
            // السهم يأخذ دوران القوس + التعديل
            _currentArrow.transform.rotation = transform.rotation * Quaternion.Euler(0, 0, arrowAngleOffset);
        }
    }

    private void SpawnArrow()
    {
        if (arrowPrefab == null) return;
        _currentArrow = Instantiate(arrowPrefab, stringRest.position, transform.rotation * Quaternion.Euler(0, 0, arrowAngleOffset));
        _currentArrow.transform.SetParent(stringHand); // نجعله ابناً لنقطة اليد مؤقتاً

        // تعطيل فيزياء السهم وهو في القوس
        Rigidbody2D rb = _currentArrow.GetComponent<Rigidbody2D>();
        if (rb) rb.bodyType = RigidbodyType2D.Kinematic;
        Collider2D col = _currentArrow.GetComponent<Collider2D>();
        if (col) col.enabled = false;
    }

    private void Fire()
    {
        if (_currentArrow == null) return;

        _currentArrow.transform.SetParent(null); // فصل السهم عن القوس

        Rigidbody2D rb = _currentArrow.GetComponent<Rigidbody2D>();
        Collider2D col = _currentArrow.GetComponent<Collider2D>();

        if (rb && col)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            col.enabled = true;

            // حساب القوة بناءً على نسبة السحب
            float force = _pullProgress * maxLaunchForce;

            // اتجاه الإطلاق هو دائماً اتجاه القوس "للأمام" (transform.right إذا كان القوس مرسوماً لليمين)
            // تأكد أن محور X الأحمر للقوس يشير لاتجاه الرمي.
            Vector2 dir = transform.right;

            rb.linearVelocity = dir * force;

            // تدوير السهم ليتماشى مع اتجاه الإطلاق
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            _currentArrow.transform.rotation = Quaternion.AngleAxis(angle + arrowAngleOffset, Vector3.forward);
        }

        _currentArrow = null;
        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        yield return new WaitForSeconds(0.5f); // وقت بسيط قبل ظهور سهم جديد
        SpawnArrow();
    }
}