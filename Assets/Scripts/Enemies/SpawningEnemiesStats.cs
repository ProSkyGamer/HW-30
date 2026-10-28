using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace.Enemies
{
    [Serializable]
    public class SpawningEnemiesStats
    {
        [SerializeField] private List<ElfStats> _elfStats;
        [SerializeField] private List<OrkStats> _orkStats;
        [SerializeField] private List<DragonStats> _dragonStats;

        public List<List<EnemyStats>> GetAllSpawningEnemiesStats()
        {
            var allSpawningEnemiesStats = new List<List<EnemyStats>>();
            
            allSpawningEnemiesStats.Add(new(_elfStats));
            allSpawningEnemiesStats.Add(new(_orkStats));
            allSpawningEnemiesStats.Add(new(_dragonStats));

            return allSpawningEnemiesStats;
        }
        
        
    }
}