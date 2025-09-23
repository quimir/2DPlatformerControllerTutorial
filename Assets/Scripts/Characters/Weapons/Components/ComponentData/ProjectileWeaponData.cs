using System;
using System.Collections.Generic;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Components.ComponentData.EditorData;

namespace Characters.Weapons.Components.ComponentData
{
    public class ProjectileWeaponData:WeaponSingleComponentData<ProjectileComponentData>
    {
        public override Type ComponentDependencyType => typeof(ProjectileWeaponComponent);

        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            var list=new List<Type>(base.GetRequiredDataDependencies());
            if (base_data_.EnableCharging)
            {
                list.Add(typeof(WeaponChargeData));
            }
            
            list.Add(typeof(ComponentDataApplyBuffs));

            if (base_data_.EffectPayload)
            {
                if (base_data_.EffectPayload.EnableAudio)
                {
                    list.Add(typeof(WeaponAudioData));
                }

                if (base_data_.EffectPayload.EnableHitShake)
                {
                    list.Add(typeof(WeaponAttackCameraShakeData));
                }
                
                list.Add(typeof(WeaponDamageData));
            }

            return list;
        }

        public override List<ValidationResult> OnValidate()
        {
            var list = new List<ValidationResult>();

            if (!base_data_.ProjectilePrefab)
            {
                var prefab = new ValidationResult("警告，目前没有配置飞行物预制体", ValidationLevel.Warning);
                list.Add(prefab);
            }

            if (!base_data_.ProjectileData)
            {
                var projectile_data=new ValidationResult("警告，目前没有配置飞行物数据", ValidationLevel.Warning);
                list.Add(projectile_data);
            }

            if (!base_data_.EffectPayload)
            {
                var effect_pay = new ValidationResult("警告，目前没有配置伤害源", ValidationLevel.Warning);
                list.Add(effect_pay);
            }

            return list;
        }
    }
}