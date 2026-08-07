using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SwordMovement))]
public class SwordEvade : MonoBehaviour
{
    [Header("Evade")]
    public float evadeDistance = 4f;
    public float evadeDuration = 0.15f;
    public float cooldownDuration = 1.5f;

    [Header("VFX (optional)")]
    public TrailRenderer evadeTrailVFX;

    public bool IsEvading { get; private set; }
    public float CooldownRemaining { get; private set; }
    public float CooldownDuration => cooldownDuration;

    private SwordMovement movement;
    private SwordChargeDash chargeDash;
    private float evadeTimer;
    private Vector3 evadeStartPos;
    private Vector3 evadeDirection;

    void Awake()
    {
        movement = GetComponent<SwordMovement>();
        chargeDash = GetComponent<SwordChargeDash>();
        if (evadeTrailVFX != null) evadeTrailVFX.emitting = false;
    }

    void Update()
    {
        if (CooldownRemaining > 0f)
        {
            CooldownRemaining -= Time.deltaTime;
            if (CooldownRemaining < 0f) CooldownRemaining = 0f;
        }

        if (IsEvading)
        {
            UpdateEvade();
            return;
        }

        var kb = Keyboard.current;
        bool pressed = kb != null && kb.spaceKey.wasPressedThisFrame;
        bool canEvade = CooldownRemaining <= 0f && (chargeDash == null || chargeDash.State == DashState.Idle);

        if (pressed && canEvade)
        {
            StartEvade();
        }
    }

    void StartEvade()
    {
        IsEvading = true;
        evadeTimer = 0f;
        evadeStartPos = transform.position;
        evadeDirection = ComputeInputDirection();
        CooldownRemaining = cooldownDuration;
        if (evadeTrailVFX != null) evadeTrailVFX.emitting = true;
    }

    void UpdateEvade()
    {
        evadeTimer += Time.deltaTime;
        float t = Mathf.Clamp01(evadeTimer / Mathf.Max(evadeDuration, 0.0001f));
        transform.position = evadeStartPos + evadeDirection * evadeDistance * t;

        if (movement != null) movement.moveSpeedMultiplier = 0f;

        if (t >= 1f)
        {
            IsEvading = false;
            if (evadeTrailVFX != null) evadeTrailVFX.emitting = false;
        }
    }

    Vector3 ComputeInputDirection()
    {
        float h = 0f;
        float v = 0f;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed) h -= 1f;
            if (kb.dKey.isPressed) h += 1f;
            if (kb.sKey.isPressed) v -= 1f;
            if (kb.wKey.isPressed) v += 1f;
        }

        Vector3 dir = transform.forward * v + transform.right * h;
        if (dir.sqrMagnitude < 0.0001f) dir = transform.forward;
        return dir.normalized;
    }
}
