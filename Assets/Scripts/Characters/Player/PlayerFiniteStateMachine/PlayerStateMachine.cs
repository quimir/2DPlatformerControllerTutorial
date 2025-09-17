using Characters.BaseStateMachine;
using UnityEngine;

namespace Characters.Player.PlayerFiniteStateMachine
{
    public class PlayerStateMachine:CharacterBaseStateMachine
    {
        public PlayerCharacterBaseState CurrentCharacterBaseState { get; private set; }
        private PlayerCharacterBaseState next_state_;
    }
}
