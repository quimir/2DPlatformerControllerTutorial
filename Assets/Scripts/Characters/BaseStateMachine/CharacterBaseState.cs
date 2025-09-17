using Characters.Core;
using UnityEngine;

namespace Characters.BaseStateMachine
{
    /// <summary>
    /// Represents the base class for character states within the finite state machine framework.
    /// This abstract class contains core functionality and is intended to be inherited by specific character state implementations.
    /// </summary>
    public class CharacterBaseState
    {
        protected readonly CharacterCore core_;

        /// <summary>
        /// Refers to the root Animator component of the character.
        /// </summary>
        /// <remarks>
        /// This variable is initialized during the base state construction, typically by retrieving the Animator component
        /// attached to the root of the character's transform hierarchy. It is used to control and update animations
        /// corresponding to the character's current state, such as movement, landing, or other state transitions.
        /// </remarks>
        protected Animator root_animator_;

        /// <summary>
        /// Records the starting time when the state is entered.
        /// </summary>
        /// <remarks>
        /// This variable is set to the current time (retrieved using Time.time)
        /// when the `Enter` method is called. It is primarily used to calculate
        /// elapsed time since the state began, supporting time-based mechanics
        /// such as "Coyote Time" in derived states.
        /// </remarks>
        protected float start_time_;

        /// <summary>
        /// Represents the state of whether an animation sequence has completed.
        /// </summary>
        /// <remarks>
        /// This variable is used within the player finite state machine to track if the current animation,
        /// controlled by the player's animator, has finished execution. It ensures proper state transitions
        /// and behavior synchronization with animation events within the state machine.
        /// </remarks>
        private bool is_animator_finished_;
        
        public bool IsAnimatorFinished => is_animator_finished_;

        private bool is_exiting_;

        /// <summary>
        /// Indicates whether the current state is in the process of exiting.
        /// </summary>
        /// <remarks>
        /// This property returns a boolean value that signifies whether the state is transitioning
        /// out of its execution. It is set to false during the state entry process and becomes
        /// true when the Exit method is called, signaling the initiation of the state transition.
        /// </remarks>
        public bool IsExiting => is_exiting_;

        private bool initialize_ = false;

        protected CharacterBaseState(CharacterCore core)
        {
            core_ = core;
            root_animator_ = core_.transform.root.GetComponent<Animator>();
        }

        /// <summary>
        /// Executes the actions to be performed when the state is entered.
        /// </summary>
        /// <remarks>
        /// This method sets up the initial conditions for the state. It performs necessary checks
        /// by calling the DoChecks method, logs the start time of the state, and calls the
        /// OnEnter method to allow derived classes to define behavior for state entry.
        /// </remarks>
        public void Enter()
        {
            Awake();
            is_exiting_ = false;
            OnDoChecks();
            start_time_ = Time.time;
            OnEnter();
            is_animator_finished_ = false;
        }

        private void Awake()
        {
            if (!initialize_)
            {
                OnAwake();
                initialize_ = true;
            }
        }

        /// <summary>
        /// Invoked during the initialization phase of the state. This method is called once before
        /// any other state lifecycle methods to set up the necessary state-specific resources or behaviors.
        /// </summary>
        /// <remarks>
        /// This method provides a hook for derived classes to perform any required initial configuration
        /// or setup specific to the state. It ensures that the initialization logic is only executed once
        /// for the lifetime of this state instance, preventing redundant or conflicting operations.
        /// </remarks>
        protected virtual void OnAwake()
        {
        }

        /// <summary>
        /// Defines behavior to be executed during the state entry process.
        /// </summary>
        /// <remarks>
        /// This method is intended to be overridden by derived classes to implement any specific logic
        /// required for a particular state when it is entered. It serves as a hook for derived classes
        /// to define state-specific initializations or transitions.
        /// </remarks>
        protected virtual void OnEnter()
        {
        }

        /// <summary>
        /// Executes the actions to be performed when the state is exited.
        /// </summary>
        /// <remarks>
        /// This method is called when the state is about to transition to another state.
        /// It allows for cleanup or teardown processes related to the state.
        /// Derived classes can override the method to define specific exit behaviors.
        /// </remarks>
        public void Exit()
        {
            is_exiting_ = true;
            OnExit();
        }

        /// <summary>
        /// Executes the actions to be performed when the state is exited.
        /// </summary>
        /// <remarks>
        /// This method handles cleanup and resets related to the state. It updates the animator by disabling the
        /// state-specific parameter and calls the OnExit method to allow derived classes to define additional
        /// behavior for state exit.
        /// </remarks>
        protected virtual void OnExit()
        {
        }

        /// <summary>
        /// Updates the current state by executing its logic and transitions, if any.
        /// </summary>
        /// <remarks>
        /// This method serves as the main update mechanism for the state. It executes the specific logic
        /// defined within the current state's `OnUpdate`, checks for potential state transitions, and performs
        /// any required animator updates. If a state transition occurs, the method returns the next state; otherwise, it returns null.
        /// </remarks>
        /// <returns>
        /// The next state to transition to, or null if no transition occurs.
        /// </returns>
        public CharacterBaseState Update()
        {
            if (is_exiting_) return null;
            var next_state = OnUpdate();

            if (!is_exiting_) OnUpdateAnimator();

            return next_state;
        }

        /// <summary>
        /// Defines the behavior to be executed during the state update.
        /// </summary>
        /// <remarks>
        /// This method is called every frame while the state is active. It is meant to handle
        /// logical conditions or inputs and determine if there are transitions to other states.
        /// Derived classes can override this method to implement specific update behavior and
        /// return the appropriate next state if a transition is necessary.
        /// </remarks>
        /// <returns>
        /// The next state to transition to, or null if no transition occurs.
        /// </returns>
        protected virtual CharacterBaseState OnUpdate()
        {
            return null;
        }

        /// <summary>
        /// Executes fixed-frame update logic for the current player state.
        /// </summary>
        /// <remarks>
        /// This method is called at fixed intervals, synchronized with the physics engine, to perform
        /// periodic checks and invoke state-specific behavior required during the physics update cycle.
        /// It ensures consistent behavior across different frames by calling the DoChecks method and
        /// delegating additional logic to the OnFixedUpdate method, which can be overridden by
        /// derived state classes to implement state-specific physics processing.
        /// </remarks>
        public void FixedUpdate()
        {
            if (is_exiting_) return;
            OnDoChecks();
            OnFixedUpdate();
        }

        /// <summary>
        /// Defines behavior to be executed during the FixedUpdate phase of the game loop within the state.
        /// </summary>
        /// <remarks>
        /// This method is intended to be overridden by derived classes to implement state-specific physics logic
        /// or other actions that should occur during the FixedUpdate cycle. It serves as a hook for adding
        /// functionality that relies on consistent updates tied to the physics engine.
        /// </remarks>
        protected virtual void OnFixedUpdate()
        {
        }

        /// <summary>
        /// Performs necessary checks to evaluate certain conditions within the player's current state.
        /// </summary>
        /// <remarks>
        /// This method is often overridden in derived states to implement specific condition checks pertinent
        /// to that state. Typical checks might include verifying if the player is grounded, touching a wall, or other
        /// relevant state-specific conditions. The base implementation serves as an entry point, ensuring common
        /// checks are applied across all states. It will be called at FixedUpdate and upon the first entry.
        /// </remarks>
        protected virtual void OnDoChecks()
        {
        }

        /// <summary>
        /// Defines behavior for updating the animator during the state execution.
        /// </summary>
        /// <remarks>
        /// This method serves as a hook for derived classes to implement state-specific animator updates.
        /// It allows adjusting animation parameters or triggering animations based on the current state or its logic.
        /// It will be executed after OnUpdate.
        /// </remarks>
        protected virtual void OnUpdateAnimator()
        {
        }

        /// <summary>
        /// Executes actions triggered by animation events within the current state.
        /// </summary>
        /// <remarks>
        /// This method is invoked when an animation trigger event occurs. It allows the current state
        /// to respond to specific animation events by defining additional behavior in overriding methods.
        /// Derived classes can implement custom logic to handle the event as needed.
        /// </remarks>
        public virtual void OnAnimationTrigger()
        {
        }

        public virtual void OnDisable()
        {
            
        }

        /// <summary>
        /// Called when the animation completes its sequence.
        /// </summary>
        /// <remarks>
        /// Marks the animation process as finished by setting the corresponding flag
        /// and allows derived classes to implement additional behavior upon animation completion.
        /// This method is commonly used in state transitions or animation-driven processes.
        /// </remarks>
        public virtual void OnAnimationFinishTrigger()
        {
            is_animator_finished_ = true;
        }

        public bool CheckAnimatorTrigger()
        {
            return is_animator_finished_;
        }

        public virtual void OnDrawGizmos()
        {
        }
    }
}