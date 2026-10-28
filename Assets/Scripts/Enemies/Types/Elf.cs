using System;

namespace DefaultNamespace.Enemies
{
    public class Elf : Enemy<ElfStats>
    {
        private float _mana;
        private float _magicDamage;

        protected override void InitializeInternal()
        {
            _mana = Stats.Mana;
            _magicDamage = Stats.MagicDamage;
        }
    }
}