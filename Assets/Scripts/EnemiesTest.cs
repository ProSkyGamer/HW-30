using System;
using System.Collections.Generic;
using DefaultNamespace.Enemies;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DefaultNamespace
{
    public class EnemiesTest : MonoBehaviour
    {
        [SerializeField] private SpawningEnemiesStats _spawningEnemiesStats;

        [SerializeField] private Transform _topRightSpawnPosition;
        [SerializeField] private Transform _bottomLeftSpawnPositon;
        [SerializeField] private int _spawnCount;

        private EnemiesSpawner _enemiesSpawner;

        private void Awake()
        {
            _enemiesSpawner = new();

            var allEnemyStats = _spawningEnemiesStats.GetAllSpawningEnemiesStats();
            foreach (var enemyTypeStats in allEnemyStats)
            {
                SpawnEnemies(_spawnCount, enemyTypeStats);
            }
        }

        private void SpawnEnemies(int count, List<EnemyStats> enemiesStats)
        {
            for (int i = 0; i < count; i++)
            {
                var enemyStats = enemiesStats[Random.Range(0, enemiesStats.Count)];

                var spawnPosition = GetPositionBetweenPoint(_topRightSpawnPosition.position, _bottomLeftSpawnPositon.position);
                var enemy = _enemiesSpawner.Spawn(enemyStats, spawnPosition);
            }
        }

        private Vector3 GetPositionBetweenPoint(Vector3 topRightPoint, Vector3 bottomLeftPoint)
        {
            var xPosition = Random.Range(bottomLeftPoint.x, topRightPoint.x);
            var yPosition = Random.Range(bottomLeftPoint.y, topRightPoint.y);
            var zPosition = Random.Range(bottomLeftPoint.z, topRightPoint.z);

            return new Vector3(xPosition, yPosition, zPosition);
        }
    }
}