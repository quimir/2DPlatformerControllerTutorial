using System.Linq;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using Scenes.Camera;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class WeaponCameraShakeComponent : WeaponComponent<WeaponAttackCameraShakeData>
    {
        private bool is_charging_ = false;
        private float charge_shake_timer_ = 0f;

        private WeaponChargeComponent charge_component_;

        protected override void Start()
        {
            base.Start();
            weapon_.OnHitReceived.Subscribe(HandleHit);
        }

        private bool HandleHit(HitResult obj)
        {
            if (!obj.Payload.EnableHitShake)
            {
                return true;
            }
            
            var shake_data = obj.Payload.damage_contexts[obj.AttackDataIndex].OnHitShake;
            weapon_data_.cameraShakeEventSo.ShakeEvent.Invoke(shake_data);

            return true;
        }

        protected override void HandleWeaponGenerated(WeaponBase obj)
        {
            if (obj!=weapon_)
            {
                return;
            }
            
            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            if (weapon_data_.BaseData.Any(n => n.EnableChargeShake))
            {
                charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
                charge_component_.OnHoldStart += HandleChargeStart;
                charge_component_.OnHoldFinish += HandleChargeFinish;
            }
        }

        private void Update()
        {
            if (!is_charging_) return;

            var shake_config = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if (!shake_config.EnableChargeShake) return;

            charge_shake_timer_ -= Time.deltaTime;

            if (charge_shake_timer_ <= 0)
            {
                charge_shake_timer_ = shake_config.ChargeShakeInterval;

                // 计算归一化的蓄力时间
                var max_charge_time = charge_component_.MaxChargeTime;
                var normalized_time = Mathf.Clamp01(charge_component_.CurrentHoldDuration / max_charge_time);

                // 根据曲线计算当前强度
                var intensity = shake_config.ChargeIntensityCurve.Evaluate(normalized_time);

                // 计算最终震动速度
                var current_velocity = shake_config.ChargeBaseVelocity * intensity;

                var camera_shake = new CameraShake(shake_config.OnEnterShake.Shape, shake_config.ChargeShakeInterval,
                    current_velocity);

                weapon_data_.cameraShakeEventSo.ShakeEvent.Invoke(camera_shake);
            }
        }

        protected override void HandleEnter()
        {
            base.HandleEnter();
            if (!weapon_data_.BaseData[weapon_.CurrentAttackCounter].EnableOnEnterShake)
            {
                return;
            }
            var shake_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].OnEnterShake;
            weapon_data_.cameraShakeEventSo.ShakeEvent.Invoke(shake_data);
        }

        private void HandleChargeFinish()
        {
            is_charging_ = false;
        }

        private void HandleChargeStart()
        {
            is_charging_ = true;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            
            weapon_.OnHitReceived.Unsubscribe(HandleHit);

            if (weapon_data_.BaseData.Any(n => n.EnableChargeShake)&&charge_component_)
            {
                charge_component_.OnHoldStart -= HandleChargeStart;
                charge_component_.OnHoldFinish -= HandleChargeFinish;
            }
        }
    }
}