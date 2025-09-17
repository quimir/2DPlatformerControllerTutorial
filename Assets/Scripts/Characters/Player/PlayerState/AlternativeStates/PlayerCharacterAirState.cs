using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.AlternativeStates
{
    public class PlayerCharacterAirState : PlayerCharacterBaseState
    {
        // Input
        private float normal_input_x_;
        private bool jump_input_stop_;
        private bool jump_input_;
        private bool grab_input_;
        private bool dash_input_;

        // Checks
        private bool is_grounded_;
        private bool is_touching_wall_;
        private bool old_is_touching_wall_;
        private bool old_is_touching_wall_back_;
        private bool is_touching_wall_back_;
        private bool is_touching_ledge_;


        private bool coyote_time_;
        private bool wall_jump_coyote_time_;
        private bool is_jumping_;
        private float start_wall_jump_coyote_time_;

        private readonly CharacterMovement character_movement_;
        private readonly CharacterCollisionSenses character_collision_senses_;

        public PlayerCharacterAirState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
            character_collision_senses_ = core_.GetCharacterComponent<CharacterCollisionSenses>();
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("InAir".ToAnimatorHash(), true);
        }

        protected override void OnDoChecks()
        {
            base.OnDoChecks();

            old_is_touching_wall_ = is_touching_wall_;
            old_is_touching_wall_back_ = is_touching_wall_back_;

            is_grounded_ = character_collision_senses_.IsGround;
            is_touching_wall_ = character_collision_senses_.IsTouchingWall;
            is_touching_wall_back_ = character_collision_senses_.IsTouchingWallBack;

            if (character_collision_senses_.IsClimbableLedge)
            {
                player_.LedgeClimbState.SetDetectedPosition(player_.transform.position);
            }

            if (!wall_jump_coyote_time_ && !is_touching_wall_ && !is_touching_wall_back_ &&
                (old_is_touching_wall_ || old_is_touching_wall_back_)) StartWallJumpCoyoteTime();
        }

        protected override CharacterBaseState OnUpdate()
        {
            // 判断/状态机切换放到Update逻辑执行，这个逻辑可以在渲染的时候同步判断，而FixedUpdate主要对物理进行负责
            CheckCoyoteTime();
            CheckWallJumpCoyoteTime();

            normal_input_x_ = player_.PlayerInputHandler.NormalizedMovementInput.x;
            jump_input_ = player_.PlayerInputHandler.JumpInput;
            jump_input_stop_ = player_.PlayerInputHandler.JumpInputStop;
            grab_input_ = player_.PlayerInputHandler.GrabInput;
            dash_input_ = player_.PlayerInputHandler.DashInput;

            if (player_.PlayerInputHandler.AttackInputs[CombatInputs.kPrimary])
                return player_.PrimaryCharacterAttackState;
            
            if (player_.PlayerInputHandler.AttackInputs[CombatInputs.kSecondary])
                return player_.SecondaryCharacterAttackState;


            if (is_grounded_ && character_movement_.Rigidbody.linearVelocity.y < 0.01f)
                return player_.CharacterLandState;

            if (character_collision_senses_.IsClimbableLedge && !is_grounded_)
            {
                return player_.LedgeClimbState;
            }

            if (jump_input_ && (is_touching_wall_ || is_touching_wall_back_ || wall_jump_coyote_time_))
            {
                StopWallJumpCoyoteTime();
                is_touching_wall_ = character_collision_senses_.IsTouchingWallBack;
                player_.CharacterWallJumpState.DetermineWallJumpDirection(is_touching_wall_);
                return player_.CharacterWallJumpState;
            }

            if (jump_input_ && player_.CharacterJumpState.CanJump()) return player_.CharacterJumpState;

            if (is_touching_wall_ && grab_input_ && is_touching_ledge_)
                return player_.CharacterWallGrabState;
            if (is_touching_wall_ && Mathf.Approximately(normal_input_x_, character_movement_.FacingDirection) &&
                character_movement_.Rigidbody.linearVelocity.y <= 0f)
                return player_.CharacterWallSlideState;
            if (dash_input_ && player_.CharacterDashState.CheckIfCanDash()) return player_.CharacterDashState;

            character_movement_.CheckShouldFlip(normal_input_x_);
            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            CheckJumpMultiplier();

            character_movement_.SetVelocityX(player_data_.MovementVelocity * normal_input_x_ *
                                             player_data_.AirControlXMultiplier);
        }

        protected override void OnUpdateAnimator()
        {
            root_animator_.SetFloat("YVelocity".ToAnimatorHash(), character_movement_.Rigidbody.linearVelocity.y);
            root_animator_.SetFloat("XVelocity".ToAnimatorHash(),
                Mathf.Abs(character_movement_.Rigidbody.linearVelocity.x));
        }

        private void CheckJumpMultiplier()
        {
            if (is_jumping_)
            {
                if (jump_input_stop_)
                {
                    character_movement_.SetVelocityY(character_movement_.Rigidbody.linearVelocity.y *
                                                     player_data_.VariableJumpHeightMultiplier);
                    is_jumping_ = false;
                }
                else if (character_movement_.Rigidbody.linearVelocity.y <= 0f)
                {
                    is_jumping_ = false;
                }
            }
        }

        protected override void OnExit()
        {
            base.OnExit();
            root_animator_.SetBool("InAir".ToAnimatorHash(), false);

            old_is_touching_wall_ = false;
            old_is_touching_wall_back_ = false;
            is_touching_wall_ = false;
            is_touching_wall_back_ = false;
        }

        private void CheckCoyoteTime()
        {
            if (coyote_time_ && Time.time > start_time_ + player_data_.CoyoteTime)
            {
                coyote_time_ = false;
                player_.CharacterJumpState.DecrementAmountOfJumps();
            }
        }

        private void CheckWallJumpCoyoteTime()
        {
            if (wall_jump_coyote_time_ && Time.time > start_wall_jump_coyote_time_ + player_data_.CoyoteTime)
                wall_jump_coyote_time_ = false;
        }

        public void StartCoyoteTime()
        {
            coyote_time_ = true;
        }

        public void StartWallJumpCoyoteTime()
        {
            wall_jump_coyote_time_ = true;
            start_wall_jump_coyote_time_ = Time.time;
        }

        public void StopWallJumpCoyoteTime()
        {
            wall_jump_coyote_time_ = false;
        }

        public void StartJumping()
        {
            is_jumping_ = true;
        }
    }
}