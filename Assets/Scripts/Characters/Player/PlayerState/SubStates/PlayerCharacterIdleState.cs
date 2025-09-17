using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterIdleState : PlayerCharacterGroundState
    {
        // Start is called before the first frame update
        public PlayerCharacterIdleState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state!=null)
            {
                return base_state;
            }
            
            if (normal_movement_.x!=0)
            {
                return player_.CharacterMoveState;
            }
            else if (Mathf.Approximately(normal_movement_.y, -1))
            {
                return player_.CharacterCrouchIdleState;
            }

            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            // 停止目前的速度
            core_.GetCharacterComponent<CharacterMovement>().SetVelocityX(0);
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("Idle".ToAnimatorHash(),true);
        }

        protected override void OnExit()
        {
            base.OnExit();
            root_animator_.SetBool("Idle".ToAnimatorHash(), false);
        }
    }
}