using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("قائمة العناصر الممكن ظهورها")]
    [Tooltip("اسحب هنا بريفابات الفواكه وبريفاب القنبلة")]
    public GameObject[] itemsToSpawn; // مصفوفة تحمل كل الاحتمالات

    [Header("إعدادات وقت الظهور")]
    [Tooltip("الوقت بالثواني بين كل ظهور وآخر")]
    public float spawnInterval = 2f;
    [Tooltip("وقت التأخير قبل بدء أول ظهور")]
    public float startDelay = 1f;

    [Header("إعدادات مكان الظهور")]
    [Tooltip("مدى الانتشار الأفقي العشوائي (على محور X)")]
    public float xRange = 6f;

    void Start()
    {
        // بدء تكرار دالة الظهور بشكل تلقائي
        InvokeRepeating(nameof(SpawnRandomObject), startDelay, spawnInterval);
    }

    void SpawnRandomObject()
    {
        // التحقق من أن القائمة ليست فارغة لتجنب الأخطاء
        if (itemsToSpawn.Length == 0)
        {
            Debug.LogWarning("ItemSpawner: القائمة فارغة! يرجى إضافة بريفابات في الـ Inspector.");
            return;
        }

        // 1. اختيار عنصر عشوائي من القائمة
        // Random.Range مع المصفوفات يختار رقماً من 0 إلى ما قبل الطول بواحد
        int randomIndex = Random.Range(0, itemsToSpawn.Length);
        GameObject selectedPrefab = itemsToSpawn[randomIndex];

        // 2. تحديد موقع ظهور عشوائي على المحور الأفقي
        // نستخدم موقع المولّد الحالي كنقطة انطلاق
        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPosition = new Vector3(transform.position.x + randomX, transform.position.y, 0f);

        // 3. إنشاء الكائن المختار في الموقع المحدد
        // لا نحتاج لإضافة قوة هنا لأن كل كائن (فاكهة أو قنبلة) يدفع نفسه في سكريبت الخاص
        Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
    }
}