using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int maxEnemies = 5;
    public float spawnInterval = 3f;
    public float spawnAreaWidth = 15f;
    public float spawnAreaLength = 15f;
    public float yPosition = 0.5f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
            {
                SpawnEnemy();
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null) return;

        Vector3 spawnPosition = GetSpawnPosition();
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    Vector3 GetSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized *
                              Mathf.Max(spawnAreaWidth, spawnAreaLength) / 2;

        Vector3 spawnPosition = player.position +
                               new Vector3(randomCircle.x, yPosition, randomCircle.y);

        return spawnPosition;
    }
}