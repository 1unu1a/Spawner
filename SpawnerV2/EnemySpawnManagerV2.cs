using UnityEngine;
using System.Collections;

public class EnemySpawnManagerV2 : MonoBehaviour
{
    [SerializeField] private EnemySpawnerV2[] spawners;
    [SerializeField] private float spawnInterval = 2f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (spawners.Length == 0)
            {
                yield break;
            }

            int randomIndex = Random.Range(0, spawners.Length);
            spawners[randomIndex].SpawnEnemy();
        }
    }
}