using System;
using UnityEngine;

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public class OrkStats : EnemyStats<Ork>
    {
        [field: SerializeField] public float RangedAttack { get; private set; }
        [field: SerializeField] public float Range { get; private set; }
    }
}