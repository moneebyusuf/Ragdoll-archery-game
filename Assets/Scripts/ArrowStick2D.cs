using UnityEngine;
using System.Collections;

// نضيف هذا السطر لضمان وجود مكون المفصل
[RequireComponent(typeof(AudioSource), typeof(Rigidbody2D), typeof(FixedJoint2D))]
public class ArrowStick2D : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 50;
    public int headshotDamage = 100;

    [Header("Fine Tuning")]
    // هذه المسافة مهمة جداً الآن، هي تحدد أين تقع نقطة الارتكاز على السهم نفسه
    // عدلها بحيث تكون عند رأس السهم تماماً
    public float distanceToTip = 0.5f;

    [Header("Settings")]
    public float penetrationDepth = 0.1f;
    [Header("Stick Tuning (Ragdoll Style)")]
    [Tooltip("أقل سرعة للسهم لكي يعلق")]
    public float minStickSpeed = 5f;

    // لم نعد بحاجة لـ impactImpulse هنا لأن الفيزياء ستتولى الأمر، لكن يمكن تركها لدفعة إضافية
    // public float impactImpulse = 2f; 

    [Tooltip("كم يزيد عمق الغرس مع السرعة")]
    public float penetrationPerSpeed = 0.02f;

    [Tooltip("أقصى عمق ممكن للغرس")]
    public float maxExtraPenetration = 0.15f;

    public float destroyDelay = 5f;

    [Header("Valid Targets")]
    public string[] stickableTags = { "EnemyBody", "PlayerBody", "Ground", "PlayerHead", "EnemyHead" };

    [Header("Audio Settings")]
    public AudioClip uniqueLaunchSound;
    [Range(0f, 1f)] public float launchVolume = 1f;
    [Space(5)]
    public AudioClip travelSound;
    [Space(5)]
    public AudioClip fleshImpactSound;
    [Range(0f, 1f)] public float fleshVolume = 1f;
    [Space(5)]
    public AudioClip groundImpactSound;
    [Range(0f, 1f)] public float groundVolume = 1f;

    private Rigidbody2D _rb;
    private Collider2D _col;
    private ArrowRotation2D _rotationScript;
    private AudioSource _audioSource;
    private FixedJoint2D _joint; // مرجع للمفصل
    private bool _hasStuck = false;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _rotationScript = GetComponent<ArrowRotation2D>();
        _audioSource = GetComponent<AudioSource>();
        _joint = GetComponent<FixedJoint2D>(); // الحصول على المفصل

        // تعطيل المفصل في البداية
        _joint.enabled = false;

        _audioSource.playOnAwake = false;
        _audioSource.spatialBlend = 1f;
    }

    // =========================================================
    // === التعديل الرئيسي في هذه الدالة ===
    // =========================================================
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_hasStuck) return;
        if (collision.gameObject.CompareTag(gameObject.tag)) return;

        string hitTag = collision.gameObject.tag;
        // string myTag = gameObject.tag; // غير مستخدم حالياً

        // 1. نقلنا التحقق من التاج إلى هنا (في البداية)
        bool isValidTarget = false;
        foreach (string tag in stickableTags)
        {
            if (hitTag == tag) { isValidTarget = true; break; }
        }

        PlayImpactSound(hitTag);

        // 2. تعديل شرط الضرر: يجب أن يكون هدفاً صالحاً، وألا يكون أرضاً
        // (الشرط القديم كان فقط: if (hitTag != "Ground"))
        if (isValidTarget && hitTag != "Ground")
        {
            // (كود تطبيق الضرر يبقى كما هو - تم اختصاره هنا للتركيز على الفيزياء)
            // ... Apply Damage Logic ...
            int finalDamage = damageAmount;
            bool isHeadshot = (hitTag == "PlayerHead" || hitTag == "EnemyHead");
            if (isHeadshot) finalDamage = headshotDamage;
            GameObject hitObject = collision.gameObject;
            ApplyHealthDamage(hitObject, finalDamage);
            ApplyBalanceDamage(hitObject);
        }

        // 3. شرط الالتصاق يستخدم نفس المتغير الذي حسبناه في البداية
        if (isValidTarget)
        {
            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed >= minStickSpeed)
            {
                // نمرر الـ Rigidbody للجسم الذي اصطدمنا به
                StickArrowRealistic(collision, collision.rigidbody);
            }
        }
    }
    // =========================================================

    // =========================================================
    // === الدالة المعدلة: استخدام Joint بدلاً من Parenting ===
    // =========================================================
    void StickArrowRealistic(Collision2D collisionData, Rigidbody2D targetRB)
    {
        _hasStuck = true;

        // 1. إيقاف سكريبت الدوران
        if (_rotationScript != null) _rotationScript.enabled = false;

        // 2. تعطيل كولايدر السهم نفسه لمنع التصادمات المتكررة مع الهدف
        _col.enabled = false;

        // 3. تصحيح الزاوية الأخير (مهم جداً للواقعية)
        // نجبر السهم على أن تكون زاويته مطابقة لاتجاه سرعته لحظة الاصطدام
        Vector2 dir = _rb.linearVelocity.normalized;
        if (dir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        // 4. إعداد الفيزياء (Ragdoll Style)
        // يبقى السهم Dynamic ليكون له وزن ويتحرك فيزيائياً
        _rb.bodyType = RigidbodyType2D.Dynamic;
        // يمكنك زيادة كتلة السهم هنا ليكون تأثيره أكبر على عضو الراجدول
        // _rb.mass = 0.2f; 

        // 5. إعداد المفصل (Joint Setup) - جوهر التعديل
        if (_joint != null && targetRB != null)
        {
            _joint.enabled = true;
            _joint.connectedBody = targetRB; // ربط السهم بالجسم الهدف

            // لضمان الالتصاق في نقطة التلامس بالضبط:
            // نلغي الإعداد التلقائي لنقوم به يدوياً وبدقة
            _joint.autoConfigureConnectedAnchor = false;

            // نقطة الارتكاز على السهم: هي رأس السهم (على محور X المحلي)
            _joint.anchor = Vector2.right * distanceToTip;

            // نقطة الارتكاز على الهدف: هي نقطة الاصطدام العالمية محولة إلى نظام إحداثيات الهدف المحلي
            Vector2 contactPointWorld = collisionData.GetContact(0).point;
            _joint.connectedAnchor = targetRB.transform.InverseTransformPoint(contactPointWorld);
        }
        // ملاحظة: إذا كان الهدف (مثل الأرض) لا يملك Rigidbody، سيعمل المفصل أيضاً
        // ولكنه سيربط السهم بنقطة ثابتة في العالم (وهو المطلوب للأرض الثابتة).

        // لم نعد نستخدم SetParent
        // transform.SetParent(collisionData.transform, true);

        // بدء العد التنازلي للتدمير
        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(DestroyArrowAfterTime());
        }
    }
    // =========================================================

    // ... (دوال الصوت والضرر تبقى كما هي) ...
    void PlayImpactSound(string tag) { /* ... */  if (_audioSource == null) return; AudioClip clipToPlay = null; float volumeToUse = 1f; if (tag == "PlayerBody" || tag == "PlayerHead" || tag == "EnemyBody" || tag == "EnemyHead") { clipToPlay = fleshImpactSound; volumeToUse = fleshVolume; } else if (tag == "Ground") { clipToPlay = groundImpactSound; volumeToUse = groundVolume; } if (clipToPlay != null) { _audioSource.PlayOneShot(clipToPlay, volumeToUse); } }
    void ApplyHealthDamage(GameObject hitObject, int damageToApply) { /* ... */ HealthController healthScript = hitObject.transform.root.GetComponent<HealthController>(); if (healthScript != null) healthScript.TakeDamage(damageToApply); else { healthScript = hitObject.GetComponentInParent<HealthController>(); if (healthScript != null) healthScript.TakeDamage(damageToApply); } }
    void ApplyBalanceDamage(GameObject hitObject) { /* ... */ BalanceDamageReceiver balanceReceiver = hitObject.transform.root.GetComponent<BalanceDamageReceiver>(); if (balanceReceiver != null) balanceReceiver.TakeBalanceDamage(); else { balanceReceiver = hitObject.GetComponentInParent<BalanceDamageReceiver>(); if (balanceReceiver != null) balanceReceiver.TakeBalanceDamage(); } }

    private IEnumerator DestroyArrowAfterTime()
    {
        yield return new WaitForSeconds(destroyDelay);
        // عند التدمير، نفك المفصل أولاً بأمان
        if (_joint != null)
        {
            _joint.connectedBody = null;
            _joint.enabled = false;
        }
        Destroy(gameObject);
    }
}