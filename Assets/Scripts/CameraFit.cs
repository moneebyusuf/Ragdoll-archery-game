using UnityEngine;

[ExecuteInEditMode]
public class CameraFit : MonoBehaviour
{
    // Set this to your design resolution (e.g., 1920 or 1080)
    public float targetWidth = 10.0f; // World units, not pixels!

    void Start()
    {
        AdjustCamera();
    }

    void Update()
    {
        // Only run in editor to update resizing in real-time
#if UNITY_EDITOR
        AdjustCamera();
#endif
    }

    void AdjustCamera()
    {
        Camera cam = GetComponent<Camera>();

        // Calculate the required size to fit the target width
        // Formula: Size = (Width / AspectRatio) / 2
        float currentAspect = (float)Screen.width / (float)Screen.height;
        cam.orthographicSize = (targetWidth / currentAspect) / 2f;
    }
}