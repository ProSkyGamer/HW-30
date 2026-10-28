using System;
using UnityEngine;

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public class DragonStats : EnemyStats<Dragon>
    {
        [field: SerializeField] public float RangedDamage { get; private set; }
        [field: SerializeField] public float FireDamagePerSecond { get; private set; }
    }
}