using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SupperStates
{
    public class PlayerCharacterTouchingWallState : PlayerCharacterBaseState
    {
        protected bool is_grounded_;
        protected bool is_touching_wall_;
        protected Vector2 normal_input_;
        protected bool grab_input_;
        protected int facing_direction_;
        protected bool jump_input_;

        private CharacterMovement character_movement_;
        private CharacterCollisionSenses character_collision_senses_;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterTouchingWallState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            
        }

        protected override void OnAwake()
        {
            base.OnAwake();
            
            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
            character_collision_senses_ = core_.GetCharacterComponent<CharacterCollisionSenses>();
        }

        protected override void OnDoChecks()
        {
            base.OnDoChecks();

            is_grounded_ = character_collision_senses_.IsGround;
            is_touching_wall_ = character_collision_senses_.IsTouchingWall;

            // 使用新的边缘检测
            if (is_touching_wall_ && character_collision_senses_.IsClimbableLedge)
                player_.LedgeClimbState.SetDetectedPosition(player_.transform.position);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            facing_direction_ = character_movement_.FacingDirection;
            grab_input_ = player_.PlayerInputHandler.GrabInput;
            normal_input_ = player_.PlayerInputHandler.NormalizedMovementInput;
            jump_input_ = player_.PlayerInputHandler.JumpInput;

            if (jump_input_)
                // 核心检查：
                // 1. 玩家必须有水平输入 (normal_input_.x != 0)
                // 2. 玩家的输入方向必须与面朝方向相反 (-core_.Movement.FacingDirection)
                if ((int)normal_input_.x == -character_movement_.FacingDirection)
                {
                    player_.CharacterWallJumpState.DetermineWallJumpDirection(is_touching_wall_);
                    return player_.CharacterWallJumpState;
                }

            if (is_grounded_ && !grab_input_)
                return player_.CharacterIdleState;
            if (!is_touching_wall_ ||
                (!Mathf.Approximately(normal_input_.x, character_movement_.FacingDirection) && !grab_input_))
                return player_.CharacterAirState;

            if (is_touching_wall_ && character_collision_senses_.IsClimbableLedge) return player_.LedgeClimbState;

            return null;
        }
    }
}