using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Spawn Timing")]
    public float initialSpawnInterval = 2f;
    public float minSpawnInterval = 0.5f;
    public float spawnIntervalDecayPerWave = 0.15f;
    public float waveDuration = 20f;

    [Header("Spawn Placement")]
    public float spawnRadius = 18f;
    public int enemiesPerSpawnStart = 1;
    public int maxActiveEnemies = 40;

    public int CurrentWave { get; private set; } = 1;
    public int ActiveEnemyCount { get; private set; }

    private float spawnTimer;
    private float waveTimer;
    private float currentSpawnInterval;
    private int currentEnemiesPerSpawn;

    void Awake()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        currentSpawnInterval = initialSpawnInterval;
        currentEnemiesPerSpawn = enemiesPerSpawnStart;
        spawnTimer = currentSpawnInterval;
    }

    void Update()
    {
        if (player == null || enemyPrefab == null) return;

        waveTimer += Time.deltaTime;
        if (waveTimer >= waveDuration)
        {
            waveTimer = 0f;
            CurrentWave++;
            currentSpawnInterval = Mathf.Max(minSpawnInterval, currentSpawnInterval - spawnIntervalDecayPerWave);
            currentEnemiesPerSpawn++;
        }

        ActiveEnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            spawnTimer = currentSpawnInterval;
            SpawnBatch();
        }
    }

    void SpawnBatch()
    {
        for (int i = 0; i < currentEnemiesPerSpawn; i++)
        {
            if (ActiveEnemyCount >= maxActiveEnemies) break;
            SpawnOne();
            ActiveEnemyCount++;
        }
    }

    void SpawnOne()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 offset = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * spawnRadius;
        Vector3 spawnPos = player.position + offset;
        spawnPos.y = 1f;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
