using System;
using Characters.Weapons.Components.ComponentData;
using UnityEngine;

namespace Characters.Weapons.Components.AIPriority
{
    public class AIWeaponDecisionData : WeaponComponentData
    {
        public override Type ComponentDependencyType => typeof(AIWeaponDecisionComponent);
        
        [Header("AI 决策核心数据")]
        [Tooltip("攻击的冷却时间")]
        public float Cooldown = 2f;
    
        [Tooltip("攻击范围与形状定义")]
        public AttackRangeData RangeData;

        [Tooltip("定义此攻击被打断的“难度”。新的攻击优先级必须高于 (当前攻击优先级 + 此阈值) 才能打断。")]
        [Range(1,100)]
        public int InterruptionThreshold = 5;

        [Tooltip("动态优先级配置")]
        public AIPriorityData PriorityData;
    }
}
