using System;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.ComponentData;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class WeaponMovement : WeaponComponent<WeaponMovementData>
    {
        private CharacterMovement character_movement_;

        protected override void Start()
        {
            base.Start();
            character_movement_ = character_core_.GetCharacterComponent<CharacterMovement>();
            animation_event_handler_.OnStartMovement += HandleStartMovement;
            animation_event_handler_.OnStopMovement += HandleStopMovement;
        }

        private void HandleStartMovement()
        {
            var current_attack_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            character_movement_.SetVelocity(current_attack_data.Velocity, current_attack_data.Direction,
                character_movement_.FacingDirection);
        }

        private void HandleStopMovement()
        {
            character_movement_.SetVelocityZero();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            animation_event_handler_.OnStartMovement -= HandleStartMovement;
            animation_event_handler_.OnStopMovement -= HandleStopMovement;
        }
    }
}