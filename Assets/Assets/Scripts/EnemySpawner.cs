using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    private GameObject currentEnemy;

    public float spawnZ = 15f; // Distancia al fondo del mapa
    public float minX = -8f;
    public float maxX = 8f;
    public float minDistanceFromPlayer = 3f;

    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if (currentEnemy == null)
        {
            float randomX = GetValidSpawnX();
            Vector3 spawnPos = new Vector3(randomX, player != null ? player.position.y : 0f, spawnZ);
            currentEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }

    private float GetValidSpawnX()
    {
        float randomX;
        int attempts = 0;

        do
        {
            randomX = Random.Range(minX, maxX);
            attempts++;
        } while (player != null && Mathf.Abs(randomX - player.position.x) < minDistanceFromPlayer && attempts < 10);

        return randomX;
    }
}
