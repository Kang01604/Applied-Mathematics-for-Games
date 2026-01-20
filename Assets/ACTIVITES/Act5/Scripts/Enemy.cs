using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    // --- Global List for Towers to access ---
    public static List<Enemy> ActiveEnemies = new List<Enemy>();

    [Header("Stats")]
    public int maxHealth = 2;
    public float speed = 3f;
    private int _currentHealth;

    [Header("Pathfinding")]
    public Transform[] waypoints; // Assign these when spawning
    private int _targetIndex = 0;

    [Header("Visuals")]
    public Transform healthBarSprite; // Drag the Green Bar child here

    void OnEnable()
    {
        ActiveEnemies.Add(this);
        _currentHealth = maxHealth;
    }

    void OnDisable()
    {
        ActiveEnemies.Remove(this);
    }

    public void SetPath(Transform[] newPath)
    {
        waypoints = newPath;
        transform.position = waypoints[0].position; // Start at the first point
        _targetIndex = 1; // Move to the second point
    }

    void Update()
    {
        MoveAlongPath();
    }

    void MoveAlongPath()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Move towards current target waypoint
        Transform targetPoint = waypoints[_targetIndex];
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);

        // Check if we reached the point (using a very small distance)
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            _targetIndex++; // Target the next point

            // If we reached the end of the path, disappear
            if (_targetIndex >= waypoints.Length)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        UpdateHealthBar();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

void UpdateHealthBar()
    {
        if (healthBarSprite != null)
        {
            // 1. Calculate the percentage (0 to 1)
            float pct = (float)_currentHealth / maxHealth;
            if (pct < 0) pct = 0;

            // 2. Get the CURRENT scale first (so we keep your Y = 0.1)
            Vector3 newScale = healthBarSprite.localScale;

            // 3. Only change the X value
            newScale.x = pct; 

            // 4. Apply the new scale back to the object
            healthBarSprite.localScale = newScale;
        }
    }

    void Die()
    {
        // Add particle effects here if you want
        Destroy(gameObject);
    }
}