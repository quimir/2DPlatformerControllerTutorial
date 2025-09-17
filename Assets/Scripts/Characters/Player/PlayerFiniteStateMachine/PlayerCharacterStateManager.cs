using Characters.BaseStateMachine;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerFiniteStateMachine
{
    public class PlayerCharacterStateManager : CharacterStateManagerBase
    {
        [SerializeField]private PlayerData_SO player_data_;
        protected override CharacterBaseState GetInitialState()
        {
            throw new System.NotImplementedException();
        }

        protected override void CreateStates()
        {
        }
    }
}
