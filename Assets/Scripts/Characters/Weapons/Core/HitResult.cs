using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Weapons.Data;
using UnityEngine;

namespace Characters.Weapons.Core
{
    public struct HitResult
    {
        /// <summary>
        /// Represents the weapon that is the source of the hit event within the combat system.
        /// </summary>
        /// <remarks>
        /// This property identifies the weapon responsible for causing the hit. It can be used to apply specific effects
        /// or determine interactions related to the weapon used during an attack sequence or gameplay event handling.
        /// </remarks>
        public WeaponBase SourceWeapon { get; set; }

        /// <summary>
        /// Represents the payload data associated with a hit event within the combat system.
        /// </summary>
        /// <remarks>
        /// This property encapsulates the effect data, such as damage contexts, critical chance, critical multiplier,
        /// audio effects, and visual effects that should be applied when a hit occurs. It enables customization and
        /// execution of specific gameplay behaviors during a hit event, such as applying damage, triggering hit effects,
        /// and handling camera shake or sound effects.
        /// </remarks>
        public EffectPayload_SO Payload { get; set; }

        /// <summary>
        /// Represents the character that initiated the hit event in the combat system.
        /// </summary>
        /// <remarks>
        /// This property identifies the source character responsible for triggering the hit. It is crucial for determining
        /// interactions or effects attributed to the initiating character, such as damage calculation or special effects
        /// applied during combat sequences.
        /// </remarks>
        public CharacterCore Source { get; set; }

        /// <summary>
        /// Represents the target character that is impacted by the hit event within the combat system.
        /// </summary>
        /// <remarks>
        /// This property identifies the character receiving the effect of the hit. It is used to determine
        /// interactions specific to the target, such as applying buffs, triggering abilities, or handling
        /// damage and status effects as a result of the hit.
        /// </remarks>
        public CharacterCore Target { get; set; }

        /// <summary>
        /// Represents the specific position in 3D space where the hit event occurred.
        /// </summary>
        /// <remarks>
        /// This property provides the exact coordinates of the impact during a hit event, expressed as a vector. It can be
        /// utilized to spawn visual or sound effects, calculate damage distribution based on location, or track hit data
        /// for analytics or gameplay purposes.
        /// </remarks>
        public Vector3 HitPosition { get; set; }

        /// <summary>
        /// Represents the game object that serves as the target of the hit in the combat system or interaction.
        /// </summary>
        /// <remarks>
        /// This property identifies the specific object hit as a result of an action, impact, or event. It can be used to
        /// determine actions or reactions relevant to the target object during gameplay, such as applying effects or triggering responses.
        /// </remarks>
        public GameObject TargetObject { get; set; }

        /// <summary>
        /// Represents the game object that initiated or caused the hit event.
        /// </summary>
        /// <remarks>
        /// This property typically refers to the source or instigator responsible for triggering the hit.
        /// It is useful for identifying interactions or applying effects caused by specific objects during combat scenarios or gameplay logic.
        /// </remarks>
        public GameObject HitInstigator { get; set; }

        /// <summary>
        /// Indicates whether the hit instance represents a critical hit within the combat system.
        /// </summary>
        /// <remarks>
        /// When set to true, this property signifies that the current hit qualifies as a critical hit,
        /// applying additional effects such as increased damage or specialized behaviors. It is used
        /// in calculations, audio effects, and impact processing to differentiate between normal and
        /// critical interactions during gameplay events.
        /// </remarks>
        public bool IsCritical { get; set; }

        /// <summary>
        /// Indicates whether a hit event has occurred during an interaction or combat sequence.
        /// </summary>
        /// <remarks>
        /// This property signifies the success of an attempted action, such as an attack or skill. A value of true
        /// represents a successful hit, while false indicates a miss or failure. It is commonly used to assess the result
        /// of combat interactions and update gameplay states accordingly.
        /// </remarks>
        public bool IsHit { get; set; }

        /// <summary>
        /// Represents the index used to reference specific attack-related data within the payload of a hit event.
        /// </summary>
        /// <remarks>
        /// This property is used to access details about the attack from the associated payload. It can include information
        /// such as damage values, critical hit properties, and other contextual data related to the executed attack.
        /// The index ensures that the appropriate data within the payload is utilized during various calculations
        /// or event-driven logic in the combat system.
        /// </remarks>
        public int AttackDataIndex { get; set; }

        /// <summary>
        /// Indicates whether the hit was successfully blocked by a defensive action or mechanism.
        /// </summary>
        /// <remarks>
        /// This property reflects the outcome of a block attempt during an interaction, such as shielding or parrying.
        /// When set to <c>true</c>, it implies that the intended blocking mechanism prevented the hit from causing damage
        /// or effects to the target. This is commonly used in combat systems to determine if an attack was negated by a block.
        /// </remarks>
        public bool IsBlocked { get; set; }

        /// <summary>
        /// Indicates whether the target successfully dodged the hit.
        /// </summary>
        /// <remarks>
        /// This property identifies if the target avoided the hit through a dodge action.
        /// When set to <c>true</c>, it typically means the character was in a dodging state at the time of the attack,
        /// nullifying the impact of the hit.
        /// </remarks>
        public bool IsDodged { get; set; }

        /// <summary>
        /// Indicates whether the hit was successfully parried.
        /// </summary>
        /// <remarks>
        /// This property is set to true if the hit was perfectly parried during combat, preventing damage or other effects.
        /// It is typically determined by evaluating the timing and positioning related to the parry mechanic.
        /// </remarks>
        public bool IsParried { get; set; }
        
        public HitResult(WeaponBase source_weapon,EffectPayload_SO payload, CharacterCore source, CharacterCore target, Vector3 hitPosition,
            GameObject targetObject, GameObject hitInstigator, bool isCritical,bool is_hit,int attackDataIndex)
        {
            SourceWeapon = source_weapon;
            Payload = payload;
            Source = source;
            Target = target;
            HitPosition = hitPosition;
            TargetObject = targetObject;
            HitInstigator = hitInstigator;
            IsCritical = isCritical;
            IsHit = is_hit;
            AttackDataIndex = attackDataIndex;

            IsBlocked = false;
            IsDodged = false;
            IsParried = false;
        }
    }
}