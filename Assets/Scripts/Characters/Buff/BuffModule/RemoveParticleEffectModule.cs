using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using UnityEngine;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "New Remove Particle Effect Module", menuName = "Characters/BuffModules/RemoveParticleEffect")]
    public class RemoveParticleEffectModule : BuffBaseModule
    {
        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            if (!buff_info.Target)
            {
                return;
            }

            if (buff_info.Target.TryGetCharacterComponent<CharacterEffectHandler>(out var effect_handler))
            {
                effect_handler.RemoveContinuousEffect(buff_info.BuffData.Id);
            }
        }
    }
}
