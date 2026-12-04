using UnityEngine;

/// <summary>
/// Spawns enemies at random Y positions within a specified range.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] enemyPrefabs; // Assign all 8 enemy prefabs in inspector
    public float initialSpawnInterval = 5f; // starting seconds between spawns
    public float minSpawnInterval = 0.5f; // minimum seconds between spawns
    public float spawnIntervalDecreaseRate = 0.01f; // how fast interval decreases per second
    public float minY = -4f; // Minimum Y offset from transform
    public float maxY = 4f; // Maximum Y offset from transform

    [Header("References")]
    public Game game;

    [Header("Waves (US-Boss)")]
    [Tooltip("Wave progression; a WaveManager component is added automatically if none assigned.")]
    public WaveManager waveManager;
    [Tooltip("Boss prefab handed to the WaveManager; it spawns it on boss waves and registers it with Game.")]
    public GameObject bossPrefab;

    private float spawnTimer;
    private float spawnInterval;
    private float elapsedTime;

    private void Awake()
    {
        if (game == null)
        {
            game = FindObjectOfType<Game>();
        }
        spawnInterval = initialSpawnInterval;
        spawnTimer = spawnInterval;
        elapsedTime = 0f;

        // US-Boss: ensure a WaveManager exists so boss waves (every 10 waves)
        // trigger boss announcements and boss spawns while the game runs.
        if (waveManager == null)
        {
            waveManager = GetComponent<WaveManager>();
            if (waveManager == null)
            {
                waveManager = gameObject.AddComponent<WaveManager>();
            }
        }
        waveManager.game = game;
        if (bossPrefab != null) waveManager.bossPrefab = bossPrefab;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        
        // Gradually decrease spawn interval over time, but don't go below minimum
        spawnInterval = Mathf.Max(initialSpawnInterval - (elapsedTime * spawnIntervalDecreaseRate), minSpawnInterval);
        
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs != null && enemyPrefabs.Length > 0)
        {
            // Randomly select one of the 8 enemy prefabs
            int randomIndex = Random.Range(0, enemyPrefabs.Length);
            GameObject selectedPrefab = enemyPrefabs[randomIndex];
            
            float randomY = Random.Range(minY, maxY);
            Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y + randomY);
            GameObject newEnemyObj = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
            
            if (game != null)
            {
                Enemy newEnemy = newEnemyObj.GetComponent<Enemy>();
                if (newEnemy != null)
                {
                    game.enemies.Add(newEnemy);
                }
            }
        }
    }
}
