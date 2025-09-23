using System;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Core;
using Characters.Weapons.ProjectileWeapon;
using ExTools;
using Manager;
using UnityEngine;
using ProjectileTriggerEvent = Characters.Weapons.Components.ComponentData.ProjectileTriggerEvent;

namespace Characters.Weapons.Components
{
    public class ActionProjectileComponent : WeaponComponent<ActionProjectileData>
    {
        private CharacterBuffHandler buff_handler_;

        protected override void Start()
        {
            base.Start();

            if (character_core_.TryGetCharacterComponent<CharacterBuffHandler>(out var buff_handler))
                buff_handler_ = buff_handler;
        }

        protected override void HandleEnter()
        {
            base.HandleEnter();

            if (weapon_data_.TriggerEvent ==
                ProjectileTriggerEvent.OnAttackStart)
                AttemptFireProjectile();
        }

        private void AttemptFireProjectile()
        {
            var config = weapon_data_;
            var shouldFire = false;

            switch (config.FireCondition)
            {
                case ProjectileFireCondition.Always:
                    shouldFire = true;
                    break;
                case ProjectileFireCondition.Chance:
                    shouldFire = UnityEngine.Random.value <= config.FireChance;
                    break;
                case ProjectileFireCondition.OnState:
                    if (buff_handler_ != null && !string.IsNullOrEmpty(config.RequiredBuffTag))
                        shouldFire = buff_handler_.HasBuffWithTag(config.RequiredBuffTag);
                    break;
            }

            if (shouldFire) FireProjectile();
        }

        private void FireProjectile()
        {
            var fire_point = transform.root;

            var weapon_config = weapon_data_;

            var projectile_instance = GameObjectInstanceManager.Instance.CreateGameObjectInstance(
                weapon_config.ProjectileComponentData.ProjectilePrefab,
                fire_point.position +
                new Vector3(1 * character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection, 0, 0),
                Quaternion.identity);

            if (!projectile_instance.TryGetComponent<IProjectile>(out var component)) return;

            component.Launch(weapon_config.ProjectileComponentData, weapon_,
                weapon_config.ProjectileComponentData.AmmoTypeData, weapon_data_.ProjectileComponentData.EffectPayload, 0f,
                character_core_.GetCharacterComponent<CharacterMovement>().FacingDirection,
                weapon_config.ProjectileComponentData.ProjectilePrefab);
        }
    }
}