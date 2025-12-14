using UnityEngine;

public class BowStringFollowFinger : MonoBehaviour
{
    [Header("References")]
    public Transform bowString;     // الحبل
    public Transform restPoint;     // مكان الحبل الطبيعي
    public Transform bowRoot;       // القوس نفسه (BowRoot)

    [Header("Settings")]
    public float maxPullDistance = 1f;   // أقصى مسافة شد (World Units)
    public bool limitAngle = true;
    public float minAngle = -60f;        // أقل زاوية دوران (درجات)
    public float maxAngle = 60f;         // أكبر زاوية دوران (درجات)

    private Camera _cam;
    private bool _dragging = false;

    private void Start()
    {
        _cam = Camera.main;

        // لو ما عيّنت restPoint من Inspector، نخلقه أوتوماتيكياً في مكان الحبل الحالي
        if (restPoint == null && bowString != null)
        {
            GameObject rp = new GameObject("StringRestPoint");
            rp.transform.position = bowString.position;
            rp.transform.rotation = bowString.rotation;
            rp.transform.parent = bowString.parent;
            restPoint = rp.transform;
        }
    }

    private void Update()
    {
        if (bowString == null || restPoint == null) return;

        // بداية السحب
        if (Input.GetMouseButtonDown(0))
        {
            _dragging = true;
        }

        // أثناء السحب
        if (_dragging && Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;

            // نأخذ نفس الـ Z تبع القوس عشان ScreenToWorldPoint يطلع صح
            Vector3 restScreenPos = _cam.WorldToScreenPoint(restPoint.position);
            mousePos.z = restScreenPos.z;

            Vector3 worldPos = _cam.ScreenToWorldPoint(mousePos);

            // اتجاه السحب من restPoint إلى الإصبع
            Vector3 dir = worldPos - restPoint.position;

            // تحديد أقصى مسافة شد
            if (dir.magnitude > maxPullDistance)
                dir = dir.normalized * maxPullDistance;

            // تحريك الحبل
            bowString.position = restPoint.position + dir;

            // 📌 الآن: ميلان القوس باتجاه الشد
            if (bowRoot != null)
            {
                // اتجاه السهم = من الحبل المشدود إلى restPoint (عكس اتجاه الشد)
                Vector3 aimDir = restPoint.position - bowString.position;

                // نحسب الزاوية في 2D (محور X يمين، Y فوق)
                float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

                // نحدد المدى لو حابب
                if (limitAngle)
                    angle = Mathf.Clamp(angle, minAngle, maxAngle);

                bowRoot.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        // عند الإفلات
        if (_dragging && Input.GetMouseButtonUp(0))
        {
            _dragging = false;

            // رجّع الحبل لمكانه الطبيعي
            bowString.position = restPoint.position;

            // ممكن ترجع القوس لوضعه الأساسي (اختياري)
            // bowRoot.rotation = Quaternion.identity;
        }
    }
}
