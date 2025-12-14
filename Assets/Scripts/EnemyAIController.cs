using UnityEngine;
using System.Collections;

public class EnemyAIController : MonoBehaviour
{
    [Header("Accuracy Settings")]
    [Range(0f, 1f)]
    public float missChance = 0.35f;     // احتمال أن تكون الطلقة Miss كاملة
    public float goodShotMaxOffset = 0.15f;  // انحراف بسيط في الطلقات "الجيدة"
    public float missMinOffset = 0.5f;   // أقل انحراف في الطلقة اللي تغلط
    public float missMaxOffset = 1.5f;   // أكبر انحراف في الطلقة اللي تغلط
    [Header("References (يجب ربطها داخل البريفاب)")]
    public EnemyAim2D aimingScript;
    public BowStringController2D bowController;
    [Tooltip("health")]
    public HealthController enemyHealth;

    // هذه المصفوفة ستتم تعبئتها من الخارج (من الـ GameManager)
    private Transform[] playerBodyParts;

    [Header("AI Settings")]
    public float minWaitTime = 1f;
    public float maxWaitTime = 3f;
    public float pullDuration = 0.8f;

    // متغير مهم: يخبرنا هل العدو جاهز للعمل أم لا
    private bool isInitialized = false;

    private void Start()
    {
        // التحقق من المراجع الداخلية الهامة
        if (aimingScript == null || bowController == null || enemyHealth == null)
        {
            Debug.LogError($"EnemyAIController on {gameObject.name}: Missing internal references! Please fix in the Prefab.");
            return; // لا تكمل إذا كانت المراجع ناقصة
        }

        // ملاحظة: لم نعد نبحث عن اللاعب هنا.
        // سنبدأ الكوروتين، لكنه سينتظر حتى تتم التهيئة.
        StartCoroutine(AIBehaviorLoop());
    }

    // ==================================================================
    // دالة جديدة وحاسمة: يتم استدعاؤها من الـ GameManager لتعريف اللاعب
    // ==================================================================
    public void InitializeEnemy(Transform[] targets)
    {
        if (targets == null || targets.Length == 0)
        {
            Debug.LogWarning("Enemy Initialized with NO targets!");
            return;
        }

        playerBodyParts = targets;
        isInitialized = true; // الآن العدو يعرف من هو اللاعب وجاهز للعمل
    }
    // ==================================================================

    private IEnumerator AIBehaviorLoop()
    {
        // انتظار التهيئة من GameManager أو من TryFindPlayerLocally
        while (!isInitialized)
        {
            TryFindPlayerLocally();
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        while (true)
        {
            if (enemyHealth != null && enemyHealth.isDead)
                yield break;

            if (playerBodyParts == null || playerBodyParts.Length == 0)
            {
                TryFindPlayerLocally();
                yield return new WaitForSeconds(0.5f);
                continue;
            }

            if (bowController.CurrentArrowTransform == null)
            {
                // المفروض عندك SpawnNewArrow في Start، بس نخليها أمان لو حبيت تضيف EnsureArrowForAI لاحقاً
                yield return new WaitForSeconds(0.1f);
            }

            if (bowController.CurrentArrowTransform != null)
            {
                Transform randomTarget = playerBodyParts[Random.Range(0, playerBodyParts.Length)];
                if (randomTarget != null)
                {
                    aimingScript.currentTarget = randomTarget;

                    // 🔥 ضبط الانحراف (هنا السحر)
                    SetAimInaccuracy(randomTarget);

                    yield return new WaitForSeconds(0.5f);
                    yield return StartCoroutine(SimulateShot());

                    float waitTime = Random.Range(minWaitTime, maxWaitTime);
                    yield return new WaitForSeconds(waitTime);
                }
                else
                {
                    yield return null;
                }
            }

            else
            {
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
    private void SetAimInaccuracy(Transform target)
    {
        if (aimingScript == null || target == null) return;

        // اتجاه من العدو للهدف
        Vector2 dir = (target.position - aimingScript.chest.position);
        if (dir.sqrMagnitude < 0.0001f)
        {
            aimingScript.currentAimOffset = Vector2.zero;
            return;
        }

        dir.Normalize();

        // متجه عمودي (يسار/يمين) عشان الغلطة تكون "بحيطه" مش قصيرة/طويلة فقط
        Vector2 perp = new Vector2(-dir.y, dir.x);

        float r = Random.value;
        if (r < missChance)
        {
            // 🟥 طلقة Miss حقيقية: إزاحة كبيرة بالاتجاه الجانبي
            float missDist = Random.Range(missMinOffset, missMaxOffset);
            float sign = Random.value < 0.5f ? -1f : 1f;
            aimingScript.currentAimOffset = perp * missDist * sign;

            // Debug.Log("[EnemyAI] Forcing MISS shot");
        }
        else
        {
            // 🟩 طلقة "تقريباً على الهدف": انحراف بسيط
            aimingScript.currentAimOffset = Random.insideUnitCircle * goodShotMaxOffset;
        }
    }


    // (دالة SimulateShot تبقى كما هي بدون تغيير)
    private IEnumerator SimulateShot()
    {
        if (bowController.CurrentArrowTransform == null) yield break;
        if (bowController.rightHandJoint != null)
            bowController.rightHandJoint.enabled = true;
        Vector3 startPos = bowController.stringMidRest.position;
        Vector3 targetPos = aimingScript.currentTarget.position + (Vector3)aimingScript.currentAimOffset;
        Vector3 shootVector = targetPos - aimingScript.chest.position;
        shootVector.z = 0f;
        Vector3 pullDirection = -shootVector.normalized;
        Vector3 targetPullPos = startPos + (pullDirection.normalized * bowController.maxPullDistance);
        float timer = 0f;
        while (timer < pullDuration)
        {
            timer += Time.deltaTime;
            float t = timer / pullDuration;
            bowController.stringMid.position = Vector3.Lerp(startPos, targetPullPos, t);
            if (bowController.CurrentArrowTransform != null)
            {
                bowController.CurrentArrowTransform.position = bowController.stringMid.position;
                Vector2 shootDir = (bowController.stringMidRest.position - bowController.stringMid.position).normalized;
                float angle = Mathf.Atan2(shootDir.y, shootDir.x) * Mathf.Rad2Deg;
                bowController.CurrentArrowTransform.rotation = Quaternion.AngleAxis(angle + bowController.arrowAngleOffset, Vector3.forward);
            }
            bowController.UpdateLinePublic();
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        if (bowController.rightHandJoint != null)
            bowController.rightHandJoint.enabled = false;
        bowController.AI_FireArrow();
    }
    private void TryFindPlayerLocally()
    {
        if (playerBodyParts != null && playerBodyParts.Length > 0)
            return;

        GameObject playerRoot = GameObject.FindGameObjectWithTag("Player");
        if (playerRoot == null)
        {
            Debug.LogWarning($"[{name}] Player with tag 'Player' not found!");
            return;
        }

        var head = playerRoot.transform.Find("Head2");
        var chest = playerRoot.transform.Find("Chest");

        var list = new System.Collections.Generic.List<Transform>();
        if (head != null) list.Add(head);
        if (chest != null) list.Add(chest);

        if (list.Count == 0)
        {
            Debug.LogWarning($"[{name}] Player found but no Head2/Chest children!");
            return;
        }

        playerBodyParts = list.ToArray();
        isInitialized = true;

        Debug.Log($"[{name}] Player targets found locally: {playerBodyParts.Length}");
    }

}