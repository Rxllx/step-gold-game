using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnRate = 1.5f;
    public float spawnX = 10f;   // RIGHT SIDE
    public float spawnY = 0f;    // SAME LINE (flat ground)

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        Vector3 pos = new Vector3(spawnX, spawnY, 0f);

        Instantiate(enemyPrefab, pos, Quaternion.identity);
    }
}