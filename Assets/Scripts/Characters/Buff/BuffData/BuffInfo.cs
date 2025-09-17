using System;
using Characters.Core;
using UnityEngine;

namespace Characters.Buff.BuffData
{
    /// <summary>
    /// Represents information about a buff applied to a character within the game.
    /// This class encapsulates the properties and state of a buff, including its source, target, duration, and stack count.
    /// </summary>
    [Serializable]
    public class BuffInfo
    {
        /// <summary>
        /// A static counter used to assign unique instance IDs to each created buff application,
        /// ensuring every instance of a buff is uniquely identifiable and traceable.
        /// </summary>
        private static ulong next_instance_id_=1;
        
        /// <summary>
        /// Represents the unique instance identifier for this specific application of a buff.
        /// This ensures that each buff application can be tracked and removed individually,
        /// regardless of its source or type.
        /// </summary>
        public ulong InstanceId { get; }
        /// <summary>
        /// Represents the underlying data or template defining the characteristics of a buff.
        /// This property encapsulates the fundamental attributes and behavior of the buff,
        /// such as its name, description, duration, stack limits, and other related properties.
        /// </summary>
        public BuffBaseData BuffData { get; }

        /// <summary>
        /// Refers to the originating character or entity responsible for applying a buff.
        /// This property identifies the buff's source, which could be used for effects that rely on
        /// interactions or connections between the source and the target entity.
        /// </summary>
        public CharacterCore Source { get; }

        /// <summary>
        /// Represents the recipient or entity intended to be affected by the Buff.
        /// This property specifies the character or entity that the Buff is applied to,
        /// enabling targeted effects and interactions specific to the Buff's purpose.
        /// </summary>
        public CharacterCore Target { get; } 

        /// <summary>
        /// Represents the current number of stacks of a buff applied to a target entity.
        /// This value determines the effective intensity or cumulative effects of the buff,
        /// constrained by the maximum stack limit defined in the associated buff data.
        /// </summary>
        public int CurStack { get; set; } = 1;
        /// <summary>
        /// Represents the remaining duration of a buff in seconds.
        /// This timer decreases over time and determines the lifetime of the buff.
        /// </summary>
        public float DurationTimer { get; set; }
        /// <summary>
        /// Represents the interval timer for periodic effects of a buff in seconds.
        /// This timer decreases over time and triggers the buff's tick effect when it reaches zero.
        /// It then resets to the defined tick interval specified in the buff data.
        /// </summary>
        public float TickTimer { get; set; }
        
        public BuffInfo(BuffBaseData buffData, CharacterCore source, CharacterCore target)
        {
            InstanceId = next_instance_id_++;
            
            BuffData = buffData;
            Source = source;
            Target = target;
            DurationTimer = buffData.Duration;
            TickTimer = buffData.TickTime;
        }
    }
}