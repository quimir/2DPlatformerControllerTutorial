using System;
using Characters.Core;
using Characters.Interfaces;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using ExTools;
using UnityEngine;

namespace Characters.Weapons.Components.Attack
{
    public class WeaponActionHitBox : WeaponComponent<WeaponActionHitBoxData>
    {
        private WeaponAnimationHitBox hit_box_;

        private PseudoRandomCriticalSystem pseudo_random_critical_system_;

        protected override void Start()
        {
            base.Start();
            hit_box_ = GetComponentInChildren<WeaponAnimationHitBox>();
            hit_box_.OnHit += HandleAttack;
            pseudo_random_critical_system_ =
                new PseudoRandomCriticalSystem(weapon_data_.MeleeEffectPayload.CriticalChance);
        }

        private void HandleAttack(CharacterCore core)
        {
            var other_layer_as_mask = 1 << core.transform.root.gameObject.layer;
            if ((weapon_data_.DetectionMask.value & other_layer_as_mask) != 0)
            {
                var hit_point = core.transform.position;
                var hit_object = core.RootGameObject;
                var is_crit = pseudo_random_critical_system_.TryCritical();
                var is_hit = !core.TryGetCharacterComponent<IDamageable>(out var damageable) ||
                             !damageable.IsInvincible;

                var hit_result = new HitResult(weapon_, weapon_data_.MeleeEffectPayload, character_core_, core,
                    hit_point,
                    hit_object, null, is_crit, is_hit, weapon_.CurrentAttackCounter);

                weapon_.ApplyExistingCooldown(weapon_data_.MeleeEffectPayload
                    .damage_contexts[weapon_.CurrentAttackCounter].CooldownTime);
                
                weapon_.InitiateHit(hit_result);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (hit_box_) hit_box_.OnHit -= HandleAttack;

            pseudo_random_critical_system_.ResetCounter();
        }
    }
}