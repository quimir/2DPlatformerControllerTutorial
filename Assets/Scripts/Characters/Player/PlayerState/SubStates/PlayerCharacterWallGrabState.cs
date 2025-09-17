using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterWallGrabState : PlayerCharacterTouchingWallState
    {
        private float origin_gravity_scale_;

        readonly CharacterMovement movement_;
        public PlayerCharacterWallGrabState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            movement_ = core_.GetCharacterComponent<CharacterMovement>();
        }

        protected override void OnEnter()
        {
            base.OnEnter();
         
            origin_gravity_scale_=movement_.Rigidbody.gravityScale;
            // 不切换 bodyType，改为关闭重力并清速度
            movement_.Rigidbody.gravityScale = 0f;
            movement_.Rigidbody.linearVelocity = Vector2.zero;
            
            root_animator_.SetBool("WallGrab".ToAnimatorHash(),true);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state=base.OnUpdate();
            if (base_state!=null)
            {
                return base_state;
            }
            
            if (grab_input_&&normal_input_.y!=0)
            {
                return player_.CharacterWallClimbState;
            }
            else if (!grab_input_ && Mathf.Approximately(normal_input_.x, facing_direction_))
            {
                return player_.CharacterWallSlideState;
            }

            return null;
        }

        protected override void OnExit()
        {
            base.OnExit();
            
            movement_.Rigidbody.WakeUp();
            movement_.Rigidbody.gravityScale = origin_gravity_scale_;
            root_animator_.SetBool("WallGrab".ToAnimatorHash(),false);
        }
    }
}