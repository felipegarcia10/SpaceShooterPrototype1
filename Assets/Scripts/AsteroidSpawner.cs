using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private float spawnInterval = 2f;

    [SerializeField] private float spawnHeight = 1f; // How far above screen to spawn

    [Header("Asteroid Settings")]
    [SerializeField] private float asteroidSpeed = 3f;
    [SerializeField] private float asteroidSpeedVariation = 1f;

    private Camera mainCamera;
    private float minX, maxX;
    private float spawnY;
    private float nextSpawnTime;
    private Transform playerTransform;


    void Start()
    {
        nextSpawnTime = Time.time;
    }

    void Update()
    {
        if (Time.time - nextSpawnTime >= spawnInterval )
        {
            Debug.Log("ENTROOOOO::::");
            nextSpawnTime = Time.time;
            SpawnAsteroid();
        }
    }

    void SpawnAsteroid()
    {
        Instantiate(asteroidPrefab, transform.position, transform.rotation);
    }

}