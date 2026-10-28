using UnityEngine;

namespace DefaultNamespace.Enemies
{
    public class EnemiesSpawner
    {
        public Enemy Spawn(EnemyStats enemyStats, Vector3 position, Transform parent = null)
        {
            var enemy = Object.Instantiate(enemyStats.Prefab, position, Quaternion.identity, parent);
            enemy.Initialize(enemyStats);

            return enemy;
        }
    }
}