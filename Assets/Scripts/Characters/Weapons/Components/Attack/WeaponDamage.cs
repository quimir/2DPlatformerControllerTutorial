using System;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Interfaces;
using Characters.Weapons.Components.ComponentData;
using ExTools;
using Manager;
using UnityEngine;

namespace Characters.Weapons.Components.Attack
{
    public class WeaponDamage : WeaponComponent<WeaponDamageData>
    {
        private WeaponActionHitBox hit_box_;
        
        public event Action<CharacterCore> OnDamageDealt;
        public event Action<CharacterCore> OnHitInvincible;

        private PseudoRandomCriticalSystem pseudo_random_critical_system_;

        protected override void Start()
        {
            base.Start();
            hit_box_ = GetComponent<WeaponActionHitBox>();
            hit_box_.OnDetectedCharacter += HandleDetectCharacter;
            pseudo_random_critical_system_ = new PseudoRandomCriticalSystem(weapon_data_.CriticalChance);
        }

        private void HandleDetectCharacter(CharacterCore core)
        {
            if (core.TryGetCharacterComponent<IDamageable>(out var comp))
            {
                if (comp.IsInvincible)
                {
                    OnHitInvincible?.Invoke(core);
                    return;
                }
                var is_crit = pseudo_random_critical_system_.TryCritical();
                var base_damage = weapon_data_.BaseData[weapon_.CurrentAttackCounter].Amount;
                var crit_chance = weapon_data_.CriticalMultiplier;

                var damage_context = new DamageEffectContext(character_core_, core, base_damage, crit_chance, is_crit,
                    weapon_data_.EffectSourceType);

                comp.ProcessEffect(damage_context);

                // 先触发结算再生成效果
                if (weapon_data_.BaseData[weapon_.CurrentAttackCounter].DamageEffect)
                    GameObjectInstanceManager.Instance.CreateGameObjectInstance(weapon_data_.BaseData[weapon_.CurrentAttackCounter].DamageEffect,
                        core.RootGameObject.transform.position, Quaternion.Euler(0, 0, 360f));
                
                weapon_.SetWeaponCoolTime(weapon_data_.BaseData[weapon_.CurrentAttackCounter].Cooldown);
                OnDamageDealt?.Invoke(core);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            hit_box_.OnDetectedCharacter -= HandleDetectCharacter;
        }
    }
}