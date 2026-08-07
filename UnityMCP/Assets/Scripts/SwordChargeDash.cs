using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum DashState { Idle, Charging, Dashing, Recovery }

[RequireComponent(typeof(SwordMovement))]
public class SwordChargeDash : MonoBehaviour
{
    [Header("Charge")]
    public float maxChargeTime = 1.0f;
    public float chargingMoveMultiplier = 0f;

    [Header("Dash")]
    public float minDashDistance = 3f;
    public float maxDashDistance = 10f;
    public float dashDuration = 0.2f;
    public float dashRadius = 0.75f;

    [Header("Damage")]
    public float baseDamage = 20f;
    public float critMultiplier = 2f;

    [Header("Recovery")]
    public float recoveryDuration = 0.1f;
    public float recoveryMoveMultiplier = 0.3f;

    [Header("VFX (optional)")]
    public ParticleSystem chargeVFX;
    public TrailRenderer dashTrailVFX;

    public DashState State { get; private set; } = DashState.Idle;
    public float ChargeLevel { get; private set; }

    private SwordMovement movement;
    private SwordEvade evade;
    private Transform cam;
    private float chargeTimer;
    private float dashTimer;
    private float recoveryTimer;
    private Vector3 dashDirection;
    private Vector3 dashStartPos;
    private float dashDistance;
    private readonly HashSet<Collider> hitThisDash = new HashSet<Collider>();

void Awake()
    {
        movement = GetComponent<SwordMovement>();
        evade = GetComponent<SwordEvade>();
        cam = Camera.main != null ? Camera.main.transform : null;
        if (chargeVFX != null) chargeVFX.Stop();
        if (dashTrailVFX != null) dashTrailVFX.emitting = false;
    }

void Update()
    {
        if (cam == null && Camera.main != null) cam = Camera.main.transform;

        var mouse = Mouse.current;
        var kb = Keyboard.current;
        bool pressDown = (mouse != null && mouse.leftButton.wasPressedThisFrame) || (kb != null && kb.eKey.wasPressedThisFrame);
        bool pressUp = (mouse != null && mouse.leftButton.wasReleasedThisFrame) || (kb != null && kb.eKey.wasReleasedThisFrame);
        bool evading = evade != null && evade.IsEvading;

        switch (State)
        {
            case DashState.Idle:
                movement.moveSpeedMultiplier = evading ? 0f : 1f;
                if (!evading && pressDown)
                {
                    StartCharging();
                }
                break;

            case DashState.Charging:
                movement.moveSpeedMultiplier = chargingMoveMultiplier;
                chargeTimer += Time.deltaTime;
                ChargeLevel = Mathf.Clamp01(chargeTimer / maxChargeTime);
                UpdateChargeVFX();

                if (pressUp)
                {
                    ReleaseDash();
                }
                break;

            case DashState.Dashing:
                movement.moveSpeedMultiplier = 0f;
                UpdateDash();
                break;

            case DashState.Recovery:
                movement.moveSpeedMultiplier = recoveryMoveMultiplier;
                recoveryTimer -= Time.deltaTime;
                if (recoveryTimer <= 0f)
                {
                    State = DashState.Idle;
                }
                break;
        }
    }

    void StartCharging()
    {
        State = DashState.Charging;
        chargeTimer = 0f;
        ChargeLevel = 0f;
        if (chargeVFX != null) chargeVFX.Play();
    }

    void UpdateChargeVFX()
    {
        if (chargeVFX == null) return;
        var main = chargeVFX.main;
        main.startSizeMultiplier = Mathf.Lerp(0.5f, 2f, ChargeLevel);
        var emission = chargeVFX.emission;
        emission.rateOverTimeMultiplier = Mathf.Lerp(5f, 40f, ChargeLevel);
    }

    void ReleaseDash()
    {
        if (chargeVFX != null) chargeVFX.Stop();

        dashDistance = Mathf.Lerp(minDashDistance, maxDashDistance, ChargeLevel);
        dashDirection = FlattenForward();
        dashStartPos = transform.position;
        dashTimer = 0f;
        hitThisDash.Clear();

        State = DashState.Dashing;
        if (dashTrailVFX != null) dashTrailVFX.emitting = true;
    }

    void UpdateDash()
    {
        dashTimer += Time.deltaTime;
        float t = Mathf.Clamp01(dashTimer / Mathf.Max(dashDuration, 0.0001f));
        transform.position = dashStartPos + dashDirection * dashDistance * t;

        CheckDashHits();

        if (t >= 1f)
        {
            EndDash();
        }
    }

    void CheckDashHits()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, dashRadius, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hitThisDash.Contains(hit)) continue;
            if (!hit.CompareTag("Enemy")) continue;

            hitThisDash.Add(hit);
            EnemyDummy enemy = hit.GetComponent<EnemyDummy>();
            if (enemy != null)
            {
                float damage = baseDamage * (1f + ChargeLevel * (critMultiplier - 1f));
                enemy.TakeDamage(damage);
            }
        }
    }

    void EndDash()
    {
        State = DashState.Recovery;
        recoveryTimer = recoveryDuration;
        if (dashTrailVFX != null) dashTrailVFX.emitting = false;
    }

Vector3 FlattenForward()
    {
        Vector3 v = transform.forward;
        v.y = 0f;
        if (v.sqrMagnitude < 0.0001f) return transform.forward;
        return v.normalized;
    }
}
