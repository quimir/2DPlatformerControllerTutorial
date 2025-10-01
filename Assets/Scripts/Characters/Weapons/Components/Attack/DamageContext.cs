using System;
using System.Collections.Generic;
using Audio.Data;
using Characters.Buff.BuffData;
using Scenes.Camera;
using UnityEngine;

namespace Characters.Weapons.Components.Attack
{
    public enum HitTriggerTiming
    {
        [Tooltip("是否在命中之后立即触发")] kOnHit,
        [Tooltip("在进行判断是否可以造成伤害之后再触发")] kOnDamageDealt
    }
    [Serializable]
    public struct DamageContext
    {
        [Tooltip("触发时机")] public HitTriggerTiming HitTriggerTiming;
        [Tooltip("基础伤害")]public float BaseDamage;

        [Tooltip("耐力衰减")] public float EnduranceDecline;
        
        [Tooltip("攻击冷却时间")] public float CooldownTime;
        
        [Tooltip("施加的Buff")] public List<BuffBaseData> BuffsToApply;
        
        [Header("视觉表现")]
        [Tooltip("命中时播放的音效")] public AudioClipData HitAudio;
        [Tooltip("暴击时播放的音效，如果为空则使用普通命中音效")]
        public AudioClipData CriticalHitAudio;
        [Tooltip("当武器未命中时的音效")]
        public AudioClipData HitInvincibleAudio;
        
        [Tooltip("攻击命中敌人时的相机震动强度")] public CameraShake OnHitShake;
    }
}
