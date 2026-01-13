using UnityEngine;
using UnityEngine.InputSystem; 
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Rocket Settings")]
    public GameObject rocketPrefab;
    public float fireRate = 2f;
    public int rocketCount = 1;
    public int maxRockets = 8;
    public float spawnDistance = 1f;

    private float _nextFireTime;
    private List<PowerUp> _allPowerUps = new List<PowerUp>();

    void Start()
    {
        UpdatePowerUpList();
    }

    void Update()
    {
        HandleMovement();
        HandleShooting();
        CheckCollisions();
    }

    void HandleMovement()
    {
        // Check if a keyboard exists
        if (Keyboard.current == null) return;

        float moveX = 0f;
        float moveY = 0f;

        // Manual checks for WASD or Arrow Keys
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            moveY = 1f;
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            moveY = -1f;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveX = 1f;
        else if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveX = -1f;

        // Apply Movement
        Vector3 moveDir = new Vector3(moveX, moveY, 0).normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }
    // ------------------------------------

    void HandleShooting()
    {
        if (Time.time >= _nextFireTime)
        {
            FireRockets();
            _nextFireTime = Time.time + fireRate;
        }
    }

    void FireRockets()
    {
        if (rocketPrefab == null) return;

        float angleStep = 360f / rocketCount;
        float angleOffset = angleStep / 2f; 

        for (int i = 0; i < rocketCount; i++)
        {
            float currentAngle = (i * angleStep) + angleOffset;
            float angleRad = currentAngle * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);
            Vector3 spawnPos = transform.position + (direction * spawnDistance);

            GameObject rocket = Instantiate(rocketPrefab, spawnPos, Quaternion.identity);
            
            // Force the top of the sprite to face the movement direction
            rocket.transform.up = direction;

            RocketMover mover = rocket.GetComponent<RocketMover>();
            if (mover != null)
            {
                mover.Setup(direction);
            }
        }
    }

    void CheckCollisions()
    {
        float collectRadius = 0.5f;

        for (int i = _allPowerUps.Count - 1; i >= 0; i--)
        {
            if (_allPowerUps[i] == null) {
                _allPowerUps.RemoveAt(i);
                continue;
            }

            float dist = Vector3.Distance(transform.position, _allPowerUps[i].transform.position);
            if (dist < collectRadius)
            {
                CollectPowerUp(_allPowerUps[i]);
            }
        }
    }

    void CollectPowerUp(PowerUp powerUp)
    {
        if (rocketCount < maxRockets)
        {
            rocketCount++;
            Debug.Log($"PowerUp! Rockets: {rocketCount}");
        }

        _allPowerUps.Remove(powerUp);
        Destroy(powerUp.gameObject);
    }

    public void UpdatePowerUpList()
    {
        _allPowerUps = new List<PowerUp>(FindObjectsByType<PowerUp>(FindObjectsSortMode.None));
    }
}