using UnityEngine;

public class AutoProjectileWeapon : MonoBehaviour
{
    public float fireInterval = 1f;
    public float projectileSpeed = 12f;
    public float projectileDamage = 10f;
    public float targetRange = 12f;
    public GameObject projectilePrefab;
    public Transform muzzle;

    public float FireCooldownRemaining { get; private set; }

    private float fireTimer;

    void Update()
    {
        fireTimer -= Time.deltaTime;
        FireCooldownRemaining = Mathf.Max(0f, fireTimer);

        if (fireTimer <= 0f)
        {
            TryFire();
            fireTimer = fireInterval;
        }
    }

    void TryFire()
    {
        if (projectilePrefab == null) return;

        Transform target = FindNearestEnemy();
        if (target == null) return;

        Vector3 spawnPos = muzzle != null ? muzzle.position : transform.position;
        Vector3 dir = target.position - spawnPos;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        dir.Normalize();

        GameObject go = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(dir, Vector3.up));
        Projectile proj = go.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.speed = projectileSpeed;
            proj.damage = projectileDamage;
        }
    }

    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float nearestDist = targetRange;

        for (int i = 0; i < enemies.Length; i++)
        {
            float d = Vector3.Distance(transform.position, enemies[i].transform.position);
            if (d <= nearestDist)
            {
                nearestDist = d;
                nearest = enemies[i].transform;
            }
        }

        return nearest;
    }
}
