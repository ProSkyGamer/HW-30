using System;

namespace DefaultNamespace.Enemies
{
    public class Ork : Enemy<OrkStats>
    {
        private float _rangedAttack;
        private float _range;

        protected override void InitializeInternal()
        {
            _rangedAttack = Stats.RangedAttack;
            _range = Stats.Range;
        }
    }
}