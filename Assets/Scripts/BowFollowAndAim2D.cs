using UnityEngine;

public class BowFollowAndAim2D : MonoBehaviour
{
    [Header("Hand that holds the bow")]
    public Rigidbody2D holdingHand;   // اليد اللي ماسكة القوس (ArmL / ForearmL)
    public Vector2 handOffset;        // إزاحة بسيطة من اليد إلى مكان القوس

    [Header("Aiming")]
    public float rotationOffset = 0f; // تعويض زاوية لو القوس مقلوب

    private Camera _cam;

    private void Start()
    {
        _cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (holdingHand == null || _cam == null)
            return;

        // 1) حرّك القوس لمكان اليد + الأوفست
        Vector3 basePos = holdingHand.position;

        // الأوفست حسب اتجاه اليد (right / up)
        Vector3 offsetWorld =
            holdingHand.transform.right * handOffset.x +
            holdingHand.transform.up * handOffset.y;

        transform.position = basePos + offsetWorld;

        // 2) لفّ القوس باتجاه الماوس
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = _cam.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        Vector3 dir = worldPos - transform.position;
        dir.z = 0f;

        if (dir.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation =
                Quaternion.AngleAxis(angle + rotationOffset, Vector3.forward);
        }
    }

}
