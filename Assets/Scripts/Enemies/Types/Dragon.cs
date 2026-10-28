using System;

namespace DefaultNamespace.Enemies
{
    public class Dragon : Enemy<DragonStats>
    {
        private float _rangedDamage;
        private float _fireDamagePerSecond;

        protected override void InitializeInternal()
        {
            _rangedDamage = Stats.RangedDamage;
            _fireDamagePerSecond = Stats.FireDamagePerSecond;
        }
    }
}