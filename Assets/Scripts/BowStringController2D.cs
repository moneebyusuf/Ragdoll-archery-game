using System.Collections;
using UnityEngine;

// هذا السطر يضمن أن أي كائن عليه هذا السكريبت سيحصل تلقائياً على AudioSource و LineRenderer
[RequireComponent(typeof(LineRenderer), typeof(AudioSource))]
public class BowStringController2D : MonoBehaviour
{
    [Header("Control Settings")]
    public bool isPlayerControlled = false;

    [Header("String Points")]
    public Transform stringTop;
    public Transform stringMid;
    public Transform stringBottom;
    public Transform stringMidRest;

    [Header("Arrow Settings")]
    public GameObject arrowPrefab;
    public Transform arrowSpawnPoint;

    public float maxPullDistance = 0.7f;
    public float launchForce = 20f;

    [Tooltip("وقت انتظار إعادة التحميل (يستخدم للعدو فقط)")]
    public float reloadDelay = 1f;

    // جرّب 180 لو السهم مرسوم بالعكس
    public float arrowAngleOffset = 180f;

    [Header("Right Hand")]
    public DistanceJoint2D rightHandJoint;

    [Header("References")]
    public HealthController myHealth;
    public StaminaController playerStamina;

    [Header("Auto Pull Settings (للاعب)")]
    [Tooltip("سرعة شد الحبل عند الضغط على الزر")]
    public float autoPullSpeed = 1.5f;   // جرّب 1.0 – 2.0

    // ================================================================
    // إضافة جديدة: إعدادات الصوت
    // ================================================================
    [Header("Audio Settings (New)")]
    [Tooltip("اسحب ملف صوت الإطلاق (Shot Sound) هنا")]
    public AudioClip shootSound;
    // ================================================================

    private Camera _cam;
    private LineRenderer _line;
    private AudioSource _audioSource; // متغير للوصول لمكون الصوت

    private Transform _currentArrowTransform;
    private Rigidbody2D _currentArrowRb;

    public Transform CurrentArrowTransform => _currentArrowTransform;
    public Rigidbody2D CurrentArrowRb => _currentArrowRb;

    private bool _dragging = false;      // حالة الشد (للاعب)
    private bool _charging = false;      // حالة الضغط على الزر
    private bool _hasArrow = false;

    private Quaternion _arrowRestRotation;

    private Vector3 _bowForwardDir;
    private Vector3 _bowPullDir;

    private float _currentPullAmount = 0f;   // من 0 إلى 1
    public void EnsureArrowForAI()
    {
        // لو ما في سهم أو الـRigidbody ضايع أو الفلاغ false → جهّز سهم جديد
        if (_currentArrowTransform == null || _currentArrowRb == null || !_hasArrow)
        {
            SpawnNewArrow();
        }
    }
    private void Start()
    {
        _cam = Camera.main;
        _line = GetComponent<LineRenderer>();
        _audioSource = GetComponent<AudioSource>();

        // ================================================================
        // التعديل الجديد: تحميل السهم المختار من المتجر (للاعب فقط)
        // ================================================================
        if (isPlayerControlled)
        {
            // التأكد من وجود المدير (لتجنب الأخطاء إذا بدأت من مشهد اللعبة مباشرة دون المرور بالماين منيو)
            if (GlobalArrowManager.Instance != null)
            {
                GameObject selectedPrefab = GlobalArrowManager.Instance.GetCurrentSelectedPrefab();
                if (selectedPrefab != null)
                {
                    // استبدال البريفاب الحالي بالبريفاب الذي اختاره اللاعب
                    arrowPrefab = selectedPrefab;
                }
            }
            else
            {
                Debug.LogWarning("GlobalArrowManager not found. Using default arrowPrefab defined in Inspector.");
            }
        }
        // ================================================================

        if (!stringTop || !stringMid || !stringBottom || !stringMidRest || !arrowPrefab || !arrowSpawnPoint)
        {
            Debug.LogError($"Missing references in BowStringController2D on {gameObject.name}!");
            enabled = false;
            return;
        }
        // ... (باقي كود Start كما هو تماماً) ...
        _line.startWidth = 0.02f;
        _line.endWidth = 0.02f;

        stringMid.position = stringMidRest.position;

        float finalRestAngle = arrowAngleOffset;
        if (transform.lossyScale.x < 0)
            finalRestAngle = -arrowAngleOffset;

        _arrowRestRotation = arrowSpawnPoint.rotation * Quaternion.Euler(0, 0, finalRestAngle);

        // اتجاه الأمام / الخلف
        UpdateBowDirections();

        if (rightHandJoint != null)
            rightHandJoint.enabled = false;

        UpdateLine();

        // العدو يبدأ ومعه سهم جاهز
        if (!isPlayerControlled)
        {
            SpawnNewArrow();
        }
    }

    // ... (باقي الدوال UpdateBowDirections, Update, OnShootButtonDown, OnShootButtonUp, UpdateAutoPull, SpawnNewArrow تبقى كما هي بدون تغيير) ...
    private void UpdateBowDirections()
    {
        _bowForwardDir = transform.right;
        if (transform.lossyScale.x < 0)
            _bowForwardDir = -transform.right;

        _bowPullDir = -transform.right;
        if (transform.lossyScale.x < 0)
            _bowPullDir = transform.right;
    }

    private void Update()
    {
        if (_line == null) return;

        // لو مات صاحب القوس → رجّع الحبل لمكانه وأوقف أي سحب
        if (myHealth != null && myHealth.isDead)
        {
            // إلغاء السحب / الشحن
            _charging = false;
            _dragging = false;

            if (rightHandJoint != null)
                rightHandJoint.enabled = false;

            // الحبل يرجع دائماً لنقطة الراحة
            if (stringMid != null && stringMidRest != null)
                stringMid.position = stringMidRest.position;

            // لو في سهم ما زال راكب على الحبل، رجّعه لوضع الراحة أيضاً
            if (_currentArrowTransform != null && _currentArrowRb != null)
            {
                _currentArrowTransform.SetParent(transform);
                _currentArrowTransform.position = stringMidRest.position;

                _currentArrowRb.bodyType = RigidbodyType2D.Kinematic;
                _currentArrowRb.linearVelocity = Vector2.zero;
                _currentArrowRb.angularVelocity = 0f;
            }

            UpdateLine();  // يحدّث الـ LineRenderer مع الحركة
            return;        // لا تكمل بقية الـ Update
        }

        // لو ما مات → التصرّف العادي
        UpdateBowDirections();

        if (isPlayerControlled)
        {
            UpdateAutoPull();
        }
    }


    public void OnShootButtonDown()
    {
        if (!isPlayerControlled) return;
        if (_charging) return;
        if (myHealth != null && myHealth.isDead) return;

        if (_currentArrowTransform == null)
        {
            SpawnNewArrow();
        }

        _charging = true;
        _dragging = true;
        _currentPullAmount = 0f;

        if (rightHandJoint != null)
            rightHandJoint.enabled = true;
    }

    public void OnShootButtonUp()
    {
        if (!isPlayerControlled) return;
        if (!_charging) return;

        _charging = false;
        _dragging = false;

        if (rightHandJoint != null)
            rightHandJoint.enabled = false;

        float pullAmount = Mathf.Clamp01(_currentPullAmount);
        Vector2 shootDir = _bowPullDir;

        FireArrowInternal(shootDir, pullAmount);
        _currentPullAmount = 0f;
    }

    private void UpdateAutoPull()
    {
        if (!_charging || _currentArrowTransform == null) return;

        if (playerStamina != null)
        {
            playerStamina.DrainStamina();
            if (playerStamina.currentStamina <= 0)
            {
                OnShootButtonUp();
                return;
            }
        }

        Vector3 midRestPos = stringMidRest.position;
        Vector3 pullAxis = -_bowPullDir;

        _currentPullAmount += autoPullSpeed * Time.deltaTime;
        _currentPullAmount = Mathf.Clamp01(_currentPullAmount);

        float pullDist = maxPullDistance * _currentPullAmount;
        Vector3 targetStringPos = midRestPos + pullAxis * pullDist;

        stringMid.position = targetStringPos;

        if (_currentArrowTransform != null)
        {
            _currentArrowTransform.position = stringMid.position;

            Vector3 arrowDir = -_bowPullDir;
            float angle = Mathf.Atan2(arrowDir.y, arrowDir.x) * Mathf.Rad2Deg;
            float finalAngle = angle + arrowAngleOffset;

            _currentArrowTransform.rotation = Quaternion.AngleAxis(finalAngle, Vector3.forward);
        }

        UpdateLine();
    }

    private void SpawnNewArrow()
    {
        if (arrowPrefab == null) return;

        Quaternion spawnRotation = transform.rotation * Quaternion.Euler(0, 0, arrowAngleOffset);
        GameObject newArrowObj = Instantiate(arrowPrefab, arrowSpawnPoint.position, spawnRotation);

        _currentArrowTransform = newArrowObj.transform;
        _currentArrowRb = newArrowObj.GetComponent<Rigidbody2D>();

        if (_currentArrowRb == null)
        {
            Destroy(newArrowObj);
            return;
        }

        _currentArrowRb.bodyType = RigidbodyType2D.Kinematic;
        _currentArrowRb.linearVelocity = Vector2.zero;
        _currentArrowRb.angularVelocity = 0f;

        Collider2D arrowCol = newArrowObj.GetComponent<Collider2D>();
        if (arrowCol != null) arrowCol.enabled = false;

        _currentArrowTransform.SetParent(transform);
        _currentArrowTransform.position = stringMidRest.position;

        _hasArrow = true;
    }

    // ================================================================
    // الدالة الأساسية للإطلاق (تم تعديلها لتشغيل الصوت)
    // ================================================================
    // في سكريبت BowStringController2D.cs

    private void FireArrowInternal(Vector2 shootDir, float pullAmount)
    {
        // نرجّع الحبل مكانه
        stringMid.position = stringMidRest.position;
        UpdateLine();

        // ================================================================
        // التعديل الجوهري هنا: قراءة الصوت من السهم (أي نوع كان)
        // ================================================================
        if (_currentArrowTransform != null && _audioSource != null)
        {
            // 1. محاولة العثور على سكريبت السهم العادي (ArrowStick2D)
            ArrowStick2D stickScript = _currentArrowTransform.GetComponent<ArrowStick2D>();

            // 2. محاولة العثور على سكريبت السهم المتفجر (ArrowExplosion)
            ArrowExplosion explodeScript = _currentArrowTransform.GetComponent<ArrowExplosion>();

            // 3. التحقق وتشغيل الصوت بناءً على السكريبت الموجود
            if (stickScript != null && stickScript.uniqueLaunchSound != null)
            {
                // تشغيل صوت السهم العادي باستخدام الـ Volume الخاص به
                _audioSource.PlayOneShot(stickScript.uniqueLaunchSound, stickScript.launchVolume);
            }
            // إذا لم يكن سهماً عادياً، نتحقق هل هو سهم متفجر؟
            else if (explodeScript != null && explodeScript.launchSound != null)
            {
                // تشغيل صوت السهم المتفجر باستخدام الـ Volume الخاص به
                _audioSource.PlayOneShot(explodeScript.launchSound, explodeScript.launchVolume);
            }
        }
        // ================================================================


        if (_currentArrowTransform != null && _currentArrowRb != null)
        {
            // ... (باقي كود الإطلاق الفيزيائي كما هو تماماً بدون تغيير) ...
            _currentArrowTransform.SetParent(null);

            Collider2D arrowCol = _currentArrowTransform.GetComponent<Collider2D>();
            if (arrowCol != null) arrowCol.enabled = true;

            if (!isPlayerControlled)
                pullAmount = 1f;

            float finalForce = launchForce * Mathf.Clamp01(pullAmount);

            _currentArrowRb.bodyType = RigidbodyType2D.Dynamic;
            _currentArrowRb.linearVelocity = shootDir * finalForce;

            float angle = Mathf.Atan2(shootDir.y, shootDir.x) * Mathf.Rad2Deg;
            float finalAngle = angle + (isPlayerControlled ? 0f : arrowAngleOffset);
            _currentArrowTransform.rotation = Quaternion.AngleAxis(finalAngle, Vector3.forward);

            _currentArrowTransform = null;
            _currentArrowRb = null;
        }

        if (!isPlayerControlled)
        {
            _hasArrow = false;
            StartCoroutine(ReloadArrow());
        }
    }
    // ... (باقي الدوال ReloadArrow, AI_FireArrow, LateUpdate, UpdateLine, UpdateLinePublic تبقى كما هي) ...
    private IEnumerator ReloadArrow()
    {
        yield return new WaitForSeconds(reloadDelay);
        SpawnNewArrow();
        UpdateLine();
    }

    // إطلاق العدو
    public void AI_FireArrow()
    {
        // إن كان ميت → لا تطلق
        if (myHealth != null && myHealth.isDead)
            return;

        if (_currentArrowTransform == null || _currentArrowRb == null || !_hasArrow) return;

        Vector2 shootDir = -_bowForwardDir;
        FireArrowInternal(shootDir, 1f);
    }



    private void LateUpdate()
    {
        if (enabled) UpdateLine();
    }

    private void UpdateLine()
    {
        if (_line == null || stringTop == null || stringMid == null || stringBottom == null) return;

        _line.positionCount = 3;
        _line.SetPosition(0, stringTop.position);
        _line.SetPosition(1, stringMid.position);
        _line.SetPosition(2, stringBottom.position);
    }

    public void UpdateLinePublic()
    {
        UpdateLine();
    }
}