using Audio;
using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PLayerLedgeClimbState : PlayerCharacterBaseState
    {
        private Vector2 detected_position_;

        private Vector2 corner_position_;
        private Vector2 start_position_;

        private Vector2 stop_position_;
        
        private bool is_climbing_;
        private bool is_touching_ceiling_;

        private Vector2 normal_input_;

        private bool jump_input_;

        private float origin_gravity_scale_;

        private CharacterMovement character_movement_;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PLayerLedgeClimbState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        public override void OnAnimationFinishTrigger()
        {
            base.OnAnimationFinishTrigger();
            root_animator_.SetBool("ClimbLedge".ToAnimatorHash(), false);
        }

        public override void OnAnimationTrigger()
        {
            base.OnAnimationTrigger();
        }

        protected override void OnEnter()
        {
            base.OnEnter();

            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
            origin_gravity_scale_ = character_movement_.Rigidbody.gravityScale;
            character_movement_.Rigidbody.gravityScale = 0f;
            character_movement_.SetVelocityZero();

            core_.transform.root.position = detected_position_;
            corner_position_ = core_.GetCharacterComponent<CharacterCollisionSenses>().DetermineCornerPosition();

            start_position_.Set(corner_position_.x - character_movement_.FacingDirection * player_data_.StartOffset.x,
                corner_position_.y - player_data_.StartOffset.y);
            stop_position_.Set(corner_position_.x + character_movement_.FacingDirection * player_data_.StopOffset.x,
                corner_position_.y + player_data_.StopOffset.y);

            core_.transform.root.position = start_position_;
            
            // 直接开始爬行，不需要悬挂
            is_climbing_ = true;
        
            // 检查顶部空间
            is_touching_ceiling_ = core_.GetCharacterComponent<CharacterCollisionSenses>()
                .CheckForSpace(corner_position_, player_data_.CrouchColliderHeight);
            
            root_animator_.SetBool("LedgeClimbState".ToAnimatorHash(), true);
            root_animator_.SetBool("ClimbLedge".ToAnimatorHash(), true);
            root_animator_.SetBool("IsTouchingCelling".ToAnimatorHash(), is_touching_ceiling_);

            AudioManager.Instance.PlayAudio(player_data_.WallLedgeClimbSound);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            if (IsAnimatorFinished)
            {
                if (is_touching_ceiling_) return player_.CharacterCrouchIdleState;
                return player_.CharacterIdleState;
            }
 
            normal_input_ = player_.PlayerInputHandler.NormalizedMovementInput;
            jump_input_ = player_.PlayerInputHandler.JumpInput;
 
            // 允许在爬行过程中跳跃退出
            if (jump_input_)
            {
                player_.CharacterWallJumpState.DetermineWallJumpDirection(true);
                return player_.CharacterWallJumpState;
            }
 
            // 允许向下退出
            if (Mathf.Approximately(normal_input_.y, -1))
            {
                return player_.CharacterAirState;
            }

            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            character_movement_.SetVelocityZero();
        }

        public void SetDetectedPosition(Vector2 detected_position)
        {
            detected_position_ = detected_position;
        }

        protected override void OnExit()
        {
            base.OnExit();

            if (is_climbing_)
            {
                core_.transform.root.position = stop_position_;
                is_climbing_ = false;
            }

            character_movement_.Rigidbody.gravityScale = origin_gravity_scale_;
            detected_position_ = Vector2.zero;
            root_animator_.SetBool("LedgeClimbState".ToAnimatorHash(), false);
            root_animator_.SetBool("ClimbLedge".ToAnimatorHash(), false);
        }
    }
}