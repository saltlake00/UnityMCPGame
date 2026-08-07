using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float invulnerabilityDuration = 0.5f;
    public Vector3 respawnPosition = new Vector3(0f, 1f, 0f);

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    private SwordEvade evade;
    private SwordMovement movement;
    private SwordChargeDash dash;
    private float invulnTimer;

    public bool IsInvulnerable => IsDead || invulnTimer > 0f || (evade != null && evade.IsEvading);

    void Awake()
    {
        CurrentHealth = maxHealth;
        evade = GetComponent<SwordEvade>();
        movement = GetComponent<SwordMovement>();
        dash = GetComponent<SwordChargeDash>();
    }

    void Update()
    {
        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.deltaTime;
        }

        if (IsDead)
        {
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                Respawn();
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsInvulnerable) return;

        CurrentHealth -= amount;
        invulnTimer = invulnerabilityDuration;

        if (CurrentHealth <= 0f)
        {
            CurrentHealth = 0f;
            Die();
        }
    }

    void Die()
    {
        IsDead = true;
        if (movement != null) movement.enabled = false;
        if (dash != null) dash.enabled = false;
        if (evade != null) evade.enabled = false;
    }

    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    public void Respawn()
    {
        CurrentHealth = maxHealth;
        IsDead = false;
        invulnTimer = 0f;
        transform.position = respawnPosition;
        if (movement != null) movement.enabled = true;
        if (dash != null) dash.enabled = true;
        if (evade != null) evade.enabled = true;
    }
}
