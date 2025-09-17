using Audio;
using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterWallClimbState : PlayerCharacterTouchingWallState
    {
        private string audio_id_;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterWallClimbState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("WallClimb".ToAnimatorHash(), true);
            root_animator_.SetFloat("ClimbSpeed".ToAnimatorHash(), normal_input_.y);
            if (string.IsNullOrEmpty(audio_id_))
            {
                audio_id_=AudioManager.Instance.PlayAudio(player_data_.WallClimbSound);
            }
            else
            {
                if (!AudioManager.Instance.ResumeAudio(audio_id_))
                {
                    audio_id_=AudioManager.Instance.PlayAudio(player_data_.WallClimbSound);
                }
            }
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            if (Mathf.Approximately(normal_input_.y, 0) || !grab_input_) return player_.CharacterWallSlideState;

            return null;
        }

        protected override void OnUpdateAnimator()
        {
            base.OnUpdateAnimator();

            root_animator_.SetBool("WallClimb".ToAnimatorHash(), true);
            root_animator_.SetFloat("ClimbSpeed".ToAnimatorHash(), normal_input_.y);
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            core_.GetCharacterComponent<CharacterMovement>().SetVelocityX(0);
            core_.GetCharacterComponent<CharacterMovement>()
                .SetVelocityY(player_data_.WallClimbVelocity * normal_input_.y);
        }

        protected override void OnExit()
        {
            base.OnExit();
            if (!string.IsNullOrEmpty(audio_id_))
            {
                AudioManager.Instance.PauseAudio(audio_id_);
            }
            root_animator_.SetBool("WallClimb".ToAnimatorHash(), false);
            root_animator_.SetFloat("ClimbSpeed".ToAnimatorHash(), 0);
        }
    }
}