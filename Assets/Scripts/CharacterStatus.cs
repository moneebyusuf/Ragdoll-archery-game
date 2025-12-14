using UnityEngine;

public class CharacterStatus : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("قوة التوازن الأصلية لكل الأجزاء (عند عدم وجود إصابات)")]
    public float originalForce = 500f;
    [Tooltip("قوة التوازن لكل الأجزاء بعد الإصابة الأولى (للترنح)")]
    public float damagedForce = 100f;

    // =========================================================
    // التغيير هنا: مصفوفة لتخزين كل سكريبتات التوازن الموجودة في الأبناء
    // جعلناها private لأننا سنجدها تلقائياً بالكود
    // =========================================================
    private balance[] _allBalanceScripts;

    // عداد الإصابات
    private int _hitCount = 0;

    void Start()
    {
        // =========================================================
        // البحث التلقائي عن كل سكريبتات التوازن في هذا الكائن وأبنائه
        // =========================================================
        _allBalanceScripts = GetComponentsInChildren<balance>();

        if (_allBalanceScripts.Length == 0)
        {
            Debug.LogWarning($"Warning: No 'balance' scripts found on {gameObject.name} or its children!");
        }

        // تعيين القوة الأصلية لجميع الأجزاء عند البدء
        SetForceOnAllParts(originalForce);
    }

    // =========================================================
    // دالة مساعدة جديدة لتطبيق قوة معينة على كل الأجزاء دفعة واحدة
    // =========================================================
    private void SetForceOnAllParts(float newForce)
    {
        if (_allBalanceScripts == null) return;

        // حلقة تكرارية للمرور على كل سكريبت توازن وجدناه
        foreach (balance script in _allBalanceScripts)
        {
            if (script != null)
            {
                script.force = newForce;
            }
        }
    }
    // =========================================================


    // دالة عامة يتم استدعاؤها عند الإصابة
    public void TakeDamage()
    {
        _hitCount++;

        if (_hitCount == 1)
        {
            // === الإصابة الأولى: تقليل توازن كل الأجزاء ===
            SetForceOnAllParts(damagedForce);
            Debug.Log($"{gameObject.name} Hit 1: All body parts force reduced to {damagedForce}.");
        }
        else if (_hitCount >= 2)
        {
            // === الإصابة الثانية أو أكثر: تصفير توازن كل الأجزاء للسقوط ===
            SetForceOnAllParts(0f);
            Debug.Log($"{gameObject.name} Hit 2+: All body parts force reduced to 0. Falling drastically.");
        }
    }
    public void TriggerDeathFall()
    {
        // تصفير قوة التوازن لكل الأجزاء فوراً
        SetForceOnAllParts(0f);
        Debug.Log($"{gameObject.name} has died and lost all balance force.");
    }

    // دالة لإعادة الضبط
    public void ResetCharacter()
    {
        _hitCount = 0;
        // إعادة القوة الأصلية لكل الأجزاء
        SetForceOnAllParts(originalForce);
    }
}