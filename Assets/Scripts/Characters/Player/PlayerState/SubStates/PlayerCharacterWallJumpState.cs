using Audio;
using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;
using UnityTimer;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterWallJumpState : PlayerCharacterAbilityState
    {
        private int wall_jump_direction_;
        private CharacterMovement character_movement_;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterWallJumpState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
        }

        protected override void OnEnter()
        {
            base.OnEnter();

            player_.PlayerInputHandler.UseJumpInput();
            root_animator_.SetBool("InAir".ToAnimatorHash(), true);
            character_movement_.SetVelocityX(0);
            character_movement_.SetVelocity(player_data_.WallJumpVelocity, player_data_.WallJumpAngle,
                wall_jump_direction_);
            character_movement_.CheckShouldFlip(wall_jump_direction_);
            player_.CharacterJumpState.DecrementAmountOfJumps();
            AudioManager.Instance.PlayAudio(player_data_.JumpSound);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_exit = base.OnUpdate();

            if (base_exit != null) return base_exit;

            Timer.Register(player_data_.WallJumpTime, () => { is_ability_done_ = true; });

            return null;
        }

        protected override void OnUpdateAnimator()
        {
            base.OnUpdateAnimator();
            root_animator_.SetFloat("YVelocity".ToAnimatorHash(), character_movement_.Rigidbody.linearVelocity.y);
            root_animator_.SetFloat("XVelocity".ToAnimatorHash(), Mathf.Abs(character_movement_.Rigidbody.linearVelocity.x));
        }

        protected override void OnExit()
        {
            base.OnExit();

            root_animator_.SetBool("InAir".ToAnimatorHash(), false);
        }

        public void DetermineWallJumpDirection(bool is_touching_wall)
        {
            wall_jump_direction_ = is_touching_wall
                ? character_movement_.FacingDirection
                : -character_movement_.FacingDirection;
        }
    }
}