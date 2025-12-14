using UnityEngine;
using System.Collections;

public class HealthController : MonoBehaviour
{
    [Header("إعدادات النوع")]
    [Tooltip("ضع علامة صح هنا فقط إذا كان هذا السكريبت على اللاعب")]
    public bool isPlayer = false;

    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead = false;

    [Header("References")]
    [Tooltip("اختياري: لربط نظام الـ Ragdoll القديم أو تفعيل التوازن")]
    public CharacterStatus myCharacterStatus;

    [Header("Death Settings")]
    [Tooltip("كم ثانية يبقى العدو ساقط قبل أن يُدمَّر")]
    public float enemyDestroyDelay = 2f;

    // ============================================================
    // التعديل الأول: تغيير القيمة إلى -8
    // ============================================================
    [Tooltip("الارتفاع الذي يعتبر الكائن عنده ميتاً إذا سقط تحته")]
    public float fallDeathYThreshold = -8f;
    // ============================================================

    // مرجع لشريط صحة العدو
    private EnemyHealthBar _enemyHealthBar;

    // نبقي على هذه المراجع لأننا نحتاجها في دالة الموت لتعطيل الأنظمة الرئيسية
    private GameObject _rootObject;
    private Rigidbody2D _rootRb;

    private void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        // العثور على الجذر (نحتاجه فقط لتعطيل الأشياء عند الموت)
        _rootObject = transform.root.gameObject;
        _rootRb = _rootObject.GetComponent<Rigidbody2D>();

        if (_rootRb == null)
        {
            _rootRb = _rootObject.AddComponent<Rigidbody2D>();
            _rootRb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (!isPlayer)
        {
            _enemyHealthBar = GetComponentInChildren<EnemyHealthBar>();
        }

        UpdateUI();
    }

    // ============================================================
    // <<< التعديل الثاني: فحص الكائن الحالي فقط >>>
    // ============================================================
    private void Update()
    {
        // إذا كان الكائن ميتاً بالفعل، لا داعي للفحص
        if (isDead) return;

        // نتحقق من موقع الكائن الذي يحمل هذا السكريبت مباشرة (transform.position)
        // بدلاً من الكائن الجذري (_rootObject)
        if (transform.position.y <= fallDeathYThreshold)
        {
            // Debug.Log($"{gameObject.name} fell past -8!"); // للتجربة

            // تنفيذ الموت الفوري
            Die();
        }
    }
    // ============================================================

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        UpdateUI();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth += (int)amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (isDead) return;
        if (isPlayer)
        {
            if (PlayerUIManager.instance != null)
                PlayerUIManager.instance.UpdateHealthBar(currentHealth, maxHealth);
        }
        else
        {
            if (_enemyHealthBar != null)
                _enemyHealthBar.UpdateHealth(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        currentHealth = 0;
        UpdateUI();

        // --- تعطيل الأنظمة المشتركة على الكائن الجذر ---
        // (هذا ضروري ليموت الكائن بالكامل وليس فقط الجزء الذي عليه السكريبت)
        EnemyAIController aiController = _rootObject.GetComponent<EnemyAIController>();
        if (aiController != null) { aiController.StopAllCoroutines(); aiController.enabled = false; }

        BowStringController2D bowController = _rootObject.GetComponentInChildren<BowStringController2D>();
        if (bowController != null) { bowController.StopAllCoroutines(); bowController.isPlayerControlled = false; }

        BalanceDamageReceiver balanceReceiver = _rootObject.GetComponent<BalanceDamageReceiver>();
        if (balanceReceiver != null) { balanceReceiver.enabled = false; }
        // -------------------------------------------------------

        if (isPlayer)
        {
            // ================== موت اللاعب (Game Over) ==================

            // 1. تعطيل سكريبتات تحكم اللاعب المحددة (مهم جداً)
            PlayerJumpController jumpCtrl = _rootObject.GetComponent<PlayerJumpController>();
            if (jumpCtrl != null) jumpCtrl.enabled = false;

            ArcherAim2D aimCtrl = _rootObject.GetComponentInChildren<ArcherAim2D>();
            if (aimCtrl != null) aimCtrl.enabled = false;


            // 2. تفعيل فيزياء السقوط للاعب
            if (_rootRb != null)
            {
                _rootRb.bodyType = RigidbodyType2D.Dynamic;
                _rootRb.freezeRotation = false; // السماح بالدوران لسقوط واقعي
            }

            // 3. إبلاغ المدير بأن اللعبة انتهت (هو سيتولى عرض النص والعودة للقائمة)
            if (GameManager.instance != null)
                GameManager.instance.GameOver();
        }
        else
        {
            // ================== موت العدو (Ragdoll) ==================
            if (myCharacterStatus != null) myCharacterStatus.enabled = false;

            Rigidbody2D[] allBodies = _rootObject.GetComponentsInChildren<Rigidbody2D>();
            foreach (var rb in allBodies)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 1.5f;
                rb.freezeRotation = false;
            }

            if (GameManager.instance != null)
                GameManager.instance.EnemyKilled();

            StartCoroutine(DestroyAfterDelay());
        }
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(enemyDestroyDelay);
        if (_rootObject != null)
        {
            Destroy(_rootObject);
        }
    }
}