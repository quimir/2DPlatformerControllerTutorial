using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using UnityEngine;
using UnityTimer;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "New BuffModuleKnockback", menuName = "Characters/BuffBaseModule/BuffModuleKnockback")]
    public class BuffBaseModuleKnockback : BuffBaseModule
    {
        [Tooltip("击退力度")] public float KnockBackForce = 10f;
        [Tooltip("击退的模式")] public ForceMode2D ForceMode;

        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            if (buff_info.Target.TryGetCharacterComponent<CharacterKnockBack>(out var comp))
            {
                // 计算击退方向
                var source_position = buff_info.Source.transform.position;
                var target_position = buff_info.Target.transform.position;

                var knockback_direction = (target_position - source_position).normalized;

                comp.KnockBack(knockback_direction, KnockBackForce, ForceMode);
            }
        }
    }
}