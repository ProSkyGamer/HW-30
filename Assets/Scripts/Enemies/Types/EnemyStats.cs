using System;
using UnityEngine;

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public abstract class EnemyStats
    {
        public abstract Enemy Prefab { get; }

        [field: SerializeField] public float Health;
    }

    [Serializable]
    public abstract class EnemyStats<TEnemy> : EnemyStats where TEnemy : Enemy
    {
        [SerializeField] private TEnemy _prefab;
        public override Enemy Prefab => _prefab;
    }
}