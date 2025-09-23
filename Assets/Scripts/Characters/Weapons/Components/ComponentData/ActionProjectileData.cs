using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Data;
using Sirenix.OdinInspector;
using UnityEngine;
using ValidationLevel = Characters.Weapons.Components.ComponentData.EditorData.ValidationLevel;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public enum ProjectileFireCondition
    {
        [Tooltip("总是发射")] Always,
        [Tooltip("按记录发射")] Chance,
        [Tooltip("当角色拥有特定Buff标签时发射")] OnState
    }
    
    [Serializable]
    public enum ProjectileTriggerEvent
    {
        [Tooltip("在攻击动画开始时就发出")]OnAttackStart,
        [Tooltip("在近战攻击命中敌人时")]OnHitTarget
    }

    [Serializable]
    public class ActionProjectileData : WeaponComponentData
    {
        public override Type ComponentDependencyType => typeof(ActionProjectileComponent);

        [Header("发射条件")] [Tooltip("配置飞行物的发射条件")]
        public ProjectileFireCondition FireCondition = ProjectileFireCondition.Always;

        [Tooltip("如果条件是'Chance'，这里是发射的几率 (0到1)")] [Range(0f, 1f)]
        public float FireChance = 1f;

        [Tooltip("如果条件是'OnState'，角色必须拥有这个Buff标签才会发射")] [ShowIf("FireCondition", ProjectileFireCondition.OnState)]
        public string RequiredBuffTag;
        
        [Header("触发设置")] [Tooltip("决定飞行物在那个时间点被发射")]
        public ProjectileTriggerEvent TriggerEvent = ProjectileTriggerEvent.OnAttackStart;
        
        public ProjectileComponentData ProjectileComponentData;

        public override List<ValidationResult> OnValidate()
        {
            var list=new List<ValidationResult>();
            if (!ProjectileComponentData.ProjectilePrefab)
            {
                list.Add(new ValidationResult("警告，没有配置预制件",ValidationLevel.Warning));
            }

            if (!ProjectileComponentData.ProjectileData)
            {
                list.Add(new ValidationResult("警告，没有配置飞行物数据",ValidationLevel.Warning));
            }

            if (!ProjectileComponentData.EffectPayload)
            {
                list.Add(new ValidationResult("警告，没有配置飞行物的数据源",ValidationLevel.Warning));
            }
            
            return list;
        }
    }
}