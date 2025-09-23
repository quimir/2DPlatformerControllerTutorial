using System;
using System.Collections;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Player;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using Characters.Weapons.ProjectileWeapon;
using Characters.Weapons.ProjectileWeapon.Data;
using ExTools;
using Manager;
using UnityEngine;
using AudioManager = Audio.AudioManager;

namespace Characters.Weapons.Components
{
    public class ProjectileWeaponComponent : WeaponComponent<ProjectileWeaponData>
    {
        private int current_ammo_;
        
        private WeaponChargeComponent charge_component_;
        public event Action<int, int> OnAmmoChanged; // UI 订阅这个
        public event Action OnEmptyFireAttempt;
        
        [SerializeField] private PlayerAmmoManager ammoManager;
        private AmmoType_SO myAmmoType; // 缓存自己的弹药类型

        private bool isFiringBurst = false;

        protected override void Awake()
        {
            base.Awake();
            ammoManager = transform.root.GetComponent<PlayerAmmoManager>();
        }

        protected override void HandleWeaponGenerated(WeaponBase obj)
        {
            if (obj != weapon_) return;

            if (weapon_data_.BaseData.EnableCharging)
            {
                charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
                if (!charge_component_)
                {
                    // 添加一个健壮性检查，以防万一
                    Debug.LogError(
                        "Projectile data requires charging, but WeaponChargeComponent is missing! Check WeaponGenerator setup.");
                    return;
                }

                if (charge_component_) charge_component_.OnHoldFinish += HandleChargeFireTrigger;
            }

            if (weapon_.UIData)
            {
                weapon_.UIData.OnOpenAmmDisplay?.Invoke();
                OnAmmoChanged -= HandleAmmoChanged;
                OnAmmoChanged += HandleAmmoChanged;
                OnEmptyFireAttempt -= HandleAmmoEmpty;
                OnEmptyFireAttempt += HandleAmmoEmpty;
            }

            current_ammo_ = weapon_data_.BaseData.AmmoCount;
            myAmmoType = weapon_data_.BaseData.AmmoTypeData;

            if (ammoManager)
            {
                ammoManager.RegisterAmmo(myAmmoType, weapon_data_.BaseData.AmmoCount);
                ammoManager.OnAmmoChanged += HandleAmmoManagerUpdate;
            }

            OnAmmoChanged?.Invoke(current_ammo_, weapon_data_.BaseData.AmmoCount);
        }

        private void HandleAmmoEmpty()
        {
            AudioManager.Instance.PlayAudio(weapon_data_.BaseData.NoAmmoSound, transform.position);
            weapon_.UIData.OnAmmoEmpty.Invoke();
        }

        private void HandleAmmoChanged(int arg1, int arg2)
        {
            weapon_.UIData.OnAmmoChange.Invoke(arg1, arg2);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (charge_component_) charge_component_.OnHoldFinish -= HandleChargeFireTrigger;

            if (weapon_.UIData)
            {
                weapon_.UIData.OnDisableAmmDisplay?.Invoke();
                OnEmptyFireAttempt -= HandleAmmoEmpty;
                OnAmmoChanged -= HandleAmmoChanged;
            }

            if (ammoManager != null) ammoManager.OnAmmoChanged -= HandleAmmoManagerUpdate;

            StopAllCoroutines();
            isFiringBurst = false;
        }

        private void HandleChargeFireTrigger()
        {
            if (!is_attack_active_) return;

            TriggerFire();
        }

        private void TriggerFire()
        {
            var chainFireCount = weapon_data_.BaseData.CanChainFire ? weapon_data_.BaseData.ChainFireCount : 1;
            if (weapon_data_.BaseData.AmmoCount == -1)
            {
                StartCoroutine(FireBurstCoroutine(chainFireCount));
                return;
            }

            // 1. 获取武器配置和当前弹药数
            var ammoType = myAmmoType;
            var currentAmmo = ammoManager.GetCurrentAmmo(ammoType);

            // 2. 如果连1发弹药都没有，则直接触发失败事件
            if (currentAmmo <= 0)
            {
                OnEmptyFireAttempt?.Invoke();
                return;
            }

            // 3. 决策要发射多少发子弹 (倾泻剩余弹药模式)
            //    取“设定的连发数”和“当前拥有的弹药数”中的较小值
            var shotsToFire = Mathf.Min(chainFireCount, currentAmmo);

            // 4. 向管理器请求消耗相应数量的弹药
            if (ammoManager.UseAmmo(ammoType, shotsToFire))
            {
                // 5. 如果消耗成功，则启动连发协程
                StartCoroutine(FireBurstCoroutine(shotsToFire));
            }
            else
            {
                // 理论上这一步不应该失败，因为我们已经检查过弹药数
                // 但作为保险，处理一下异常情况
                Debug.LogError("Ammo check passed, but UseAmmo failed. This should not happen.");
                OnEmptyFireAttempt?.Invoke();
            }
        }

        private IEnumerator FireBurstCoroutine(int shotCount)
        {
            if (isFiringBurst) yield break;

            isFiringBurst = true;

            var bonus_speed = 0f;
            if (weapon_data_.BaseData.EnableCharging && charge_component_)
            {
                var charge_time = charge_component_.CurrentHoldDuration;
                bonus_speed = Mathf.Min(charge_time * weapon_data_.BaseData.ChargeSpeedBonusPerSecond,
                    weapon_data_.BaseData.MaxChargeSpeedBonus);
            }

            var fire_point = transform.root;
            var delay = new WaitForSeconds(weapon_data_.BaseData.ChainFireDelay);

            for (var i = 0; i < shotCount; i++)
            {
                // 调用我们单一职责的创建方法
                CreateProjectile(bonus_speed, fire_point);

                // 如果不是最后一发，则等待一小段时间
                if (i < shotCount - 1) yield return delay;
            }

            // 连发结束后，解锁状态
            isFiringBurst = false;
        }

        private void HandleAmmoManagerUpdate(ScriptableObject changedAmmoType, int newAmount)
        {
            // 判断变更的弹药类型是否是自己关心的类型
            if (changedAmmoType == myAmmoType)
            {
                // 如果是，更新自己的状态缓存
                current_ammo_ = newAmount;
                // 然后触发自己的事件，通知UI
                OnAmmoChanged?.Invoke(current_ammo_, weapon_data_.BaseData.AmmoCount);
            }
        }

        private Quaternion ScatteringQuaternion(Transform fire_point)
        {
            // --- 开始计算扩散 ---
            var base_rotation = fire_point.rotation;
            var random_angle = UnityEngine.Random.Range(-weapon_data_.BaseData.SpreadAngle / 2f,
                weapon_data_.BaseData.SpreadAngle / 2f);
            var spread_rotation = Quaternion.AngleAxis(random_angle, Vector3.forward); // 2D中绕Z轴旋转
            var final_rotation = base_rotation * spread_rotation;
            // --- 扩散计算结束 ---

            return final_rotation;
        }

        private void CreateProjectile(float bonus_speed, Transform fire_point)
        {
            var final_rotation = ScatteringQuaternion(fire_point);
            
            Vector3 spawnPosition = fire_point.position;
            // 检查飞行物数据是否为炸弹数据，如果是，则应用其专属的发射偏移
            if (weapon_data_.BaseData.ProjectileData is BombData_SO bombData)
            {
                // 偏移量会根据角色朝向自动镜像
                float facingDirection = character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection;
                spawnPosition += new Vector3(bombData.LaunchOffset.x * facingDirection, bombData.LaunchOffset.y, 0);
            }
            else
            {
                // 保持原有逻辑，用于箭、子弹等
                spawnPosition += new Vector3(1 * character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection, 0, 0);
            }
            
            // 给予一点点偏移量防止误伤自己
            var projectile_instance =
                GameObjectInstanceManager.Instance.CreateGameObjectInstance(weapon_data_.BaseData.ProjectilePrefab,
                    spawnPosition, // 使用我们计算好的新位置
                    final_rotation);

            if (!projectile_instance)
            {
                Debug.Log("对象池生成错误");
                return;
            }

            if (projectile_instance.TryGetComponent<IProjectile>(out var projectile_script))
            {
                if (projectile_script is BombProjectile bomb)
                {
                    bomb.OnRearmed += HandleBomRearmed;

                    var projectile_base = (Projectile)projectile_script;
                    projectile_base.OnDeactivated += (proj) =>
                    {
                        if (proj is BombProjectile target_bomb)
                        {
                            target_bomb.OnRearmed -= HandleBomRearmed;
                        }
                    };
                }
                projectile_script.Launch(weapon_data_.BaseData, weapon_,
                    weapon_data_.BaseData.AmmoTypeData, weapon_data_.BaseData.EffectPayload, bonus_speed,
                    character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection,
                    weapon_data_.BaseData.ProjectilePrefab);
            }
            else
            {
                Debug.LogError($"预制件 {weapon_data_.BaseData.ProjectilePrefab.name} 上缺少 'Projectile.cs' 脚本!");
                // 将其返还，避免泄露
                GameObjectInstanceManager.Instance.ReturnGameObjectInstance(weapon_data_.BaseData.ProjectilePrefab,
                    projectile_instance);
                return;
            }
        }

        private void HandleBomRearmed(AmmoType_SO obj)
        {
            if (ammoManager && myAmmoType==obj)
            {
                ammoManager.AddAmmo(obj,1);
            }
        }
    }
}