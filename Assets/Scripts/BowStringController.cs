using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BowStringController : MonoBehaviour
{
    [Header("Points")]
    public Transform stringTop;
    public Transform stringMid;       // نقطة منتصف الحبل
    public Transform stringBottom;

    [Header("Bow & Arrow")]
    public Transform bowRoot;         // BowRoot
    public Transform arrowOnString;   // السهم الموجود على القوس
    public float maxPullDistance = 0.5f; // أقصى مسافة شد (وحدة عالمية)
    public float launchForce = 25f;      // قوة إطلاق السهم

    private Camera _cam;
    private LineRenderer _line;
    private Vector3 _midRestPos;      // مكان منتصف الحبل الطبيعي
    private Vector3 _arrowRestLocalPos;
    private bool _dragging = false;
    private Rigidbody _arrowRb;

    private void Start()
    {
        _cam = Camera.main;
        _line = GetComponent<LineRenderer>();

        if (stringTop == null || stringMid == null || stringBottom == null)
        {
            Debug.LogError("Assign StringTop, StringMid, StringBottom in inspector!");
            enabled = false;
            return;
        }

        if (arrowOnString == null)
        {
            Debug.LogError("Assign ArrowOnString in inspector!");
            enabled = false;
            return;
        }

        _arrowRb = arrowOnString.GetComponent<Rigidbody>();
        if (_arrowRb == null)
        {
            Debug.LogError("ArrowOnString needs a Rigidbody!");
            enabled = false;
            return;
        }

        // سماكة الحبل
        _line.startWidth = 0.02f;
        _line.endWidth = 0.02f;

        _midRestPos = stringMid.position;
        _arrowRestLocalPos = arrowOnString.localPosition;

        UpdateLine();
    }

    private void Update()
    {
        if (!_line || _cam == null) return;

        // بداية السحب
        if (Input.GetMouseButtonDown(0))
        {
            _dragging = true;

            // خلي السهم ثابت على القوس (ما يتحرك فيزيائياً)
            _arrowRb.isKinematic = true;
            _arrowRb.linearVelocity = Vector3.zero;
            _arrowRb.angularVelocity = Vector3.zero;
        }

        // أثناء السحب
        if (_dragging && Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;
            Vector3 restScreenPos = _cam.WorldToScreenPoint(_midRestPos);
            mousePos.z = restScreenPos.z;
            Vector3 worldPos = _cam.ScreenToWorldPoint(mousePos);

            Vector3 dir = worldPos - _midRestPos;

            // تحديد أقصى مسافة شد
            if (dir.magnitude > maxPullDistance)
                dir = dir.normalized * maxPullDistance;

            // حرك منتصف الحبل
            stringMid.position = _midRestPos + dir;

            // حرك السهم مع منتصف الحبل
            arrowOnString.position = stringMid.position;

            // خلّي السهم باتجاه القوس (يمين / اتجاه bowRoot)
            if (bowRoot != null)
                arrowOnString.rotation = bowRoot.rotation;

            UpdateLine();
        }

        // عند الإفلات
        if (_dragging && Input.GetMouseButtonUp(0))
        {
            _dragging = false;

            // كم شدينا؟ 0 → 1
            float pullAmount = (stringMid.position - _midRestPos).magnitude / maxPullDistance;
            pullAmount = Mathf.Clamp01(pullAmount);

            // اتجاه الإطلاق = من الحبل المشدود إلى مكانه الطبيعي
            Vector3 shootDir = (_midRestPos - stringMid.position).normalized;
            if (bowRoot != null)
                shootDir = bowRoot.right.normalized; // لو قوسك يواجه +X

            // رجّع الحبل
            stringMid.position = _midRestPos;
            UpdateLine();

            // فعّل الفيزياء على السهم وخليه يطير
            _arrowRb.isKinematic = false;
            _arrowRb.linearVelocity = shootDir * launchForce * pullAmount;

            // ⚠️ لو بدك بعدها تعيد تحميل سهم جديد:
            // StartCoroutine(ResetArrowAfterSeconds(0.5f));
        }
    }

    private void LateUpdate()
    {
        UpdateLine();
    }

    private void UpdateLine()
    {
        _line.positionCount = 3;
        _line.SetPosition(0, stringTop.position);
        _line.SetPosition(1, stringMid.position);
        _line.SetPosition(2, stringBottom.position);
    }

    // مثال لو حابب تعيد السهم على القوس بعد وقت معيّن
    /*
    private IEnumerator ResetArrowAfterSeconds(float time)
    {
        yield return new WaitForSeconds(time);

        _arrowRb.isKinematic = true;
        arrowOnString.parent = bowRoot;
        arrowOnString.localPosition = _arrowRestLocalPos;
        arrowOnString.localRotation = Quaternion.identity;
    }
    */
}
