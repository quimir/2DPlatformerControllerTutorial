using System;
using Characters.Buff.BuffData;
using Characters.Weapons.Core;
using Characters.Weapons.Core.WeaponInterface;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class WeaponChargeData:WeaponComponentData,IManagedDependency
    {
        [Tooltip("蓄力是否由数值驱动")] public bool ChargeByValue;
        [Tooltip("蓄力最大时间")] [Range(1f,1000f)]public float MaxChargeTime=1f;
        [Tooltip("蓄力最小时间")] [Range(1f,100f)]public float MinChargeTime=1f;
        
        [Header("状态表现")]
        [Tooltip("维持动作时在动画控制器中设置的Bool参数名")] public string HoldAnimationBoolName = "Hold";
    
        [Header("状态增益")]
        [Tooltip("在蓄力/维持状态期间为角色施加的Buff")] public BuffBaseData BuffToApplyOnCharge;
        
        [Header("蓄力会造成的冷却")]
        [Tooltip("蓄力造成冷却曲线")] public AnimationCurve CooldownCurve;
        [Tooltip("蓄力造成冷却的极限值")] public float CooldownMaxValue;
        public override Type ComponentDependencyType => typeof(WeaponChargeComponent);
    }
}