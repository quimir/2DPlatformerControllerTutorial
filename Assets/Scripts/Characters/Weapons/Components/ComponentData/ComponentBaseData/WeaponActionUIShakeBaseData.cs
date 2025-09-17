using System;
using UI.PlayerWeapon;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.ComponentBaseData
{
    [Serializable]
    public class WeaponActionUIShakeBaseData:WeaponComponentBaseData
    {
        [Header("震动Shake")]
        [Tooltip("震动模式")]
        public ShakeMode ShakeMode=ShakeMode.kInstant;
        [Tooltip("震动持续时间")]
        [Range(0f,1000000f)]public float Duration;
        
        [Tooltip("震动强度")]public float Strength;
    }
}