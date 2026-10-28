using System;
using UnityEngine;

namespace DefaultNamespace.Enemies
{
    public abstract class Enemy : MonoBehaviour
    {
        public abstract void Initialize(EnemyStats enemyStats);
    }

    public abstract class Enemy<TStats> : Enemy where TStats : EnemyStats
    {
        protected TStats Stats;

        private float _health;

        public override void Initialize(EnemyStats enemyStats)
        {
            Stats = (TStats)enemyStats;

            _health = enemyStats.Health;

            InitializeInternal();
        }

        protected abstract void InitializeInternal();
    }
}