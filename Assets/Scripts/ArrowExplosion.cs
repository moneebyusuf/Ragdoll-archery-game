using System.Collections.Generic;
using UnityEngine;

// حذفنا سطر RequireComponent لأن القوس هو من سيشغل الصوت
public class ArrowExplosion : MonoBehaviour
{
    [Header("Explosion Setup")]
    [Tooltip("اسحب هنا بريفاب الانفجار (الذي يحتوي على تأثيرات وضرر)")]
    public GameObject explosionPrefab;

    [Header("Trigger Conditions")]
    [Tooltip("قائمة التاجات التي تسبب انفجار السهم عند الاصطدام بها")]
    public List<string> explodeOnTags = new List<string> { "Ground", "PlayerBody", "EnemyBody", "SimpleBox" };

    // =================================================================================
    // إعدادات الصوت (بيانات فقط)
    // =================================================================================
    [Header("Audio Settings (Read by Bow)")]
    [Tooltip("صوت إطلاق السهم (يقرأه القوس ويشغله)")]
    public AudioClip launchSound;
    [Tooltip("درجة ارتفاع صوت الإطلاق (من 0 إلى 1)")]
    [Range(0f, 1f)] public float launchVolume = 1f;

    // حذفنا المتغير _audioSource
    // =================================================================================

    private bool _hasExploded = false;

    // حذفنا دالة Awake
    // حذفنا دالة Start

    // هذه هي الدالة الأساسية: لحظة الاصطدام الفيزيائي
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_hasExploded) return;

        if (explodeOnTags.Contains(collision.gameObject.tag))
        {
            ContactPoint2D contact = collision.GetContact(0);
            Explode(contact.point);
        }
    }

    // دالة مساعدة لتنفيذ الانفجار
    void Explode(Vector2 explosionPos)
    {
        _hasExploded = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, explosionPos, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning($"Explosion prefab missing on arrow: {gameObject.name}");
        }

        Destroy(gameObject);
    }
}