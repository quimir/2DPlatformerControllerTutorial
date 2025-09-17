using System;
using System.Collections;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Player;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.ProjectileWeapon;
using ExTools;
using Manager;
using UnityEngine;
using AudioManager = Audio.AudioManager;

namespace Characters.Weapons.Components
{
    public class ProjectileWeaponComponent : WeaponComponent<ProjectileWeaponData>
    {
        // 这个字段现在只作为组件内部状态的缓存，真实数据源是AmmoManager
        private int current_ammo_;
    
        // --- 不需要修改的字段 ---
        private WeaponChargeComponent charge_component_;
        public event Action<CharacterCore> OnProjectileHit;
        public event Action<int, int> OnAmmoChanged; // UI 订阅这个
        public event Action OnEmptyFireAttempt;
    
        // --- 引用数据中心 ---
        [SerializeField]private PlayerAmmoManager ammoManager;
        private AmmoType_SO myAmmoType; // 缓存自己的弹药类型
        
        private bool isFiringBurst = false;

        protected override void Awake()
        {
            base.Awake();
            ammoManager=transform.root.GetComponent<PlayerAmmoManager>();
        }

        protected override void Start()
        {
            base.Start();
            current_ammo_ = weapon_data_.BaseData.AmmoCount;
            myAmmoType = weapon_data_.BaseData.AmmoTypeData;

            if (weapon_data_.BaseData.EnableCharging)
            {
                charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
                if (charge_component_ == null)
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
                OnAmmoChanged += HandleAmmoChanged;
                OnEmptyFireAttempt += HandleAmmoEmpty;
            }

            OnAmmoChanged?.Invoke(current_ammo_, weapon_data_.BaseData.AmmoCount);
            
            ammoManager.RegisterAmmo(myAmmoType,weapon_data_.BaseData.AmmoCount);
            ammoManager.OnAmmoChanged += HandleAmmoManagerUpdate;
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
            
            if (ammoManager != null)
            {
                ammoManager.OnAmmoChanged -= HandleAmmoManagerUpdate;
            }
            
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
            // 如果是无限弹药，直接走连发逻辑
            if (weapon_data_.BaseData.AmmoCount == -1)
            {
                StartCoroutine(FireBurstCoroutine(weapon_data_.BaseData.ChainFireCount));
                return;
            }

            // --- 有限弹药的决策逻辑 ---

            // 1. 获取武器配置和当前弹药数
            var ammoType = myAmmoType;
            var chainFireCount = weapon_data_.BaseData.CanChainFire ? weapon_data_.BaseData.ChainFireCount : 1;
            int currentAmmo = ammoManager.GetCurrentAmmo(ammoType);

            // 2. 如果连1发弹药都没有，则直接触发失败事件
            if (currentAmmo <= 0)
            {
                OnEmptyFireAttempt?.Invoke();
                return;
            }

            // 3. 决策要发射多少发子弹 (倾泻剩余弹药模式)
            //    取“设定的连发数”和“当前拥有的弹药数”中的较小值
            int shotsToFire = Mathf.Min(chainFireCount, currentAmmo);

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
            if (isFiringBurst)
            {
                yield break;
            }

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

            for (int i = 0; i < shotCount; i++)
            {
                // 调用我们单一职责的创建方法
                CreateProjectile(bonus_speed, fire_point);

                // 如果不是最后一发，则等待一小段时间
                if (i < shotCount - 1)
                {
                    yield return delay;
                }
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
            // 给予一点点偏移量防止误伤自己
            var projectile_instance =
                GameObjectInstanceManager.Instance.CreateGameObjectInstance(weapon_data_.BaseData.ProjectilePrefab,
                    fire_point.position +
                    new Vector3(1 * character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection, 0, 0),
                    final_rotation);

            if (!projectile_instance)
            {
                Debug.Log("对象池生成错误");
                return;
            }

            if (projectile_instance.TryGetComponent<Projectile>(out var projectile_script))
            {
                Action<Collider2D> hit_handler = null;

                hit_handler = (target_collider) =>
                {
                    if (target_collider.TryGetComponent<CharacterHitbox>(out var hitbox))
                        OnProjectileHit?.Invoke(hitbox.CharacterCore);
                };

                projectile_script.OnAttackObject += hit_handler;
                Action<Projectile> deactivate_handler = null;
                deactivate_handler = (proj) =>
                {
                    proj.OnAttackObject -= hit_handler;
                    proj.OnDeactivated -= deactivate_handler;
                };

                projectile_script.OnDeactivated += deactivate_handler;
                projectile_script.Launch(weapon_data_.BaseData, character_core_.RootGameObject.gameObject,
                    weapon_data_.BaseData.AmmoTypeData, bonus_speed,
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
    }
}