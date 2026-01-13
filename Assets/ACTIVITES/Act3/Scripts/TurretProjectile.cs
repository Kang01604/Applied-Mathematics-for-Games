using UnityEngine;
using UnityEngine.SceneManagement; // Needed to restart the scene

public class TurretProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 8f;
    public float killDistance = 0.5f; // Hitbox size
    public float lifeTime = 4f;       // Auto-destroy time

    private Transform _target;
    private bool _isActive = false;

    // Called by the Turret to set the target
    public void Initialize(Transform playerTarget)
    {
        _target = playerTarget;
        _isActive = true;
        Destroy(gameObject, lifeTime); // Cleanup
    }

    void Update()
    {
        // Move "Forward" (Up relative to the sprite)
        transform.position += transform.up * speed * Time.deltaTime;

        // Check Collision (Distance check)
        if (_isActive && _target != null)
        {
            float dist = Vector3.Distance(transform.position, _target.position);
            
            if (dist < killDistance)
            {
                RestartGame();
            }
        }
    }

    void RestartGame()
    {
        Debug.Log("Hit! Restarting Scene...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}