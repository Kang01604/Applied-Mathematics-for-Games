using UnityEngine;

public class TowerAI : MonoBehaviour
{
    [Header("Setup")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Stats")]
    public float range = 6f;
    public float fireRate = 1f;
    public float turnSpeed = 10f;
    
    private float _nextFireTime = 0f;
    private Enemy _currentTarget;

    void Update()
    {
        UpdateTarget();
        
        if (_currentTarget != null)
        {
            AimAndFire();
        }
    }

    void UpdateTarget()
    {
        // Simple logic: Find closest enemy
        float shortestDistance = Mathf.Infinity;
        Enemy nearestEnemy = null;

        foreach (Enemy enemy in Enemy.ActiveEnemies)
        {
            if (enemy == null) continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        // Only lock on if within range
        if (shortestDistance <= range)
        {
            _currentTarget = nearestEnemy;
        }
        else
        {
            _currentTarget = null;
        }
    }

    void AimAndFire()
    {
        // 1. Rotate towards Enemy
        Vector3 dir = _currentTarget.transform.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // 2. Check alignment to fire
        // If angle difference is small (< 10 degrees), we are aiming correctly
        if (Vector3.Angle(transform.up, dir) < 10f)
        {
            if (Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + 1f / fireRate;
            }
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bulletGO = Instantiate(projectilePrefab, spawnPos, transform.rotation);
        
        TowerProjectile bulletScript = bulletGO.GetComponent<TowerProjectile>();
        if (bulletScript != null)
        {
            bulletScript.Setup(_currentTarget);
        }
    }

    // Visualization for Debugging
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}