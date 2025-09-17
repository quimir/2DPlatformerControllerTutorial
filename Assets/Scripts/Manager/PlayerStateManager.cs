using System;
using Characters.Buff;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Core.CoreComponent;
using ExTools;
using UnityEngine;

namespace Manager
{
    public class PlayerStateManager : SingletonMonoBehaviour<PlayerStateManager>
    {
        public GameObject player_object_;
        
        private CharacterCore player_core_;

        protected override void OnAwake()
        {
            base.OnAwake();
            if (!player_object_)
            {
                player_object_ = GameObject.FindGameObjectWithTag("Player");
            }
        }

        private void Start()
        {
            player_core_=player_object_.GetComponentInChildren<CharacterCore>();
            player_core_.GetCharacterComponent<CharacterHealthComponent>().OnTakeDamage+= OnPlayerHealthEvent;
        }

        private void OnPlayerHealthEvent(EffectContext obj)
        {
            PlayerPropertyUIManager.Instance.OnPlayerHealthEvent(player_core_.GetCharacterComponent<CharacterHealthComponent>());
        }

        private void OnDisable()
        {
            if (player_core_)
            {
                if (player_core_.TryGetCharacterComponent<CharacterHealthComponent>(out var health_component))
                {
                    health_component.OnTakeDamage -= OnPlayerHealthEvent;
                }
            }
        }
    }
}
