using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterCrouchMoveState : PlayerCharacterGroundState
    {
        private float origin_collider_height_;

        public PlayerCharacterCrouchMoveState(PlayerFiniteStateMachine.Player player, PlayerData_SO player_data) : base(player,
            player_data)
        {
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();

            if (base_state != null) return base_state;

            if (normal_movement_.x == 0) return player_.CharacterCrouchIdleState;

            if (!Mathf.Approximately(normal_movement_.y, -1.0f) && !is_touching_ceiling_) return player_.CharacterMoveState;

            core_.GetCharacterComponent<CharacterMovement>().CheckShouldFlip(normal_movement_.x);
            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            core_.GetCharacterComponent<CharacterMovement>().SetVelocityX(player_data_.CrouchMovementVelocity *
                                                                          core_.GetCharacterComponent<
                                                                              CharacterMovement>().FacingDirection);
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            origin_collider_height_ = player_.MainBoxCollider.size.y;
            player_.SetColliderSizeHeight(player_data_.CrouchColliderHeight);
            root_animator_.SetBool("CrouchMove".ToAnimatorHash(), true);
        }

        protected override void OnExit()
        {
            base.OnExit();
            player_.SetColliderSizeHeight(origin_collider_height_);
            root_animator_.SetBool("CrouchMove".ToAnimatorHash(), false);
        }
    }
}