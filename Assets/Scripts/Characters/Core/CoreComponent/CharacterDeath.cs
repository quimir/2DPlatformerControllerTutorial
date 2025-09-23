using System;
using Characters.Buff.EffectData;
using Characters.Interfaces;

namespace Characters.Core.CoreComponent
{
    public class CharacterDeath:CharacterComponent
    {
        private IDamageable component;

        protected virtual void Start()
        {
            if (character_core_.TryGetCharacterComponent<IDamageable>(out var damageable))
            {
                component = damageable;
                component.OnDeath += OnCharacterDeath;
            }
        }

        protected virtual void OnCharacterDeath(EffectContext obj)
        {
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (character_core_.TryGetCharacterComponent<IDamageable>(out var damageable))
            {
                component.OnDeath -= OnCharacterDeath;       
            }
        }
    }
}