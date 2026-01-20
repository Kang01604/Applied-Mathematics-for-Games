using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float hitDistance = 0.5f; // How close to hit
    
    private Enemy _targetEnemy;
    private bool _initialized = false;

    public void Setup(Enemy target)
    {
        _targetEnemy = target;
        _initialized = true;
        
        // Destroy after 3 seconds so missed bullets don't last forever
        Destroy(gameObject, 3f); 
    }

    void Update()
    {
        if (!_initialized) return;

        // 1. Move Forward (relative to self)
        transform.position += transform.up * speed * Time.deltaTime;

        // 2. Check Collision
        // We check against the specific target. If the target died while bullet was flying, just destroy bullet.
        if (_targetEnemy == null)
        {
            Destroy(gameObject); 
            return;
        }

        float dist = Vector3.Distance(transform.position, _targetEnemy.transform.position);
        if (dist < hitDistance)
        {
            _targetEnemy.TakeDamage(1);
            Destroy(gameObject); // Destroy bullet
        }
    }
}