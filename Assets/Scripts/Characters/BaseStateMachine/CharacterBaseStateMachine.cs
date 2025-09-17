namespace Characters.BaseStateMachine
{
    public class CharacterBaseStateMachine
    {
        public bool DisableUpdate = false;
        public CharacterBaseState CurrentCharacterState { get; set; }
        private CharacterBaseState next_state_;
        
        public void Initialize(CharacterBaseState startingCharacterState)
        {
            CurrentCharacterState = startingCharacterState;
            CurrentCharacterState.Enter();
        }

        /// <summary>
        /// Handles the core logic updates for the current state in the state machine during the normal update cycle.
        /// </summary>
        /// <remarks>
        /// This method is responsible for invoking the logic update process of the current base state in the player's
        /// finite state machine. It ensures that the active state's logic is evaluated during each frame. If the current
        /// state's logic determines that a transition to a different state is required, this method initiates the state
        /// change by requesting a transition to the new state.
        /// </remarks>
        public void LogicUpdate()
        {
            if (DisableUpdate)
            {
                return;
            }
            if (CurrentCharacterState!=null)
            {
                var next = CurrentCharacterState.Update();
                if (next!=null)
                {
                    RequestStateChange(next);
                }
            }
        }

        /// <summary>
        /// Executes physics update logic for the current state in the state machine.
        /// </summary>
        /// <remarks>
        /// This method is responsible for invoking the fixed-frame update logic of the current base state
        /// in the player's finite state machine. It calls the FixedUpdate method on the active state, ensuring
        /// that physics-related updates specific to that state are executed consistently during the physics cycle.
        /// </remarks>
        public void PhysicsUpdate()
        {
            if (DisableUpdate)
            {
                return;
            }
            CurrentCharacterState?.FixedUpdate();
        }

        /// <summary>
        /// Transitions the state machine to a new state if a state change has been requested.
        /// </summary>
        /// <remarks>
        /// This method handles the process of transitioning from the current state to a new state
        /// in the player's finite state machine. If a next state has been queued, the method performs
        /// the following steps: it exits the current state, assigns the new state as the active state,
        /// and triggers the entry actions of the new state. Once the transition is complete, the queued
        /// next state is cleared to avoid unintentional repeated transitions.
        /// </remarks>
        public void TransitionStateIfRequested()
        {
            if (DisableUpdate)
            {
                return;
            }
            if (next_state_!=null)
            {
                CurrentCharacterState.Exit();
                CurrentCharacterState = next_state_;
                CurrentCharacterState.Enter();
                next_state_ = null;
            }
        }

        private void RequestStateChange(CharacterBaseState new_state)
        {
            next_state_ ??= new_state;
        }
    }
}
