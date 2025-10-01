using System;
using System.Collections;
using System.Collections.Generic;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Core;
using Characters.Weapons.Data;
using Characters.Weapons.ProjectileWeapon.Data;
using ExTools;
using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    [RequireComponent(typeof(Animator))]
    public class BombProjectile : Projectile
    {
        private enum BombState
        {
            Flying,
            Exploding,
            Cooldown
        }
        
        private BombState current_state_;
        private BombData_SO bomb_data_;
        private Animator animator_;

        private readonly HashSet<Collider2D> hit_targets_in_explosion_ = new();

        public event Action<AmmoType_SO> OnRearmed;
        public override bool CanBePickedUp => false;

        private float left_time_;
        
        private SpriteRenderer renderer_;
        
        private bool is_grounded_;

        protected override void Awake()
        {
            base.Awake();
            animator_ = GetComponent<Animator>();
            renderer_=GetComponent<SpriteRenderer>();
        }

        protected override void Start()
        {
            rb_.bodyType = RigidbodyType2D.Dynamic;
        }

        protected override void UpdateMovement(float fixedDeltaTime)
        {
            left_time_ += fixedDeltaTime;
            if (bomb_data_.TriggerType==BombTriggerType.ContactDetonation)
            {
                if (left_time_>=bomb_data_.MaxLifetime)
                {
                    StartCoroutine(RearmCoroutine());
                }
            }
        }

        protected override void HandleCollision(Collider2D other)
        {
            if (current_state_ != BombState.Flying)
            {
                // 如果已经在爆炸中，则执行爆炸伤害逻辑
                if (current_state_ == BombState.Exploding)
                {
                    if ((bomb_data_.ExcludedLayers.value & (1 << other.gameObject.layer)) > 0 || !hit_targets_in_explosion_.Add(other))
                    {
                        return;
                    }
                    ReportStandardHit(other, bomb_data_.ExplosionImpactIndex);
                }
                return;
            }
            
            // 规则1：任何时候碰到可伤害目标，立即爆炸
            if ((projectile_config_data_.DamageableLayers.value & (1 << other.gameObject.layer)) > 0)
            {
                InitiateExplosion();
                return;
            }

            // 规则2：处理与地面的碰撞
            bool hitGround = (bomb_data_.GroundLayers.value & (1 << other.gameObject.layer)) > 0;
            if (hitGround && !is_grounded_)
            {
                is_grounded_ = true;
                // 碰到地面后，可以做一个小的弹跳效果或直接固定
                rb_.bodyType = RigidbodyType2D.Static; 

                // 如果是“落地引信”模式，此时开始计时
                if (bomb_data_.TriggerType == BombTriggerType.DirectDetonation && bomb_data_.DetonationMode == DirectDetonationMode.OnGroundContact)
                {
                    StartCoroutine(DetonationCoroutine(bomb_data_.DetonationDelay));
                }
            }
        
            // 规则3：处理接触爆炸模式（非直接爆炸）
            if (bomb_data_.TriggerType == BombTriggerType.ContactDetonation)
            {
                // 只要碰到的不是自己人且不是豁免层，就爆炸
                if (other.transform.root != Owner.transform.root && (bomb_data_.ExcludedLayers.value & (1 << other.gameObject.layer)) == 0)
                {
                    InitiateExplosion();
                }
            }
        }

        public override void Launch(ProjectileComponentData data, WeaponBase owner_weapon_base, AmmoType_SO ammoType,
            EffectPayload_SO effectPayload, float initialBonusSpeed, int facing_direction, GameObject originalPrefab)
        {
            base.Launch(data, owner_weapon_base, ammoType, effectPayload, initialBonusSpeed, facing_direction, originalPrefab);
            
            bomb_data_=projectile_config_data_ as BombData_SO;
            if (!bomb_data_)
            {
                Debug.LogError("BombProjectile received incorrect data type!", this);
                Deactivate();
                return;
            }

            current_state_ = BombState.Flying;
            hit_targets_in_explosion_.Clear();
            renderer_.enabled = true;

            rb_.bodyType = RigidbodyType2D.Dynamic;
            damage_collider_.enabled = true;
            left_time_ = 0;
            is_grounded_ = false;
            
            float finalBonusForce = initialBonusSpeed;
            if (bomb_data_.LimitBonusForce)
            {
                finalBonusForce = Mathf.Min(initialBonusSpeed, bomb_data_.MaxBonusForce);
            }
            float totalLaunchForce = bomb_data_.LaunchForce + finalBonusForce;
            
            float angleInRadians = bomb_data_.LaunchAngle * Mathf.Deg2Rad;
            Vector2 launchDirection = new Vector2(Mathf.Cos(angleInRadians) * facing_direction_, Mathf.Sin(angleInRadians));
            rb_.linearVelocity = launchDirection.normalized * totalLaunchForce;

            if (bomb_data_.TriggerType == BombTriggerType.DirectDetonation && bomb_data_.DetonationMode == DirectDetonationMode.Airburst)
            {
                StartCoroutine(DetonationCoroutine(bomb_data_.DetonationDelay));
            }
        }

        protected override void OnLaunch()
        {
        }

        private IEnumerator DetonationCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (current_state_==BombState.Flying)
            {
                InitiateExplosion();
            }
        }

        private void InitiateExplosion()
        {
            if (current_state_!=BombState.Flying)
            {
                return;
            }

            current_state_ = BombState.Exploding;

            if (rb_.bodyType!=RigidbodyType2D.Static)
            {
                rb_.linearVelocity=Vector2.zero;

                rb_.bodyType = RigidbodyType2D.Static;
            }
            
            animator_.SetTrigger(bomb_data_.ExplodeAnimationName.ToAnimatorHash());
        }

        public override void OnAnimationFinished()
        {
            if (current_state_!=BombState.Exploding)
            {
                return;
            }

            renderer_.enabled = false;
            damage_collider_.enabled = false;
            StartCoroutine(RearmCoroutine());
        }

        private IEnumerator RearmCoroutine()
        {
            current_state_ = BombState.Cooldown;
            yield return new WaitForSeconds(bomb_data_.RearmTime);
            
            OnRearmed?.Invoke(this.AmmoType);
            
            base.Deactivate();
        }
    }
}
