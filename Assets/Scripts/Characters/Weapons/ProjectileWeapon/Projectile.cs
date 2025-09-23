using System;
using Characters.Core;
using Characters.Interfaces;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Core;
using Characters.Weapons.Core.WeaponInterface;
using Characters.Weapons.Data;
using Characters.Weapons.ProjectileWeapon.Data;
using ExTools;
using Manager;
using UnityEngine;
using AudioManager = Audio.AudioManager;
using Random = UnityEngine.Random;

namespace Characters.Weapons.ProjectileWeapon
{
    /// <summary>
    /// Represents the base class for projectile behavior within the game, providing fundamental
    /// movement, collision handling, and lifecycle management functionality to be extended by specific projectile types.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public abstract class Projectile : MonoBehaviour, IProjectile,IDeflectable
    {
        protected Rigidbody2D rb_;
        protected ProjectileComponentData config_data_;
        protected BaseProjectileData_SO projectile_config_data_;
        protected WeaponBase owner_weapon_base_;
        protected EffectPayload_SO effect_payload_;
        protected int facing_direction_;
        protected float current_speed_;
        protected bool is_active_;

        // 私有成员变量，管理生命周期
        private float life_timer_since_launch_;
        private GameObject origin_prefab_;
        private int origin_layer_;

        public GameObject Owner { get; private set; }
        public AmmoType_SO AmmoType { get; private set; }
        public event Action<Collider2D> OnAttackObject;
        public event Action<Projectile> OnDeactivated;
        public event Action OnPickupObject;

        [SerializeField] [Tooltip("造成伤害的Collider")]
        protected Collider2D damage_collider_;

        [SerializeField] [Tooltip("用于回收的Collider")]
        protected Collider2D pickup_collider_;

        public virtual bool CanBePickedUp => config_data_.CanBePickedUp;
        public int AmmoToReload => config_data_.AmmoToReload;

        #region Unity生命周期 & 核心逻辑

        protected virtual void Awake()
        {
            rb_ = GetComponent<Rigidbody2D>();
            if (pickup_collider_) origin_layer_ = pickup_collider_.gameObject.layer;
        }

        protected virtual void Start()
        {
            rb_.bodyType = RigidbodyType2D.Kinematic;
        }

        protected virtual void FixedUpdate()
        {
            if (!is_active_) return;

            life_timer_since_launch_ += Time.fixedDeltaTime;
            if (life_timer_since_launch_ >= projectile_config_data_.MaxLifetime)
            {
                Deactivate();
                return;
            }

            UpdateMovement(Time.fixedDeltaTime);
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (!is_active_ || !owner_weapon_base_) return;

            // 模板方法：将具体的碰撞处理委托给子类
            HandleCollision(other);
        }

        #endregion

        #region 抽象方法 (子类必须实现)

        /// <summary>
        /// 更新飞行物的移动逻辑，每物理帧调用。
        /// </summary>
        /// <param name="fixedDeltaTime">物理帧的时间间隔</param>
        protected abstract void UpdateMovement(float fixedDeltaTime);

        /// <summary>
        /// 处理碰撞逻辑。
        /// </summary>
        /// <param name="other">碰到的碰撞体</param>
        protected abstract void HandleCollision(Collider2D other);

        /// <summary>
        /// 子类初始化的扩展点，在Launch方法中被调用。
        /// </summary>
        protected abstract void OnLaunch();

        #endregion

        #region 公共接口实现

        public virtual void Launch(ProjectileComponentData data, WeaponBase owner_weapon_base, AmmoType_SO ammoType,
            EffectPayload_SO effectPayload,
            float initialBonusSpeed, int facing_direction,
            GameObject originalPrefab)
        {
            config_data_ = data;
            projectile_config_data_ = config_data_.ProjectileData;
            owner_weapon_base_ = owner_weapon_base;
            Owner = owner_weapon_base.transform.root.gameObject;
            AmmoType = ammoType;
            effect_payload_ = effectPayload;
            facing_direction_ = facing_direction;
            origin_prefab_ = originalPrefab;

            current_speed_ = config_data_.InitialSpeed + initialBonusSpeed;
            life_timer_since_launch_ = 0f;
            is_active_ = true;

            rb_.bodyType = RigidbodyType2D.Kinematic;
            rb_.simulated = true;
            damage_collider_.enabled = true;
            if (pickup_collider_) pickup_collider_.enabled = false;

            OnLaunch();
        }

        public void OnPickup()
        {
            if (CanBePickedUp)
            {
                OnPickupObject?.Invoke();
                AudioManager.Instance.PlayAudio(AmmoType.ReloadAudio, transform.position);
                Deactivate();
            }
        }

        #endregion

        #region 核心辅助方法

        /// <summary>
        /// Reports a standard hit when the projectile collides with a target.
        /// </summary>
        /// <param name="target_collider">The collider of the target that the projectile has hit.</param>
        /// <param name="impact_data_index">The index of the impact data to be used (default is 0).</param>
        protected void ReportStandardHit(Collider2D target_collider, int impact_data_index = 0)
        {
            if (target_collider.TryGetComponent<CharacterHitbox>(out var hitbox))
            {
                var target_core = hitbox.CharacterCore;
                var is_crit = false;
                var is_hit = false;

                if (effect_payload_) is_crit = Random.value <= effect_payload_.CriticalChance;

                if (target_core.TryGetCharacterComponent<IDamageable>(out var damageable))
                    is_hit = !damageable.IsInvincible;

                var hit_result = new HitResult(owner_weapon_base_, effect_payload_,
                    owner_weapon_base_.CoreGameObject.GetComponent<CharacterCore>(), target_core,
                    target_collider.ClosestPoint(transform.position), target_collider.gameObject, gameObject, is_crit,
                    is_hit,
                    impact_data_index);

                owner_weapon_base_.InitiateHit(hit_result);
                OnAttackObject?.Invoke(target_collider);
            }
        }

        /// <summary>
        /// 重置所有的信息，并且将其返回到对象池当中
        /// </summary>
        protected void Deactivate()
        {
            if (!is_active_) return;

            is_active_ = false;

            OnDeactivated?.Invoke(this);

            OnAttackObject = null;
            OnDeactivated = null;
            OnPickupObject = null;

            if (rb_.bodyType != RigidbodyType2D.Static)
            {
                rb_.linearVelocity = Vector2.zero;
                rb_.angularVelocity = 0f;
            }

            if (config_data_.CanBePickedUp && pickup_collider_)
                pickup_collider_.gameObject.layer = origin_layer_;

            transform.SetParent(null);
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            // 归还池化对象
            if (GameObjectInstanceManager.IsInitialized && origin_prefab_)
                GameObjectInstanceManager.Instance.ReturnGameObjectInstance(origin_prefab_, gameObject);
            else
                Destroy(gameObject);
        }

        #endregion

        #region 动画事件相关

        public virtual void OnAnimationFinished()
        {
            Deactivate();
        }

        #endregion

        public virtual void OnBlocked(GameObject blocker)
        {
            Deactivate();
        }

        public virtual void OnParried(GameObject parrier)
        {
            facing_direction_ *= -1;
            Owner = parrier;
            owner_weapon_base_ = null;
            current_speed_ *= 1.5f;
        }
    }
}