using System;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class WeaponActionUIShake:WeaponComponent<WeaponActionUIShakeData>
    {
        private WeaponChargeComponent charge_component_;
        private bool is_charging_ = false;

        protected override void HandleWeaponGenerated(WeaponBase obj)
        {
            if (obj!=weapon_)
            {
                return;
            }
            
            if (weapon_data_.IsVibration)
            {
                charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
                charge_component_.OnHoldStart += HoldStart;
                charge_component_.OnHoldFinish += HoldFinish;
            }
        }

        private void HoldStart()
        {
            is_charging_ = true;
        }
        
        private void HoldFinish() => is_charging_ = false;

        private void Update()
        {
            if (!is_charging_ || weapon_data_ is not { IsVibration: true }) return;

            // 1. 蓄力比例
            float normalizedCharge = Mathf.Clamp01(charge_component_.CurrentHoldDuration / charge_component_.MaxChargeTime);

            // 2. 曲线映射
            float curveValue = weapon_data_.VibrationCurve.Evaluate(normalizedCharge);

            // 3. 最终强度
            float vibrationStrength = Mathf.Clamp01(curveValue) * weapon_data_.VibrationMax;

            // 4. 发送信号给 UI (duration 可以是一个常量)
            weapon_.SetUIShake(weapon_data_.VibrationMode,weapon_data_.VibrationDuration,vibrationStrength);
        }

        protected override void HandleExit()
        {
            base.HandleExit();

            if (weapon_data_.IsVibration)
            {
                return;
            }
            var weapon_config = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            weapon_.SetUIShake(weapon_config.ShakeMode,weapon_config.Duration,weapon_config.Strength);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (weapon_data_.IsVibration&&charge_component_)
            {
                charge_component_.OnHoldStart -= HoldStart;
                charge_component_.OnHoldFinish -= HoldFinish;
            }
        }
    }
}