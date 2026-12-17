using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemies & Spawns")]
    [SerializeField] private GameObject tankEnemy, fastEnemy, stillEnemy;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Wave Settings")]
    [SerializeField] private int maxEnemies = 20;
    [SerializeField] private int minPerWave = 2;
    [SerializeField] private int maxPerWave = 4;
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private float spawnRadius = 2.5f;
    [SerializeField] private float minSpacing = 1.6f;

    [Header("UI & Next Door")]
    [SerializeField] private TextMeshProUGUI enemyCountText;
    [SerializeField] private LevelDoor doorToOpen;
    [SerializeField] private EnemySpawner previousSpawner;

    private readonly HashSet<GameObject> deadEnemies = new();
    private readonly List<GameObject> enemyPool = new();

    private int totalSpawned;
    private int enemiesKilled;
    private float timer;
    private bool active;
    private bool finished;

    private void Awake()
    {
        if (tankEnemy != null) enemyPool.Add(tankEnemy);
        if (fastEnemy != null) enemyPool.Add(fastEnemy);
        if (stillEnemy != null) enemyPool.Add(stillEnemy);
    }

    public void StartFloor()
    {
        if (active || finished) return;

        if (previousSpawner != null && previousSpawner != this)
        {
            previousSpawner.StopFloor();
        }

        active = true;
        timer = spawnInterval;
        UpdateCounter();
    }

    public void StopFloor()
    {
        active = false;
        enabled = false;
    }

    public void RegisterEnemyDeath(GameObject enemy)
    {

        Debug.Log("RegisterEnemyDeath called");
        if (!active || finished) return;
        if (enemy != null && !deadEnemies.Add(enemy)) return;

        enemiesKilled = Mathf.Min(maxEnemies, enemiesKilled + 1);
        Debug.Log($"Enemy died! Remaining: {Mathf.Max(0, maxEnemies - enemiesKilled)}");
        UpdateCounter();

        if (enemiesKilled >= maxEnemies)
        {
            finished = true;
            active = false;
            if (doorToOpen != null)
            {
                doorToOpen.OpenDoor();
            }
        }
    }

    private void Update()
    {
        if (!active || finished || totalSpawned >= maxEnemies) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            int leftToSpawn = maxEnemies - totalSpawned;
            int count = Mathf.Min(Random.Range(minPerWave, maxPerWave + 1), leftToSpawn);
            SpawnWave(count);
            timer = 0f;
        }
    }

    private void SpawnWave(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0 || enemyPool.Count == 0 || count <= 0) return;

        Transform area = spawnPoints[Random.Range(0, spawnPoints.Length)];
        List<Vector3> usedPositions = new();

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = GetSpacedPos(area.position, usedPositions);
            usedPositions.Add(pos);

            GameObject prefab = enemyPool[Random.Range(0, enemyPool.Count)];
            Instantiate(prefab, pos, area.rotation, transform);
            totalSpawned++;
        }
    }

    private Vector3 GetSpacedPos(Vector3 center, List<Vector3> usedPositions)
    {
        for (int i = 0; i < 15; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 candidate = center + new Vector3(offset.x, 0f, offset.y);

            bool tooClose = false;
            for (int j = 0; j < usedPositions.Count; j++)
            {
                if (Vector3.Distance(candidate, usedPositions[j]) < minSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose) return candidate;
        }

        return center;
    }

    private void UpdateCounter()
    {
        if (enemyCountText == null) return;

        int left = Mathf.Max(0, maxEnemies - enemiesKilled);
        enemyCountText.text = left > 0 ? $"{left} ENEMIES LEFT" : "ENTER THE NEXT FLOOR";
    }
}