using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using UnityEngine;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "InvincibilityCreateBuffModule", menuName = "Characters/BuffBaseModule/CreateInvincibility")]
    public class InvincibilityCreateBuffModule : BuffBaseModule
    {
        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            var blink_component = buff_info.Target.GetCharacterComponent<CharacterBlinkComponent>();

            if (blink_component)
            {
                var stats = buff_info.Target.GetCharacterComponent<CharacterStatsComponent>();
                if (stats)
                {
                    int blinks = (int)stats.GetStatValue(StatType.Blinks);
                
                    // Buff的持续时间应该由BuffData决定，但闪烁效果的参数可以读取角色属性
                    blink_component.StartBlinking(buff_info.BuffData.Duration, blinks);
                }
            }
        }
    }
}
