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

        void ProcessEffect(EffectContext context);
    }
}
