using UnityEngine;

public class TurretAI : MonoBehaviour
{
    [Header("Setup")]
    public Transform playerTarget;      // Drag the Player object here
    public GameObject projectilePrefab; // Drag the Bullet Prefab here
    public Transform firePoint;         // Tip of the gun

    [Header("Stats")]
    public float rotationSpeed = 5f;
    public float detectionRange = 7f;   // Vision distance
    public float firingAngle = 10f;     // Vision cone (10 degrees)
    public float fireCooldown = 1.5f;   // Seconds between shots

    private float _nextFireTime = 0f;

    void Update()
    {
        if (playerTarget == null) return;

        // Get Distance and Direction
        Vector3 directionToPlayer = playerTarget.position - transform.position;
        float distance = directionToPlayer.magnitude;

        // Rotate towards Player
        // Subtract 90 degrees because Unity 2D sprites usually face UP
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // Check if to fire
        if (distance <= detectionRange)
        {
            // Calculate angle between Turret's front (transform.up) and Player
            float angleToPlayer = Vector3.Angle(transform.up, directionToPlayer);

            // If angle is small (turret is facing player)
            if (angleToPlayer < firingAngle)
            {
                if (Time.time >= _nextFireTime)
                {
                    Fire();
                    _nextFireTime = Time.time + fireCooldown;
                }
            }
        }
    }

    void Fire()
    {
        if (projectilePrefab == null) return;

        // Spawn position
        Vector3 spawnPos = (firePoint != null) ? firePoint.position : transform.position;

        // Spawn bullet with SAME rotation as Turret
        GameObject bullet = Instantiate(projectilePrefab, spawnPos, transform.rotation);

        // Pass target info to bullet
        TurretProjectile projScript = bullet.GetComponent<TurretProjectile>();
        if (projScript != null)
        {
            projScript.Initialize(playerTarget);
        }
    }
    
    // Debug visuals in Scene View
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}