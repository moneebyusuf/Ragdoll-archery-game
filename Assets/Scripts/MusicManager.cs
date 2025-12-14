using UnityEngine;

public class MusicManager : MonoBehaviour
{
    // متغير ثابت (Static) لتخزين النسخة الوحيدة من هذا الكائن
    private static MusicManager instance;

    void Awake()
    {
        // التحقق: هل هناك نسخة أخرى من هذا الكائن موجودة بالفعل؟
        if (instance == null)
        {
            // إذا لم يكن هناك، فهذه هي النسخة الأولى والوحيدة
            instance = this;

            // السطر السحري: يمنع تدمير هذا الكائن عند تغيير المشهد
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // إذا كانت هناك نسخة أخرى موجودة مسبقاً (مثلاً عند العودة للقائمة الرئيسية)
            // فهذا الكائن الجديد يعتبر "مكرراً" ويجب تدميره فوراً لمنع تداخل الموسيقى
            Destroy(gameObject);
        }
    }
}