using System;
using System.Collections.Generic;
using Characters.Buff.EffectData;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.AttackData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class WeaponDamageData:WeaponComponentData<WeaponAttackDamage>
    {
        [SerializeField] [Range(0, 1f)] [Tooltip("暴击率")]
        private float critical_chance_;

        /// <summary>
        /// Represents the critical hit chance of a weapon. This value determines the probability of a weapon's attack being a critical hit.
        /// </summary>
        public float CriticalChance => critical_chance_;

        /// <summary>
        /// Represents the critical hit multiplier for a weapon. This value determines the factor by which damage is increased during a critical hit.
        /// </summary>
        [SerializeField] [Tooltip("暴击倍率")][Range(1f,float.MaxValue-1)] private float critical_multiplier_;
        public float CriticalMultiplier => critical_multiplier_;
        
        [Tooltip("伤害类型")]public EffectSourceType EffectSourceType = EffectSourceType.kDirectHit;
        
        public override Type ComponentDependencyType => typeof(WeaponDamage);
        public override List<Type> GetConditionalDependencies()
        {
            var list= base.GetConditionalDependencies();
            list.Add(typeof(WeaponActionHitBox));
            return list;
        }

        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            yield return typeof(WeaponActionHitBoxData);
        }
    }
}