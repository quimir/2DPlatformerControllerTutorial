using System;
using UnityEngine;
using UnityTimer;

namespace Characters.Core.CoreComponent
{
    public class CharacterKnockBack : CharacterComponent
    {
        [Tooltip("角色是否可以被击退")] public bool IsKnockBack;

        [Tooltip("如果角色能够被击退，击退需要多少力")] public float KnockBackForce;

        [Tooltip("达到不了最低击退力度，需要对力衰减多少")] [Range(0.1f, 1f)]
        public float KnockBackDecay=0.1f;

        [SerializeField] [Tooltip("是否可以连续击退")] protected bool can_consecutive_repels_;

        protected bool is_knockback_active_;

        [SerializeField] [Tooltip("最大击退时间，在这个时间内除非可以连续击退否则不处理击退逻辑")]
        protected float max_knockback_timer_ = 0.2f;

        private CharacterMovement movement_;
        private CharacterCollisionSenses senses_;

        private void Start()
        {
            movement_ = character_core_.GetCharacterComponent<CharacterMovement>();
            senses_ = character_core_.GetCharacterComponent<CharacterCollisionSenses>();
        }

        public virtual void KnockBack(Vector3 knockback_direction, float strength, ForceMode2D fore_mode = ForceMode2D.Impulse)
        {
            if (!IsKnockBack) return;

            if (is_knockback_active_ && !can_consecutive_repels_)
            {
                return;
            }

            movement_.SetVelocityZero();
            movement_.CanSetVelocity = false;

            var knock_back_force = strength < KnockBackForce ? strength * KnockBackDecay : strength;

            movement_.ApplyKnockback(knockback_direction, knock_back_force, fore_mode);

            is_knockback_active_ = true;

            // 给于一个小的延迟，使得击退效果更明显
            Timer.Register(max_knockback_timer_, () =>
            {
                is_knockback_active_ = false;
                movement_.CanSetVelocity = true;
            }, (_) =>
            {
                if (is_knockback_active_ && movement_.Rigidbody.linearVelocityY <= 0.01f && senses_)
                    if (senses_.IsGround)
                    {
                        is_knockback_active_ = false;
                        movement_.CanSetVelocity = true;
                    }
            });
        }
    }
}