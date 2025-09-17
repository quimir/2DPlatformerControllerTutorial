using Characters.BaseStateMachine;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using ScriptableObjects.PlayerData;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterLandState : PlayerCharacterGroundState
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public PlayerCharacterLandState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("Land".ToAnimatorHash(), true);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            if (normal_movement_.x != 0)
                return player_.CharacterMoveState;
            else if (CheckAnimatorTrigger()) return player_.CharacterIdleState;

            return null;
        }

        protected override void OnExit()
        {
            base.OnExit();
            root_animator_.SetBool("Land".ToAnimatorHash(), false);
        }
    }
}