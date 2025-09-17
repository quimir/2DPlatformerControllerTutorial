using System;
using System.Collections.Generic;
using Characters.Data.States;
using NativeSerializableDictionary;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public enum StatType
    {
        MaxHealth,
        MaxStamina,
        Defense,
        DamageReduction,
        EffectImmunityRate,
        InvincibleTime,
        Blinks
    }

    public class CharacterStatsComponent : CharacterComponent
    {
        [SerializeField] private CharacterStatsData statsDataTemplate;
        public CharacterStatsData StatsDataTemplate => statsDataTemplate;

        // 使用字典方便通过枚举来查询属性
        [SerializeField]private SerializableDictionary<StatType, CharacterAttribute> _attributes = new();

        public int Level { get; private set; } // 等级可以单独管理
        
        public bool IsInvincible { get; private set; }

        protected override void OnAwake()
        {
            base.OnAwake();
            if (statsDataTemplate != null)
            {
                InitializeAttributes(statsDataTemplate);
            }
        }

        public void InitializeAttributes(CharacterStatsData data)
        {
            Level = data.Level;
            IsInvincible = data.IsInvincible;

            _attributes.Add(StatType.MaxHealth, new CharacterAttribute(data.BaseHealth));
            _attributes.Add(StatType.MaxStamina, new CharacterAttribute(data.BaseStamina));
            _attributes.Add(StatType.Defense, new CharacterAttribute(data.BaseDefense));
            _attributes.Add(StatType.DamageReduction, new CharacterAttribute(data.BaseDamageReduction));
            _attributes.Add(StatType.EffectImmunityRate, new CharacterAttribute(data.BaseEffectImmunityRate));
            _attributes.Add(StatType.InvincibleTime,new CharacterAttribute(data.InvincibleTime));
            _attributes.Add(StatType.Blinks,new CharacterAttribute(data.Blinks));

            // 初始化完成后，通知其他需要依赖属性的组件
            // 例如，HealthComponent 需要根据 MaxHealth.FinalValue 来设置当前生命值
        }

        public CharacterAttribute GetAttribute(StatType type)
        {
            _attributes.TryGetValue(type, out var attribute);
            return attribute;
        }

        // 提供一个方便的接口直接获取最终值
        public float GetStatValue(StatType type)
        {
            if (_attributes.TryGetValue(type, out var attribute))
            {
                return attribute.FinalValue;
            }
            return 0f;
        }
    }
}