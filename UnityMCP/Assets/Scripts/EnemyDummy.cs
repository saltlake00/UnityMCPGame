using UnityEngine;

public class EnemyDummy : MonoBehaviour
{
    public float maxHealth = 50f;
    public float moveSpeed = 2f;
    public Transform target;

    private float currentHealth;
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

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
        {
            transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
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
        Destroy(gameObject);
    }
}
