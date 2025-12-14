using UnityEngine;

public class BowFollowHand2D : MonoBehaviour
{
    public Transform hand;           // اليد اللي ماسكة القوس (مثلاً ArmL)
    public Vector2 positionOffset;   // إزاحة بسيطة من مركز اليد
    public float rotationOffset;     // دوران إضافي بالدرجات

    void LateUpdate()
    {
        if (!hand) return;

        // حساب الإزاحة في فضاء اليد (right = اتجاه الذراع، up = عمودي عليه)
        Vector3 offsetWorld =
            hand.right * positionOffset.x +
            hand.up * positionOffset.y;

        // مكان القوس
        transform.position = hand.position + offsetWorld;

        // دوران القوس = دوران اليد + أوفست (مثلاً 90 أو -90)
        transform.rotation =
            hand.rotation * Quaternion.Euler(0f, 0f, rotationOffset);
    }
}
