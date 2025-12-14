using UnityEngine;

public class BalanceDamageReceiver : MonoBehaviour
{
    [Header("Balance Settings")]
    [Tooltip("القيمة التي سيتم طرحها من قوة التوازن عند كل إصابة")]
    public float forceReductionPerHit = 200f; // قيمة مقترحة، عدلها حسب رغبتك

    // مصفوفة لتخزين كل سكريبتات التوازن في الأبناء
    private balance[] _allBalanceScripts;

    void Start()
    {
        // البحث التلقائي عن كل سكريبتات التوازن في هذا الكائن وأبنائه
        _allBalanceScripts = GetComponentsInChildren<balance>();

        if (_allBalanceScripts.Length == 0)
        {
            Debug.LogWarning($"Warning: No 'balance' scripts found on {gameObject.name} or its children!");
        }
    }

    // دالة عامة يتم استدعاؤها من السهم لتطبيق ضرر التوازن
    public void TakeBalanceDamage()
    {
        if (_allBalanceScripts == null) return;

        // المرور على كل سكريبت توازن وتطبيق تقليل القوة
        foreach (balance script in _allBalanceScripts)
        {
            if (script != null)
            {
                // تقليل القوة الحالية بمقدار محدد، مع التأكد من عدم النزول تحت الصفر
                script.force = Mathf.Max(0f, script.force - forceReductionPerHit);
            }
        }

        Debug.Log($"{gameObject.name} took balance damage. Force reduced on {_allBalanceScripts.Length} parts.");
    }
}