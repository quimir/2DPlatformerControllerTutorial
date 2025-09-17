using System;
using Characters.Buff.EffectData;
using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Weapons.Components.ComponentData.AttackData
{
    [Serializable]
    public class WeaponAttackDamage : WeaponAttackBaseData
    {
        [FormerlySerializedAs("damage_effect_")] [SerializeField] [Tooltip("击中目标触发的预制件效果")]
        public GameObject DamageEffect;

        [SerializeField] [Tooltip("造成的伤害")] private float amount_;
        public float Amount => amount_;

        [SerializeField] [Tooltip("耐力衰减")] private float endurance_decline_;
        public float EnduranceDecline => endurance_decline_;
        
        [SerializeField][Tooltip("攻击之后的冷却时间")] private float cooldown_;
        public float Cooldown => cooldown_;
    }
}