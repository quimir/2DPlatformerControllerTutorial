using System;

namespace Characters.Core.CoreComponent
{
    public class CharacterDeath:CharacterComponent
    {
        private CharacterHealthComponent component;

        private void Start()
        {
            component=character_core_.GetCharacterComponent<CharacterHealthComponent>();
            component.OnDeath += OnCharacterDeath;
        }

        private void OnCharacterDeath()
        {
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            component.OnDeath -= OnCharacterDeath;       
        }
    }
}