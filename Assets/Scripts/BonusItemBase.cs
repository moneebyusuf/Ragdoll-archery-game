using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public abstract class BonusItemBase : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("قوة القذف للأعلى عند الظهور")]
    public float initialUpwardForce = 12f;

    [Tooltip("قوة دوران عشوائية لجمالية الحركة")]
    public float tumbleForce = 5f;

    protected Rigidbody2D rb;
    protected Collider2D col;
    protected bool hasBeenHit = false;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        col.isTrigger = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0.5f;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * initialUpwardForce, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-tumbleForce, tumbleForce), ForceMode2D.Impulse);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasBeenHit) return;

        if (collision.CompareTag("PlayerArrow") || collision.CompareTag("EnemyArrow"))
        {
            StickToArrow(collision.transform);
        }
    }

    private void StickToArrow(Transform arrowTransform)
    {
        hasBeenHit = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        col.enabled = false;

        transform.SetParent(arrowTransform);

        ApplyEffect(arrowTransform);

        Debug.Log($"{gameObject.name} hit by {arrowTransform.tag}!");
    }

    protected abstract void ApplyEffect(Transform arrowHit);
}
