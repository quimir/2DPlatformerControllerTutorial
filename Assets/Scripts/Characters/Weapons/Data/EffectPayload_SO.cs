using System.Collections.Generic;
using Audio.Data;
using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using UnityEngine;

namespace Characters.Weapons.Data
{
    [CreateAssetMenu(fileName = "NewEffectPayload", menuName = "Characters/Weapon Data/EffectPayload", order = 0)]
    public class EffectPayload_SO : ScriptableObject
    {
        [Header("核心伤害逻辑")] [Tooltip("造成类型")] public EffectSourceType SourceType = EffectSourceType.kDirectHit;
        
        public List<DamageContext> damage_contexts;
        
        [Tooltip("是否开启音效")] public bool EnableAudio;
        [Tooltip("是否开启命中敌人的时候进行相机震动")] public bool EnableHitShake;
        
        [Tooltip("暴击率")] [Range(0.1f,1f)]
        public float CriticalChance;
        
        [Tooltip("暴击倍率")]
        [Range(1f,float.MaxValue-1)]
        public float CriticalMultiplier;
        
        [Header("表现层效果")]
        [Tooltip("命中时在目标位置生成的特效")]
        public GameObject HitEffectPrefab;
    }
}
