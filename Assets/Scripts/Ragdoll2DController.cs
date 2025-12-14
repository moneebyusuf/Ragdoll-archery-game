using UnityEngine;

public class Ragdoll2DController : MonoBehaviour
{
    public Rigidbody2D handRb;          // Rigidbody2D تبع اليد (نفس هذا الأوبجكت غالباً)
    public Transform bowHoldPoint;      // BowHoldPoint على القوس
    public float followSpeed = 10f;     // سرعة اللحاق (كبّر/صغّر حتى تحسها طبيعية)
    public bool onlyVertical = true;    // لو true اليد تتحرك بس فوق/تحت

    private void Reset()
    {
        handRb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (handRb == null || bowHoldPoint == null) return;

        Vector2 currentPos = handRb.position;
        Vector2 targetPos = bowHoldPoint.position;

        if (onlyVertical)
        {
            // نحافظ على X الحالي لليد، ونغيّر Y بس
            targetPos.x = currentPos.x;
        }

        // حركة ناعمة باتجاه الهدف
        Vector2 newPos = Vector2.Lerp(currentPos, targetPos, followSpeed * Time.fixedDeltaTime);
        handRb.MovePosition(newPos);
    }
}
