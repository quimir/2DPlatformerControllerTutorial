using System;
using System.Collections.Generic;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Data;
using UnityEngine;
using ValidationLevel = Characters.Weapons.Components.ComponentData.EditorData.ValidationLevel;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class WeaponActionHitBoxData : WeaponSingleComponentData<WeaponAttackActionHitBox>
    {
        [SerializeField] [Tooltip("可进入判定的图层也即可受到攻击的图层")]
        private LayerMask detection_mask_;

        public LayerMask DetectionMask => detection_mask_;
        
        [Tooltip("攻击数据源")] public EffectPayload_SO MeleeEffectPayload; 
        public override Type ComponentDependencyType => typeof(WeaponActionHitBox);
        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            var list = new List<Type>
            {
                typeof(WeaponDamageData),
                typeof(ComponentDataApplyBuffs)
            };

            if (MeleeEffectPayload)
            {
                if (MeleeEffectPayload.EnableAudio)
                {
                    list.Add(typeof(WeaponAudioData));
                }

                if (MeleeEffectPayload.EnableHitShake)
                {
                    list.Add(typeof(WeaponAttackCameraShakeData));
                }
            }
            
            return list;
        }

        public override List<ValidationResult> OnValidate()
        {
            List<ValidationResult> list = new List<ValidationResult>();
            if (!MeleeEffectPayload)
            {
                var hit_box_event = new ValidationResult("警告，没有还没有配置攻击数据源", ValidationLevel.Warning);
                list.Add(hit_box_event);
            }

            return list;
        }
    }
}