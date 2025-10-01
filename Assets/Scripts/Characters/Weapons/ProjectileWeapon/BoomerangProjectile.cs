using System.Collections.Generic;
using Characters.Weapons.ProjectileWeapon.Data;
using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    public class BoomerangProjectile : Projectile
    {
        private enum BoomerangState
        {
            Outward,
            Returning
        }

        private BoomerangState currentState;
        private BoomerangData_SO boomerangData;

        private float outwardTimer;

        [SerializeField] [Tooltip("旋转的子节点，建议将旋转对象专门变为一个子节点，因为父对象需要控制朝向问题，当父对象返回的时候需要控制向玩家的朝向，父对象是无法进行旋转的")]
        private Transform visual_transform_; // 用于处理自转的子对象

        // 用于防止重复攻击同一个目标
        private readonly HashSet<Collider2D> hitTargets = new();

        private Vector2 hitboxSize;

        private Vector2 path_start_point_, pathControlPoint, pathEndPoint;

        public override bool CanBePickedUp => base.CanBePickedUp && pickup_delay_timer_ >= config_data_.PickupDelay;

        private float pickup_delay_timer_;

        protected override void Awake()
        {
            base.Awake();
            // 假设视觉模型是第一个子对象，这样可以独立于父对象的飞行朝向进行旋转
            visual_transform_ = transform.childCount > 0 ? transform.GetChild(0) : transform; // 如果没有子对象，就旋转自身

            // 缓存碰撞盒尺寸用于BoxCast
            if (damage_collider_ is BoxCollider2D box)
                hitboxSize = box.size;
            else if (damage_collider_ is CapsuleCollider2D capsule)
                hitboxSize = capsule.size;
            else // Fallback for circle collider
                hitboxSize = new Vector2(damage_collider_.bounds.size.x, damage_collider_.bounds.size.y);
        }

        protected override void OnLaunch()
        {
            boomerangData = projectile_config_data_ as BoomerangData_SO;
            if (!boomerangData)
            {
                Debug.LogError("BoomerangProjectile received incorrect data type!", this);
                Deactivate();
                return;
            }

            // 初始化回旋镖状态
            currentState = BoomerangState.Outward;
            outwardTimer = 0f;
            hitTargets.Clear(); // 清空上次飞行的命中记录

            if (boomerangData.PathType == BoomerangPathType.BezierCurve)
                InitializeBezierPath();
            else
                rb_.linearVelocity = new Vector2(facing_direction_ * current_speed_, 0);
            pickup_delay_timer_ = 0f;
        }

        private void InitializeBezierPath()
        {
            path_start_point_ = transform.position;
            // 预估终点为玩家在飞行时间后的大致位置（这里简化为当前位置）
            // 更复杂的可以预测玩家移动
            pathEndPoint = Owner.transform.position;

            // 计算控制点
            var midPoint = (path_start_point_ + pathEndPoint) / 2;
            var perpendicular = Vector2.Perpendicular(pathEndPoint - path_start_point_).normalized;
            pathControlPoint = midPoint + (Vector2)transform.TransformDirection(boomerangData.CurveControlPointOffset);
        }

        private void ApplyVisualRotation()
        {
            // 如果基础旋转速度为0，则不进行任何旋转
            if (boomerangData.RotationSpeed <= 0f) return;

            var speedForRotation = boomerangData.RotationSpeed;

            // 如果启用了曲线控制
            if (boomerangData.UseRotationCurve)
            {
                // 获取当前线速度大小
                var currentVelocityMagnitude = rb_.linearVelocity.magnitude;
                // 将当前速度归一化到 0-1 的范围，作为曲线的输入 (横坐标 t)
                var curveTime = Mathf.Clamp01(currentVelocityMagnitude / boomerangData.MaxSpeedForCurve);
                // 从曲线获取当前速度下，旋转速度的乘数
                var speedMultiplier = boomerangData.RotationSpeedCurve.Evaluate(curveTime);
                // 计算最终的旋转速度
                speedForRotation *= speedMultiplier;
            }

            // 对 visualTransform (子物体) 进行旋转
            visual_transform_.Rotate(Vector3.forward, speedForRotation * Time.fixedDeltaTime);
        }

        private void SwitchToReturnState()
        {
            // 防止重复切换
            if (currentState == BoomerangState.Returning) return;

            currentState = BoomerangState.Returning;

            rb_.linearVelocity = Vector2.zero;

            hitTargets.Clear();
        }

        private void CheckForReturnCollision()
        {
            var distanceThisFrame = current_speed_ * Time.fixedDeltaTime;
            RaycastHit2D hit;

            if (boomerangData.PathType == BoomerangPathType.Straight)
                hit = Physics2D.Raycast(transform.position, rb_.linearVelocity.normalized, distanceThisFrame,
                    boomerangData.ReturnTriggerLayers);
            else
                // 对于曲线，使用BoxCast能更精确地检测
                hit = Physics2D.BoxCast(transform.position, hitboxSize, transform.eulerAngles.z,
                    rb_.linearVelocity.normalized, distanceThisFrame, boomerangData.ReturnTriggerLayers);

            if (hit.collider) SwitchToReturnState();
        }

        private void UpdateOutwardMovement()
        {
            if (boomerangData.PathType == BoomerangPathType.Straight)
            {
                // 速度已在Launch中设置
            }
            else // BezierCurve
            {
                var t = outwardTimer / boomerangData.MaxOutwardDuration;
                var position = CalculateBezierPoint(t, path_start_point_, pathControlPoint, pathEndPoint);
                var nextPosition = CalculateBezierPoint(Mathf.Clamp01(t + 0.01f), path_start_point_, pathControlPoint,
                    pathEndPoint);

                // 计算瞬时速度以更新朝向和物理速度
                var velocity = (nextPosition - position).normalized * current_speed_;
                rb_.linearVelocity = velocity;
            }

            UpdateRotation();
        }

        private void UpdateReturningMovement()
        {
            // 返回逻辑统一简化为朝向玩家移动
            if (!Owner)
            {
                Deactivate();
                return;
            }

            Vector2 directionToOwner = (Owner.transform.position - transform.position).normalized;
            rb_.linearVelocity = directionToOwner * boomerangData.ReturnSpeed;

            if (Vector2.Distance(transform.position, Owner.transform.position) <=
                boomerangData.AutoPickupDistance) OnPickup();
            UpdateRotation();
        }

        private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
        {
            // 二次贝塞尔曲线公式
            var u = 1 - t;
            var tt = t * t;
            var uu = u * u;
            var p = uu * p0;
            p += 2 * u * t * p1;
            p += tt * p2;
            return p;
        }

        private void UpdateRotation()
        {
            // 使飞行物的朝向与速度方向一致
            if (rb_.linearVelocity.magnitude > 0.1f)
            {
                var angle = Mathf.Atan2(rb_.linearVelocity.y, rb_.linearVelocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        protected override void UpdateMovement(float fixedDeltaTime)
        {
            pickup_delay_timer_ += fixedDeltaTime;
            ApplyVisualRotation();

            // 状态更新
            if (currentState == BoomerangState.Outward)
            {
                outwardTimer += Time.fixedDeltaTime;
                // 1. 时间到了就返回
                if (outwardTimer >= boomerangData.MaxOutwardDuration)
                    SwitchToReturnState();
                else
                    // 2. 撞墙了就返回 (前瞻性检测)
                    CheckForReturnCollision();
            }

            // 移动逻辑
            switch (currentState)
            {
                case BoomerangState.Outward:
                    UpdateOutwardMovement();
                    break;
                case BoomerangState.Returning:
                    UpdateReturningMovement();
                    break;
            }
        }

        protected override void HandleCollision(Collider2D other)
        {
            // 飞行物处于非激活状态，或没有所有者武器，则不处理
            if (!is_active_ || owner_weapon_base_ == null) return;

            // 如果已经击中过这个目标，则忽略
            if (hitTargets.Contains(other)) return;

            if ((projectile_config_data_.DamageableLayers.value & (1 << other.gameObject.layer)) > 0)
            {
                ReportStandardHit(other);
                hitTargets.Add(other);
            }
        }
    }
}