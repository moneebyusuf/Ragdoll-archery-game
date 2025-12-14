using UnityEngine;
using System.Collections.Generic;

public class PlayerJumpController : MonoBehaviour
{
    [Header("Jump Settings")]
    [Tooltip("قوة القفزة للأعلى")]
    public float jumpForce = 50f;
    [Tooltip("تكلفة الستامينا للقفزة الواحدة")]
    public float staminaCost = 20f;

    [Header("Balance Restoration Settings")]
    public float forceThreshold = 50f;
    public float restoredForceValue = 80f;

    [Header("Ground Detection")]
    public LayerMask groundLayer;
    public float groundCheckOffset = 0.05f;

    [Header("References")]
    public Rigidbody2D mainRigidbody;
    public StaminaController staminaController;
    public HealthController healthController;
    [Tooltip("اسحب كائن الصدر (Chest) هنا لتطبيق قوة القفز منه")]
    public Transform chestTransform;

    // =================================================================
    // التعديل 1: إضافة مرجع لسكريبت ArcherAim2D
    // =================================================================
    [Tooltip("اختياري: اسحب سكريبت ArcherAim2D الموجود على يد اللاعب هنا")]
    public ArcherAim2D archerAimScript;
    // =================================================================

    private balance[] _allBalanceScripts;
    private bool _isGrounded;
    private List<Collider2D> _playerColliders = new List<Collider2D>();
    private ContactFilter2D _groundFilter;
    private bool _jumpRequested = false;

    void Start()
    {
        _allBalanceScripts = GetComponentsInChildren<balance>();
        if (mainRigidbody == null) Debug.LogWarning("Assign Main Rigidbody.");
        if (staminaController == null) staminaController = GetComponent<StaminaController>();
        if (healthController == null) healthController = GetComponentInParent<HealthController>();
        if (chestTransform == null) Debug.LogWarning("يرجى تعيين كائن الصدر (Chest Transform)!");

        // =================================================================
        // التعديل 2: محاولة العثور على سكريبت اليد تلقائياً إذا لم يتم تعيينه
        // =================================================================
        if (archerAimScript == null)
        {
            archerAimScript = GetComponentInChildren<ArcherAim2D>();
        }
        // =================================================================

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (var col in colliders)
        {
            if (!col.isTrigger) _playerColliders.Add(col);
        }

        _groundFilter.useTriggers = false;
        _groundFilter.SetLayerMask(groundLayer);
        _groundFilter.useLayerMask = true;
    }

    void Update()
    {
        if (healthController != null && healthController.isDead) return;

        CheckGround_FullBody();

        if (_jumpRequested && _isGrounded)
        {
            AttemptJump();
            _jumpRequested = false;
        }
        else if (_jumpRequested && !_isGrounded)
        {
            _jumpRequested = false;
        }
    }

    public void OnJumpButtonPressed()
    {
        _jumpRequested = true;
    }

    private void CheckGround_FullBody()
    {
        _isGrounded = false;
        List<Collider2D> results = new List<Collider2D>();
        foreach (var playerCol in _playerColliders)
        {
            if (playerCol == null || !playerCol.enabled) continue;
            int hitCount = playerCol.Overlap(_groundFilter, results);
            if (hitCount > 0)
            {
                _isGrounded = true;
                return;
            }
        }
    }

    private void AttemptJump()
    {
        if (staminaController != null && staminaController.currentStamina >= staminaCost)
        {
            PerformJump();
        }
    }

    private void PerformJump()
    {
        staminaController.currentStamina -= staminaCost;
        if (chestTransform != null)
        {
            mainRigidbody.angularVelocity = 0f;
            mainRigidbody.AddForceAtPosition(Vector2.up * jumpForce, chestTransform.position, ForceMode2D.Impulse);
        }
        else
        {
            mainRigidbody.linearVelocity = new Vector2(mainRigidbody.linearVelocity.x, jumpForce);
        }

        HandleBalanceAndPose();

        // =================================================================
        // التعديل 3: استدعاء دالة إعادة تعيين اليد عند تنفيذ القفزة
        // =================================================================
        if (archerAimScript != null)
        {
            archerAimScript.ResetToIdle();
        }
        // =================================================================
    }

    private void HandleBalanceAndPose()
    {
        if (_allBalanceScripts == null) return;
        foreach (balance limbBalance in _allBalanceScripts)
        {
            if (limbBalance != null)
            {
                limbBalance.targetRot = 0f;
                if (limbBalance.force < forceThreshold)
                {
                    limbBalance.force = restoredForceValue;
                }
            }
        }
    }
}