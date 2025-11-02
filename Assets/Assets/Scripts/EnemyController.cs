using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemySpawner enemySpawner;
    private float moveSpeed = 3f;
    private float moveRange = 8f;
    private Vector3 startPos;

    private void Start()
    {
        enemySpawner = FindFirstObjectByType<EnemySpawner>(); // método actualizado
        startPos = transform.position;
    }

    private void Update()
    {
        // Movimiento oscilante dentro del margen de la pantalla
        transform.position = startPos + new Vector3(Mathf.Sin(Time.time * moveSpeed) * moveRange, 0, 0);
    }

    private void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.name.Contains("Bullet"))
    {
        EnemySpawner spawner = enemySpawner;
        Destroy(collision.gameObject);
        Destroy(gameObject);

        if (spawner != null)
            spawner.Invoke("SpawnEnemy", 0.5f);
    }
}
}
