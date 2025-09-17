using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterMoveState : PlayerCharacterGroundState
    {
        // Start is called before the first frame update
        public PlayerCharacterMoveState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            if (normal_movement_.x == 0.0f) return player_.CharacterIdleState;

            if (Mathf.Approximately(normal_movement_.y, -1.0f)) return player_.CharacterCrouchMoveState;

            core_.GetCharacterComponent<CharacterMovement>().CheckShouldFlip(normal_movement_.x);
            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            core_.GetCharacterComponent<CharacterMovement>()
                .SetVelocityX(player_data_.MovementVelocity * normal_movement_.x);
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("Move".ToAnimatorHash(), true);
        }

        protected override void OnExit()
        {
            base.OnExit();
            root_animator_.SetBool("Move".ToAnimatorHash(), false);
        }
    }
}