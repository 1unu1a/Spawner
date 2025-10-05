using UnityEngine;

public class EnemySpawnerV2 : MonoBehaviour
{
    [SerializeField] private EnemyBase enemyPrefab;
    [SerializeField] private MovingTarget target;

    public void SpawnEnemy()
    {
        if (enemyPrefab == null || target == null)
        {
            return;
        }

        EnemyBase enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        enemy.Init(target.transform);
    }
}