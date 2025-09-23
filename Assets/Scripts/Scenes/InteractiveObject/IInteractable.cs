namespace Scenes.InteractiveObject
{
    public interface IInteractable
    {
        /// <summary>
        /// Indicates whether the object can currently be interacted with.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if the object is in an interactive state; otherwise, <c>false</c>.
        /// This property is typically used to determine eligibility for triggering actions
        /// or displaying associated user interface elements.
        /// </value>
        public bool IsInteractive { get; }

        /// <summary>
        /// Executes the action associated with the interactable object.
        /// This action is triggered when an interaction occurs with an object implementing the <see cref="IInteractable"/> interface.
        /// The behavior of this method should be defined by the specific class implementing the interface.
        /// </summary>
        void TriggerAction();
    }
}
