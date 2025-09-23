using Characters.Core;

namespace Characters.Buff.EffectData
{
    public class DamageEffectContext : EffectContext
    {
        public float DamageAmount;
        public float CritChance;
        public bool IsCrit;

        public DamageEffectContext(CharacterCore source, CharacterCore target, float damage, float critChance,bool is_critical,EffectSourceType sourceType = EffectSourceType.kDirectHit) 
            : base(source, target,sourceType)
        {
            DamageAmount = damage;
            CritChance = critChance;
            IsCrit = is_critical;
        }
    }
}