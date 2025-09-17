using System;
using System.Collections.Generic;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using UI.PlayerWeapon;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class WeaponActionUIShakeData : WeaponComponentData<WeaponActionUIShakeBaseData>
    {
        [Header("蓄力设定")]
        [Tooltip("蓄力是否会造成震动")]
        public bool IsVibration;
        [Tooltip("震动模式")]
        public ShakeMode VibrationMode;
        [Tooltip("震动曲线")]
        public AnimationCurve VibrationCurve;
        [Tooltip("震动最大值")]
        public float VibrationMax;
        [Tooltip("震动的持续时间")]
        public float VibrationDuration;
        
        public override Type ComponentDependencyType => typeof(WeaponActionUIShake);
        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            List<Type> list = new List<Type>();
            if (IsVibration)
            {
                list.Add(typeof(WeaponChargeData));
            }

            return list;
        }
    }
}
