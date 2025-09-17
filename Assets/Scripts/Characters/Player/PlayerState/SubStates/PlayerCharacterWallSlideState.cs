using Audio;
using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterWallSlideState : PlayerCharacterTouchingWallState
    {
        private string audio_id_;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterWallSlideState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            
            root_animator_.SetBool("WallSlide".ToAnimatorHash(),true);

            if (player_data_.WallSlideSound!=null)
            {
                audio_id_=AudioManager.Instance.PlayAudio(player_data_.WallSlideSound);
            }
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state=base.OnUpdate();

            if (base_state!=null)
            {
                return base_state;
            }
            
            if (grab_input_)
            {
                return player_.CharacterWallGrabState;
            }

            return null;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            
            core_.GetCharacterComponent<CharacterMovement>().SetVelocityX(0);
            core_.GetCharacterComponent<CharacterMovement>().SetVelocityY(-player_data_.WallSlideVelocity);
        }

        protected override void OnExit()
        {
            base.OnExit();
            if (!string.IsNullOrEmpty(audio_id_))
            {
                AudioManager.Instance.StopAudio(audio_id_);
            }
            root_animator_.SetBool("WallSlide".ToAnimatorHash(),false);
        }
    }
}