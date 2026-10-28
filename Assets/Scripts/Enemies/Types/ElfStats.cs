using System;
using UnityEngine;
using Object = System.Object;

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public class ElfStats : EnemyStats<Elf>
    {
        [field: SerializeField] public float Mana { get; private set; }
        [field: SerializeField] public float MagicDamage { get; private set; }
    }
}