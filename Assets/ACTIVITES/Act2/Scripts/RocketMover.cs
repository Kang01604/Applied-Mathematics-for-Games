using UnityEngine;

public class RocketMover : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f; // Destroy after 3 seconds

    private Vector3 _direction;
    private bool _initialized = false;

    public void Setup(Vector3 dir)
    {
        _direction = dir;
        _initialized = true;
        Destroy(gameObject, lifetime); // Auto destroy
    }

    void Update()
    {
        if (!_initialized) return;

        // Move straight in the direction given
        transform.position += _direction * speed * Time.deltaTime;
    }
}