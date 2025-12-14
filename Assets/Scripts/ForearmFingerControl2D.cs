using UnityEngine;

public class ForearmFingerControl2D : MonoBehaviour
{
    public float minAngle = -20f;   // أقل زاوية للساعد
    public float maxAngle = 120f;   // أكبر زاوية (فوق الرأس)
    public float pixelsToAngle = 0.25f; // حساسية السحب

    bool dragging;
    float startMouseY;
    float startAngle;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            startMouseY = Input.mousePosition.y;
            startAngle = transform.eulerAngles.z;
        }

        if (dragging && Input.GetMouseButton(0))
        {
            float dy = Input.mousePosition.y - startMouseY;

            // إصبع لتحت (dy سالب) → نطرح السالب → الزاوية تكبر → الساعد يطلع لفوق
            float targetAngle = startAngle - dy * pixelsToAngle;

            if (targetAngle > 180) targetAngle -= 360;
            if (targetAngle < -180) targetAngle += 360;

            targetAngle = Mathf.Clamp(targetAngle, minAngle, maxAngle);

            transform.rotation = Quaternion.AngleAxis(targetAngle, Vector3.forward);
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }
    }
}
