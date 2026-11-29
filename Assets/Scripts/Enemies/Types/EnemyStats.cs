#region

using System;
using UnityEngine;

#endregion

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public abstract class EnemyStats
    {
        public abstract Enemy Prefab { get; }

        [SerializeField] private float _health;

        public float Health => _health;
    }

    [Serializable]
    public abstract class EnemyStats<TEnemy> : EnemyStats where TEnemy : Enemy
    {
        [SerializeField] private TEnemy _prefab;
        public override Enemy Prefab => _prefab;
    }
}