using System;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Data;
using ExTools;
using Manager;
using UnityEngine;
using UnityEngine.Serialization;
using AudioManager = Audio.AudioManager;

namespace Characters.Weapons.ProjectileWeapon
{
    public enum ProjectileState
    {
        kFlying,
        kStuck
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        private float current_speed_;
        private float life_time_;
        private float distance_travelled_;
        private bool is_active_;

        #region 数据源

        protected ProjectileComponentData config_data_;
        protected ProjectileData_SO projectile_config_data_;
        private GameObject origin_prefab_;
        public GameObject Owner { get; private set; }
        public AmmoType_SO AmmoType { get; private set; }

        #endregion

        private Rigidbody2D rb_;

        private int facing_direction_;

        private float vertical_velocity_; // 新增：用于追踪垂直速度

        protected ProjectileState current_state_;
        private float stuck_timer_;

        [SerializeField] protected Collider2D damage_collider_;

        [SerializeField] public Collider2D PickupCollider;

        public event Action OnPickupObject;

        public bool CanBePickedUp =>
            config_data_.CanBePickedUp && current_state_ == ProjectileState.kStuck &&
            life_timer_since_launch_ >= pickup_delay;

        public int AmmoToReload => config_data_.AmmoToReload;

        private int origin_layer_;

        private float pickup_delay = 0.5f;
        private float life_timer_since_launch_;

        // OnAttackObject 事件现在传递击中的碰撞体，以便逻辑处理方知道击中了谁。
        public event Action<Collider2D> OnAttackObject;

        // OnDeactivated 事件，用于通知所有监听者此对象即将返回对象池，请解除引用。
        public event Action<Projectile> OnDeactivated;

        private void Awake()
        {
            rb_ = GetComponent<Rigidbody2D>();

            // 确保碰撞器被正确引用
            if (damage_collider_ == null || PickupCollider == null)
                Debug.LogError("Projectile prefab must have both Damage and Pickup colliders assigned!", this);

            origin_layer_ = PickupCollider.gameObject.layer;
        }

        private void Start()
        {
            rb_.bodyType = RigidbodyType2D.Kinematic;
        }

        public virtual void Launch(ProjectileComponentData data, GameObject owner, AmmoType_SO ammoType,
            float initialBonusSpeed, int facing_direction,
            GameObject originalPrefab)
        {
            config_data_ = data;
            origin_prefab_ = originalPrefab;
            facing_direction_ = facing_direction;
            this.Owner = owner;
            this.AmmoType = ammoType;
            projectile_config_data_ = config_data_.ProjectileData;

            // 重置状态
            life_time_ = 0f;
            distance_travelled_ = 0f;
            current_speed_ = config_data_.InitialSpeed + initialBonusSpeed;
            is_active_ = true;

            if (projectile_config_data_.UseParabolicArc)
                vertical_velocity_ = projectile_config_data_.InitialUpwardVelocity;
            else
                vertical_velocity_ = 0f;

            // 初始化状态
            current_state_ = ProjectileState.kFlying;
            stuck_timer_ = 0f;

            // 启用物理模拟和伤害判定
            rb_.bodyType = RigidbodyType2D.Kinematic;
            rb_.simulated = true;
            damage_collider_.enabled = true;
            // 回收碰撞器在飞行时禁用
            PickupCollider.enabled = false;

            pickup_delay = config_data_.PickupDelay;

            rb_.linearVelocity = new Vector2(facing_direction * current_speed_, vertical_velocity_);
        }

        protected virtual void FixedUpdate()
        {
            if (!is_active_) return;

            life_timer_since_launch_ += Time.fixedDeltaTime;

            if (current_state_ == ProjectileState.kFlying)
                UpdateFlyingState();
            else
                UpdateStuckState();
        }

        private void UpdateStuckState()
        {
            stuck_timer_ += Time.fixedDeltaTime;
            if (stuck_timer_ >= projectile_config_data_.StuckLifetime) Deactivate();
        }

        private void UpdateFlyingState()
        {
            if (projectile_config_data_.UseParabolicArc)
                // 垂直速度持续受到重力影响而减少
                vertical_velocity_ -= projectile_config_data_.Gravity * Time.fixedDeltaTime;

            // 更新水平速度
            switch (projectile_config_data_.Mode)
            {
                case FlightMode.Decelerating:
                    current_speed_ *= 1 - projectile_config_data_.DecelerationRate * Time.fixedDeltaTime;
                    break;
            }

            rb_.linearVelocity = new Vector2(facing_direction_ * current_speed_, vertical_velocity_);

            // --- 生命周期的检查保持不变 ---
            life_time_ += Time.fixedDeltaTime;
            if (life_time_ >= projectile_config_data_.MaxLifetime)
            {
                Deactivate();
                return;
            }

            if (projectile_config_data_.Mode == FlightMode.ConstantVelocity)
            {
                distance_travelled_ += rb_.linearVelocity.magnitude * Time.fixedDeltaTime;
                if (distance_travelled_ >= projectile_config_data_.MaxDistance)
                {
                    Deactivate();
                    return;
                }
            }

            // 调整朝向
            if (rb_.linearVelocity.magnitude > 0.1f)
            {
                var angle = Mathf.Atan2(rb_.linearVelocity.y, rb_.linearVelocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (current_state_ != ProjectileState.kFlying || !is_active_) return;

            var should_deactivate = false;

            if ((projectile_config_data_.DamageableLayers.value & (1 << other.gameObject.layer)) > 0)
            {
                OnAttackObject?.Invoke(other);

                if (projectile_config_data_.CanStickToTargetLayer && projectile_config_data_.CanStick)
                    Stick(other.transform);
                else
                    should_deactivate = true;
            }

            if (projectile_config_data_.CanStick &&
                (projectile_config_data_.StickableLayers.value & (1 << other.gameObject.layer)) > 0)
                Stick(other.transform);

            if (should_deactivate) Deactivate();
        }

        protected virtual void Stick(Transform parent)
        {
            // --- 切换到粘滞状态 ---
            current_state_ = ProjectileState.kStuck;

            // 1. 停止所有物理活动
            rb_.linearVelocity = Vector2.zero;

            // 2. 禁用伤害碰撞器
            damage_collider_.enabled = false;

            // 3. 启用回收碰撞器 (如果允许回收)
            if (config_data_.CanBePickedUp)
            {
                PickupCollider.enabled = true;
                PickupCollider.isTrigger = true;
                PickupCollider.gameObject.layer = config_data_.PickupLayer.LayerMaskToLayer();
            }

            // 4. 将自己变成被击中物体的子对象，实现跟随移动
            transform.SetParent(parent, true); // true表示保持世界坐标
        }

        public void OnPickup()
        {
            if (CanBePickedUp)
            {
                OnPickupObject?.Invoke();
                AudioManager.Instance.PlayAudio(config_data_.ReloadSound, transform.position);
                Deactivate();
            }
        }

        private void Deactivate()
        {
            if (!is_active_) return;

            // 通知所有外部监听者，此对象即将被回收
            OnDeactivated?.Invoke(this);

            OnAttackObject = null;
            OnDeactivated = null;
            OnPickupObject = null;

            is_active_ = false;
            rb_.linearVelocity = Vector2.zero;

            if (config_data_.CanBePickedUp) PickupCollider.gameObject.layer = origin_layer_;
            // 归还对象池前，解除父子关系，否则会污染对象池
            transform.SetParent(null);

            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            if (GameObjectInstanceManager.IsInitialized && origin_prefab_)
                GameObjectInstanceManager.Instance.ReturnGameObjectInstance(origin_prefab_, gameObject);
            else
                Destroy(gameObject);
        }
    }
}