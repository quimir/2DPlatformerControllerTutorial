using Characters.Core;

namespace Characters.Buff.EffectData
{
    public enum EffectSourceType
    {
        /// <summary>
        /// 默认类型
        /// </summary>
        kNone,
        /// <summary>
        /// 直接伤害类型
        /// </summary>
        kDirectHit,
        /// <summary>
        /// 持续伤害类型
        /// </summary>
        kDamageOverTime,
        /// <summary>
        /// 增益类型
        /// </summary>
        kHealing,
        /// <summary>
        /// 系统/其他类型（剧情杀或者剧情直接扣血）
        /// </summary>
        kSystem
    }

    /// <summary>
    /// Represents the context for a character effect, providing information about the source, target, and type of the effect.
    /// </summary>
    public abstract class EffectContext
    {
        /// <summary>
        /// Represents the source entity responsible for initiating the effect.
        /// Typically corresponds to the character or object that triggered the effect.
        /// </summary>
        public CharacterCore Source { get; }

        /// <summary>
        /// Represents the target entity affected by the effect.
        /// Typically corresponds to the character or object that is the recipient of the effect.
        /// </summary>
        public CharacterCore Target { get; }

        /// <summary>
        /// Defines the type of source responsible for initiating an effect, such as direct hits, damage over time, healing, or system-generated effects.
        /// </summary>
        public EffectSourceType SourceType { get; protected set; }
        protected EffectContext(CharacterCore source, CharacterCore target,EffectSourceType sourceType = EffectSourceType.kNone)
        {
            Source = source;
            Target = target;
            SourceType=sourceType;
        }
    }
}