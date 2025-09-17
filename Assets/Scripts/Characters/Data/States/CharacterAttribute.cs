using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Characters.Data.States
{
    [Serializable]
    public class CharacterAttribute
    {
        public float BaseValue;

        // 使用只读集合暴露给外部，防止外部直接修改列表
        public readonly ReadOnlyCollection<AttributeModifier> Modifiers;
        private readonly List<AttributeModifier> modifiers;

        // 最终值，可以缓存起来，仅在修改时重新计算
        private float _lastFinalValue;
        private bool _isDirty = true;

        public float FinalValue
        {
            get
            {
                if (_isDirty)
                {
                    _lastFinalValue = CalculateFinalValue();
                    _isDirty = false;
                }

                return _lastFinalValue;
            }
        }

        public CharacterAttribute(float baseValue = 0)
        {
            BaseValue = baseValue;
            _lastFinalValue = BaseValue;
            modifiers = new List<AttributeModifier>();
            Modifiers = modifiers.AsReadOnly();
        }

        public void AddModifier(AttributeModifier mod)
        {
            _isDirty = true;
            modifiers.Add(mod);
            modifiers.Sort((a, b) => a.Order.CompareTo(b.Order)); // 保持排序
        }

        public bool RemoveModifier(AttributeModifier mod)
        {
            if (modifiers.Remove(mod))
            {
                _isDirty = true;
                return true;
            }

            return false;
        }

        public bool RemoveAllModifiersFromSource(object source)
        {
            int numRemoved = modifiers.RemoveAll(mod => mod.Source == source);
            if (numRemoved > 0)
            {
                _isDirty = true;
                return true;
            }

            return false;
        }

        private float CalculateFinalValue()
        {
            var finalValue = BaseValue;
            float percentAddSum = 0;

            for (var i = 0; i < modifiers.Count; i++)
            {
                AttributeModifier mod = modifiers[i];
                if (mod.Type == AttributeModifierType.Flat)
                {
                    finalValue += mod.Value;
                }
                else if (mod.Type == AttributeModifierType.PercentAdd)
                {
                    percentAddSum += mod.Value;
                }
                else if (mod.Type == AttributeModifierType.PercentMult)
                {
                    // 先结算所有Flat和PercentAdd
                    finalValue *= 1 + percentAddSum;
                    percentAddSum = 0; // 清零，防止重复计算

                    // 再应用乘法
                    finalValue *= 1 + mod.Value;
                }
            }

            // 应用最后的PercentAdd
            finalValue *= 1 + percentAddSum;

            return (float)Math.Round(finalValue, 4);
        }
    }
}