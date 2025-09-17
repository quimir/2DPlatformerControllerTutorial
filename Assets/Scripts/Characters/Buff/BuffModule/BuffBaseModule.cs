using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using UnityEngine;

namespace Characters.Buff.BuffModule
{
    /// <summary>
    /// An abstract base class for modules handling buff effects within the game.
    /// Provides the core mechanism to apply specific buff logic, which must be implemented by derived classes.
    /// </summary>
    public abstract class BuffBaseModule : ScriptableObject
    {
        /// <summary>
        /// Applies a buff or effect to a character using the specified buff information and optional damage context.
        /// </summary>
        /// <param name="buff_info">The information regarding the buff being applied.</param>
        /// <param name="damage_info">The optional context of the effect (e.g., damage) related to the buff being applied.</param>
        public abstract void Apply(BuffInfo buff_info, EffectContext damage_info = null);
    }
}