using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using UnityEngine;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "InvincibilityRemoveBuffModule", menuName = "Characters/BuffBaseModule/RemoveInvincibility")]
    public class InvincibilityRemoveBuffModule : BuffBaseModule
    {
        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            var blink_component = buff_info.Target.GetCharacterComponent<CharacterBlinkComponent>();
            
            if (blink_component)
            {
                blink_component.StopBlinking();
            }
        }
    }
}
