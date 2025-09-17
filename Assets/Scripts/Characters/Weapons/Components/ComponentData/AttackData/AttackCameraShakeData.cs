using System;
using Scenes.Camera;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.AttackData
{
    [Serializable]
    public class AttackCameraShakeData:WeaponAttackBaseData
    {
        [Header("启动震动")] [Tooltip("攻击开始时（Enter）的瞬间震动")]
        public CameraShake OnEnterShake;

        [Header("命中震动")] 
        [Tooltip("是否开启命中敌人的时候震动")]public bool EnableHitShake = false;
        [Tooltip("攻击命中目标时的震动")]
        public CameraShake OnHitShake;
        
        [Header("蓄力震动")]
        [Tooltip("是否启用蓄力过程中的持续震动")]
        public bool EnableChargeShake = false;
    
        [Tooltip("蓄力震动的基础强度（速度）")]
        public Vector3 ChargeBaseVelocity = new Vector3(0.1f, 0.1f, 0.1f);
    
        [Tooltip("蓄力震动强度随蓄力时间（0到1）变化的曲线")]
        public AnimationCurve ChargeIntensityCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
        [Tooltip("蓄力震动的频率（秒/次），值越小越频繁")]
        public float ChargeShakeInterval = 0.1f;
    }
}