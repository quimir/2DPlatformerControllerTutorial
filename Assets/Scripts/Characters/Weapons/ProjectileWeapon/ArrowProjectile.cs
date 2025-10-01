using Characters.Weapons.ProjectileWeapon.Data;
using ExTools;
using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    public class ArrowProjectile : Projectile
    {
        private enum State
        {
            Flying,
            Stuck
        }

        private State current_state_;

        private ArrowProjectileData_SO arrow_data_;
        private float vertical_velocity_;
        private float stuck_timer_;
        private float distance_travelled_;
        private float pickup_delay_timer_;

        public override bool CanBePickedUp =>
            base.CanBePickedUp &&
            current_state_ == State.Stuck &&
            pickup_delay_timer_ >= config_data_.PickupDelay;

        protected override void OnLaunch()
        {
            arrow_data_ = projectile_config_data_ as ArrowProjectileData_SO;
            if (!arrow_data_)
            {
                Debug.LogError("ArrowProjectile received incorrect data type!", this);
                Deactivate();
                return;
            }
            
            current_state_ = State.Flying;
            stuck_timer_ = 0f;
            distance_travelled_ = 0f;
            pickup_delay_timer_ = 0f;

            vertical_velocity_ = arrow_data_.UseParabolicArc ? arrow_data_.InitialUpwardVelocity : 0f;
            rb_.linearVelocity = new Vector2(facing_direction_ * current_speed_, vertical_velocity_);
        }

        protected override void UpdateMovement(float fixedDeltaTime)
        {
            pickup_delay_timer_ += fixedDeltaTime;

            if (current_state_ == State.Flying)
            {
                // 垂直速度
                if (arrow_data_.UseParabolicArc)
                    vertical_velocity_ -= arrow_data_.Gravity * fixedDeltaTime;

                // 水平速度
                if (arrow_data_.Mode == ArrowFlightMode.Decelerating)
                    current_speed_ *= 1 - arrow_data_.DecelerationRate * fixedDeltaTime;

                rb_.linearVelocity = new Vector2(facing_direction_ * current_speed_, vertical_velocity_);

                // 距离检查
                if (arrow_data_.Mode == ArrowFlightMode.ConstantVelocity)
                {
                    distance_travelled_ += rb_.linearVelocity.magnitude * fixedDeltaTime;
                    if (distance_travelled_ >= arrow_data_.MaxDistance)
                    {
                        Deactivate();
                        return;
                    }
                }

                // 更新朝向
                UpdateRotationToVelocity();
            }
            else // Stuck State
            {
                stuck_timer_ += fixedDeltaTime;
                if (stuck_timer_ >= arrow_data_.StuckLifetime)
                    Deactivate();
            }
        }

        protected override void HandleCollision(Collider2D other)
        {
            if (current_state_ != State.Flying) return;

            bool should_deactivate = false;

            // 处理伤害
            if ((arrow_data_.DamageableLayers.value & (1 << other.gameObject.layer)) > 0)
            {
                ReportStandardHit(other);

                if (arrow_data_.CanStickToTargetLayer && arrow_data_.CanStick)
                    Stick(other.transform);
                else
                    should_deactivate = true;
            }

            // 处理粘滞到环境
            if (current_state_ == State.Flying && arrow_data_.CanStick &&
                (arrow_data_.StickableLayers.value & (1 << other.gameObject.layer)) > 0)
            {
                Stick(other.transform);
            }

            if (should_deactivate) Deactivate();
        }

        private void Stick(Transform parent)
        {
            current_state_ = State.Stuck;

            rb_.linearVelocity = Vector2.zero;

            damage_collider_.enabled = false;

            if (config_data_.CanBePickedUp)
            {
                pickup_collider_.enabled = true;
                pickup_collider_.isTrigger = true;
                pickup_collider_.gameObject.layer = config_data_.PickupLayer.LayerMaskToLayer();
            }

            transform.SetParent(parent, true);
        }

        private void UpdateRotationToVelocity()
        {
            if (rb_.linearVelocity.magnitude > 0.1f)
            {
                var angle = Mathf.Atan2(rb_.linearVelocity.y, rb_.linearVelocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }
}
