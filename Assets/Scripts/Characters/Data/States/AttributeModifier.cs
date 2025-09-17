using System;

namespace Characters.Data.States
{
    [Serializable]
    public class AttributeModifier
    {
        public readonly float Value;
        public readonly AttributeModifierType Type;
        public readonly int Order;
        public readonly object Source; // 修饰符来源 (Buff, 装备, etc.)，方便调试和移除

        public AttributeModifier(float value, AttributeModifierType type, int order, object source)
        {
            Value = value;
            Type = type;
            Order = order;
            Source = source;
        }

        // 方便创建，不指定Order和Source
        public AttributeModifier(float value, AttributeModifierType type)
            : this(value, type, (int)type, null)
        {
        }
    }
}