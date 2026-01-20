using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] pathWaypoints; // Drag your 4 Waypoints here
    
    public float spawnInterval = 2f;
    private float _nextSpawnTime;

    void Update()
    {
        if (Time.time >= _nextSpawnTime)
        {
            SpawnEnemy();
            _nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || pathWaypoints.Length == 0) return;

        // Instantiate at the first waypoint location
        GameObject enemyObj = Instantiate(enemyPrefab, pathWaypoints[0].position, Quaternion.identity);
        
        Enemy enemyScript = enemyObj.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetPath(pathWaypoints);
        }
    }
}