using System;
using Characters.Buff.EffectData;

namespace Characters.Interfaces
{
    /// <summary>
    /// Provides functionality for objects that can receive and process damage or effects.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// Gets a value indicating whether the object is invincible.
        /// </summary>
        /// <remarks>
        /// Objects that implement this property and return true are immune to damage or effects,
        /// meaning they cannot be negatively impacted by external sources.
        /// This property is particularly useful for managing temporary invincibility states
        /// or permanent immunity in gameplay mechanics.
        /// </remarks>
        bool IsInvincible { get; }

        /// <summary>
        /// Processes the effect applied to the object implementing the IDamageable interface,
        /// such as damage, buffs, or other gameplay effects. This method handles effects based
        /// on their type, context, and source.
        /// </summary>
        /// <param name="context">The context containing information about the effect, including its source,
        /// target, and type.</param>
        void ProcessEffect(EffectContext context);

        /// <summary>
        /// Event triggered when the object implementing the <see cref="IDamageable"/> interface is considered "dead."
        /// </summary>
        /// <remarks>
        /// This event is typically invoked when the object reaches a state where it is no longer viable,
        /// often due to depletion of health or other critical factors. Subscribers to this event
        /// can execute actions such as cleanup, triggering UI updates, spawning effects, or altering game state.
        /// The event provides an <see cref="EffectContext"/> parameter, which contains information regarding
        /// the cause of death, such as the source of the effect and the entity affected.
        /// </remarks>
        public event Action<EffectContext> OnDeath;

        /// <summary>
        /// Occurs when the object receives damage or is affected by an effect.
        /// </summary>
        /// <remarks>
        /// This event is triggered whenever the object processes incoming damage or effects.
        /// It provides a mechanism to notify listeners about the occurrence of such events,
        /// allowing for custom responses or interactions, such as updating health values,
        /// displaying visual feedback, or applying additional logic based on the effect context.
        /// Listeners can subscribe to this event to handle custom behaviors when the object is affected.
        /// </remarks>
        public event Action<EffectContext> OnTakeDamage;
    }
}
