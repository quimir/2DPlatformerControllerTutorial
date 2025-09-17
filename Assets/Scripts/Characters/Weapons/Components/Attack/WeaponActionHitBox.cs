using System;
using Characters.Core;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;

namespace Characters.Weapons.Components.Attack
{
    public class WeaponActionHitBox : WeaponComponent<WeaponActionHitBoxData>
    {
        private WeaponAnimationHitBox hit_box_;
    
        // 事件类型改变
        public event Action<CharacterCore> OnDetectedCharacter;

        private ActionApplyBuffs apply_buffs_;
        
        private ProjectileWeaponComponent projectile_weapon_component_;

        protected override void Start()
        {
            base.Start();
            hit_box_ = GetComponentInChildren<WeaponAnimationHitBox>();
            apply_buffs_ = GetComponent<ActionApplyBuffs>();
            hit_box_.OnHit += HandleAttack;
            projectile_weapon_component_ = GetComponent<ProjectileWeaponComponent>();
            if (projectile_weapon_component_)
            {
                projectile_weapon_component_.OnProjectileHit += HandleAttack;
            }
            
        }
        
        private void HandleAttack(CharacterCore core)
        {
            int other_layer_as_mask = 1 << core.transform.root.gameObject.layer;
            if ((weapon_data_.DetectionMask.value & other_layer_as_mask) != 0)
            {
                if (apply_buffs_)
                {
                    apply_buffs_.ApplyBuffs(core);
                }
                OnDetectedCharacter?.Invoke(core);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            hit_box_.OnHit -= HandleAttack;
            if (projectile_weapon_component_)
            {
                projectile_weapon_component_.OnProjectileHit -= HandleAttack;
            }
        }
    }
}