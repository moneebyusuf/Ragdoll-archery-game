using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class BombController : MonoBehaviour
{
    [Header("إعدادات الحركة (جديد)")]
    [Tooltip("قوة القذف للأعلى عند الظهور")]
    public float initialUpwardForce = 12f;
    [Tooltip("قوة دوران عشوائية لجمالية الحركة")]
    public float tumbleForce = 5f;

    [Header("إعدادات الانفجار")]
    [Tooltip("ضع هنا بريفاب تأثير الانفجار (الذي يحتوي على سكريبت ExplosionDamage)")]
    public GameObject explosionPrefab;

    private Rigidbody2D _rb;
    private bool _hasExploded = false;

    void Start()
    {
        // الحصول على مكون الريجيدبادي
        _rb = GetComponent<Rigidbody2D>();

        // ================================================================
        // إعدادات الحركة الفيزيائية (مثل الفواكه تماماً)
        // ================================================================

        // 1. التأكد من أن الجسم ديناميكي ليتأثر بالقوى والجاذبية
        _rb.bodyType = RigidbodyType2D.Dynamic;

        // 2. تطبيق قوة دفع للأعلى (Impulse)
        _rb.AddForce(Vector2.up * initialUpwardForce, ForceMode2D.Impulse);

        // 3. تطبيق قوة دوران عشوائية
        _rb.AddTorque(Random.Range(-tumbleForce, tumbleForce), ForceMode2D.Impulse);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // إذا لم تنفجر بعد، وأصابها سهم (لاعب أو عدو)
        if (!_hasExploded && (other.CompareTag("PlayerArrow") || other.CompareTag("EnemyArrow")))
        {
            Explode();

            // اختياري: تدمير السهم الذي سبب الانفجار
            Destroy(other.gameObject);
        }
    }

    void Explode()
    {
        _hasExploded = true;

        // 1. إنشاء تأثير الانفجار في موقع القنبلة
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("لم يتم تعيين بريفاب الانفجار في سكريبت القنبلة!");
        }

        // 2. تدمير القنبلة نفسها
        Destroy(gameObject);
    }
}