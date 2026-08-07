using UnityEngine;

public class EnemyDummy : MonoBehaviour
{
    public float maxHealth = 50f;
    public float moveSpeed = 2f;
    public float attackRange = 1.2f;
    public float attackDamage = 8f;
    public float attackCooldown = 1f;
    public Transform target;
    public GameObject expOrbPrefab;

    private float currentHealth;
    private float attackTimer;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    private Renderer rend;
    private Color originalColor;

    void Awake()
    {
        currentHealth = maxHealth;
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

void Update()
    {
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;

        if (distance > attackRange)
        {
            Vector3 dir = toTarget.normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
        else if (toTarget.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        if (distance <= attackRange && attackTimer <= 0f)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(attackDamage);
            }
            attackTimer = attackCooldown;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        FlashHit();
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void FlashHit()
    {
        if (rend == null) return;
        rend.material.color = Color.white;
        Invoke(nameof(ResetColor), 0.1f);
    }

    void ResetColor()
    {
        if (rend != null) rend.material.color = originalColor;
    }

void Die()
    {
        if (expOrbPrefab != null)
        {
            Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
