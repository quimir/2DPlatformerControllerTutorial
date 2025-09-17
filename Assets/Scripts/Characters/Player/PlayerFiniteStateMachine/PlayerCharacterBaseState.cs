using Characters.BaseStateMachine;
using Characters.Core;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerFiniteStateMachine
{
    /// <summary>
    /// Serves as the base class for all player states within the player finite state machine.
    /// Encapsulates shared behavior and data used across different player states, such as
    /// managing the state lifecycle, handling animation triggers, and managing transitions between states.
    /// </summary>
    public class PlayerCharacterBaseState:CharacterBaseState
    {
        /// <summary>
        /// Represents the player instance in the context of the finite state machine.
        /// </summary>
        /// <remarks>
        /// This variable provides a reference to the primary `Player` object,
        /// allowing states within the player finite state machine to access the player's
        /// properties, methods, and components as needed. It serves as a central point
        /// for the states to interact with the player without duplicating responsibilities or logic.
        /// </remarks>
        protected readonly Player player_;

        protected readonly PlayerData_SO player_data_;

        protected PlayerCharacterBaseState(Player player, PlayerData_SO player_data) : base(player.CharacterCore)
        {
            player_ = player;
            player_data_ = player_data;
            if (player_) root_animator_ = player_.Animator;
        }
    }
}