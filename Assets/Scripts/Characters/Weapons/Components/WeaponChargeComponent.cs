// WeaponChargeComponent.cs

using System;
using Characters.Buff.BuffData;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.ComponentData;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class WeaponChargeComponent : WeaponComponent<WeaponChargeData>
    {
        private bool is_holding_ = false;
        private float hold_duration_ = 0;

        public float CurrentHoldDuration => hold_duration_;
        public bool IsHolding => is_holding_;

        public event Action OnHoldStart;
        public event Action OnHoldFinish;

        private PlayerWeapon player_weapon_;
        private CharacterBuffHandler buff_handler_;

        private ulong buff_info_id_;

        public float MaxChargeTime { get; private set; }

        #region 计算冷却时间参数

        private float curve_min_;
        private float curve_max_;

        #endregion

        protected override void Start()
        {
            base.Start();

            if (!weapon_data_.ChargeByValue)
            {
                player_weapon_ = weapon_ as PlayerWeapon;
                if (player_weapon_ != null) player_weapon_.OnCurrentInputChanged += HandleCurrentInputChange;
            }

            MaxChargeTime = weapon_data_.MaxChargeTime;
            // 缓存Buff处理器，提高性能
            buff_handler_ = character_core_?.GetCharacterComponent<CharacterBuffHandler>();

            CacheCurveBounds();
        }

        private void Update()
        {
            if (is_holding_) hold_duration_ += Time.deltaTime;
        }

        private void HandleCurrentInputChange(bool is_pressed)
        {
            if (is_pressed) StartHold();
            else StopHold();
        }

        public void StartHold()
        {
            if (is_holding_) return;

            is_holding_ = true;
            hold_duration_ = 0f;

            // 1. 播放动画
            SetHoldAnimation(true);

            // 2. 应用Buff
            ApplyChargeBuff();

            // 3. 触发事件
            OnHoldStart?.Invoke();
        }

        public void StopHold()
        {
            if (!is_holding_) return;

            is_holding_ = false;

            // 1. 停止动画
            SetHoldAnimation(false);

            // 2. 移除Buff
            RemoveChargeBuff();
            
            float cooldown = GetCooldownByCharge();
            
            weapon_.ApplyExistingCooldown(cooldown);

            // 3. 触发事件
            OnHoldFinish?.Invoke();
        }

        private void SetHoldAnimation(bool value)
        {
            if (player_weapon_ && !string.IsNullOrEmpty(weapon_data_.HoldAnimationBoolName))
                player_weapon_.PlayBoolAnimation(weapon_data_.HoldAnimationBoolName, value);
        }

        private void ApplyChargeBuff()
        {
            if (weapon_data_.BuffToApplyOnCharge && buff_handler_)
            {
                var buff_info = new BuffInfo(weapon_data_.BuffToApplyOnCharge, character_core_, character_core_);
                buff_info_id_ = buff_info.InstanceId;
                buff_handler_.AddBuff(buff_info);
            }
        }

        private void RemoveChargeBuff()
        {
            if (weapon_data_.BuffToApplyOnCharge && buff_handler_)
                // 保证移除的是同一个Buff而非其他作用于其他的Buff
                buff_handler_.RemoveBuff(buff_info_id_);
        }
        
        public float GetCooldownByCharge()
        {
            // 0–1 的蓄力比例
            var normalizedCharge = Mathf.Clamp01(hold_duration_ / weapon_data_.MaxChargeTime);

            // 评估曲线
            var curveValue = weapon_data_.CooldownCurve.Evaluate(normalizedCharge);

            // 映射到 0–1
            var normalizedValue = Mathf.InverseLerp(curve_min_, curve_max_, curveValue);

            // 避免为 0
            normalizedValue = Mathf.Clamp(normalizedValue, 0.01f, 1f);

            // 返回冷却时间
            return normalizedValue * weapon_data_.CooldownMaxValue;
        }

        private void CacheCurveBounds()
        {
            curve_min_ = float.MaxValue;
            curve_max_ = float.MinValue;

            foreach (var key in weapon_data_.CooldownCurve.keys)
            {
                curve_min_ = Mathf.Min(curve_min_, key.value);
                curve_max_ = Mathf.Max(curve_max_, key.value);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (player_weapon_) player_weapon_.OnCurrentInputChanged -= HandleCurrentInputChange;
            // 安全措施：确保在组件禁用时移除Buff
            if (is_holding_) RemoveChargeBuff();
        }
    }
}