using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SupperStates
{
    public class PlayerCharacterGroundState : PlayerCharacterBaseState
    {
        protected Vector2 normal_movement_;
        protected bool is_touching_ceiling_;

        private bool jump_input_;
        private bool is_grounded_;
        private bool is_touching_wall_;
        private bool grab_input_;
        private bool is_touching_ledge_;
        private bool dash_input_;
        private bool is_one_way_;

        private CharacterCollisionSenses character_collision_senses_;

        public PlayerCharacterGroundState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override void OnAwake()
        {
            base.OnAwake();
            character_collision_senses_ = core_.GetCharacterComponent<CharacterCollisionSenses>();
        }

        protected override void OnDoChecks()
        {
            base.OnDoChecks();

            is_grounded_ = character_collision_senses_.IsGround;
            is_touching_wall_ = character_collision_senses_.IsTouchingWall;
            is_touching_ledge_ = character_collision_senses_.IsLedgeHorizontal;
            is_touching_ceiling_ = character_collision_senses_.IsCeiling;
            is_one_way_ = character_collision_senses_.IsOneWay;
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            player_.CharacterJumpState.ResetAmountOfJumps();
            player_.CharacterDashState.ResetDashCooldown();
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;
            normal_movement_ = player_.PlayerInputHandler.NormalizedMovementInput;
            jump_input_ = player_.PlayerInputHandler.JumpInput;
            grab_input_ = player_.PlayerInputHandler.GrabInput;
            dash_input_ = player_.PlayerInputHandler.DashInput;

            if (player_.PlayerInputHandler.AttackInputs[CombatInputs.kPrimary] &&
                !is_touching_ceiling_) return player_.PrimaryCharacterAttackState;

            if (player_.PlayerInputHandler.AttackInputs[CombatInputs.kSecondary] &&
                !is_touching_ceiling_) return player_.SecondaryCharacterAttackState;

            if (is_one_way_ && jump_input_ && normal_movement_.y < -0.1f)
            {
                player_.PlayerInputHandler.UseJumpInput();
                return player_.CharacterFallThroughPlatformState;
            }

            if (jump_input_ && player_.CharacterJumpState.CanJump() && !is_touching_ceiling_)
                return player_.CharacterJumpState;

            if (!is_grounded_)
            {
                player_.CharacterAirState.StartCoyoteTime();
                return player_.CharacterAirState;
            }

            if (is_touching_wall_ && grab_input_ && is_touching_ledge_)
                return player_.CharacterWallGrabState;

            if (dash_input_ && player_.CharacterDashState.CheckIfCanDash() && !is_touching_ceiling_)
                return player_.CharacterDashState;

            return null;
        }
    }
}