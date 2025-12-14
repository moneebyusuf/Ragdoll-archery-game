using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    // نستخدم LateUpdate لضمان أن الكاميرا تحركت أولاً
    void LateUpdate()
    {
        // نجعل هذا الكائن ينظر في نفس اتجاه نظر الكاميرا
        transform.forward = mainCamera.transform.forward;
    }
}