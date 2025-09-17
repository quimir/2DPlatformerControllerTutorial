using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ScriptableObjects.PlayerData;

namespace Characters.Player.PlayerState.SupperStates
{
    public class PlayerCharacterAbilityState : PlayerCharacterBaseState
    {
        protected bool is_ability_done_;

        private bool is_grounded_;

        private float jump_input_;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterAbilityState(PlayerFiniteStateMachine.Player player, PlayerData_SO player_data) : 
            base(player, player_data)
        {
        }

        protected override void OnEnter()
        {
            base.OnEnter();

            is_ability_done_ = false;
        }

        protected override void OnDoChecks()
        {
            is_grounded_ = core_.GetCharacterComponent<CharacterCollisionSenses>().IsGround;
        }

        protected override CharacterBaseState OnUpdate()
        {
            base.OnUpdate();
            
            // Todo:相互依赖虽然说能跑，但是是一个垃圾代码，建议在行为树当中进行重构
            if (is_ability_done_)
            {
                if (is_grounded_ && core_.GetCharacterComponent<CharacterMovement>().Rigidbody.linearVelocity.y < 0.01f)
                {
                    return player_.CharacterIdleState;
                }

                return player_.CharacterAirState;
            }

            return null;
        }
    }
}
