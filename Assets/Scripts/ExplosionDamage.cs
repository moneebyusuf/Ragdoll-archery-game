using UnityEngine;
using System.Collections.Generic;

// يضمن هذا السطر إضافة مكون AudioSource تلقائياً إذا لم يكن موجوداً
[RequireComponent(typeof(ParticleSystem), typeof(AudioSource))]
public class ExplosionDamage : MonoBehaviour
{
    [Header("إعدادات الضرر")]
    [Tooltip("مقدار الضرر لكل شظية واحدة")]
    public int damagePerParticle = 1;
    [Tooltip("قائمة التاجات المستهدفة")]
    public List<string> targetTags = new List<string> { "PlayerBody", "PlayerHead", "EnemyBody", "EnemyHead" };

    [Header("إعدادات الفيزياء (Ragdoll Force)")]
    [Tooltip("قوة الدفع الفيزيائية لكل شظية تصطدم بالجسم.")]
    public float forcePerParticle = 10f;

    // ================================================================
    // إضافة جديدة: إعدادات الصوت
    // ================================================================
    [Header("إعدادات الصوت")]
    [Tooltip("ملف صوت الانفجار (Boom!)")]
    public AudioClip explosionSound;
    [Range(0f, 1f)]
    [Tooltip("مستوى صوت الانفجار")]
    public float explosionVolume = 1f;
    // ================================================================

    private ParticleSystem _particleSystem;
    private AudioSource _audioSource; // متغير للوصول لمكون الصوت
    private List<ParticleCollisionEvent> _collisionEvents = new List<ParticleCollisionEvent>();

    void Start()
    {
        // الحصول على المكونات
        _particleSystem = GetComponent<ParticleSystem>();
        _audioSource = GetComponent<AudioSource>(); // الحصول على مكون الصوت

        // التحقق من صحة إعدادات البارتيكل
        if (_particleSystem == null)
        {
            Debug.LogError("خطأ: مفقود ParticleSystem!"); enabled = false; return;
        }
        var collision = _particleSystem.collision;
        if (!collision.enabled || !collision.sendCollisionMessages)
        {
            Debug.LogError("تنبيه: يجب تفعيل Collision و Send Collision Messages في نظام الجسيمات ليعمل الضرر!");
        }

        // ================================================================
        // تشغيل الصوت عند البدء
        // ================================================================
        if (_audioSource != null && explosionSound != null)
        {
            // نستخدم PlayOneShot لتشغيل الصوت مرة واحدة
            _audioSource.PlayOneShot(explosionSound, explosionVolume);
        }
        // ================================================================


        // حساب وقت التدمير: نأخذ الزمن الأطول (إما مدة الجسيمات أو مدة الصوت)
        var main = _particleSystem.main;
        float particleDuration = main.duration + main.startLifetime.constantMax;
        // حساب مدة الصوت (إذا كان موجوداً)
        float audioDuration = (explosionSound != null) ? explosionSound.length : 0f;

        // نختار المدة الأطول بينهما لضمان عدم انقطاع الصوت أو الجسيمات
        float destroyDelay = Mathf.Max(particleDuration, audioDuration);

        // تدمير كائن الانفجار بعد انتهاء المدة الأطول + ثانية احتياطية
        Destroy(gameObject, destroyDelay + 0.5f);
    }

    void OnParticleCollision(GameObject other)
    {
        if (targetTags.Contains(other.tag))
        {
            int numCollisionEvents = _particleSystem.GetCollisionEvents(other, _collisionEvents);

            // تطبيق الضرر
            HealthController health = other.GetComponent<HealthController>();
            if (health == null) health = other.GetComponentInParent<HealthController>();

            if (health != null)
            {
                int totalDamage = numCollisionEvents * damagePerParticle;
                health.TakeDamage(totalDamage);
            }

            // تطبيق القوة الفيزيائية
            Rigidbody2D targetPartRb = other.GetComponent<Rigidbody2D>();
            if (targetPartRb != null && targetPartRb.bodyType == RigidbodyType2D.Dynamic)
            {
                for (int i = 0; i < numCollisionEvents; i++)
                {
                    Vector2 forceDirection = _collisionEvents[i].velocity.normalized;
                    Vector2 impactPoint = _collisionEvents[i].intersection;
                    targetPartRb.AddForceAtPosition(forceDirection * forcePerParticle, impactPoint, ForceMode2D.Impulse);
                }
            }
        }
    }
}