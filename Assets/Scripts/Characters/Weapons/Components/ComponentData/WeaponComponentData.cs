using System;
using System.Collections.Generic;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using Characters.Weapons.Components.ComponentData.EditorData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    /// <summary>
    /// Represents a base data class for weapon components in the game.
    /// This class is used as a foundation for deriving specific data types that provide
    /// additional functionality or data to weapon components.
    /// </summary>
    [Serializable]
    public class WeaponComponentData
    {
        /// <summary>
        /// 武器组件的名称标识
        /// </summary>
        [SerializeField] [HideInInspector] private string name_;

        /// <summary>
        /// Represents the type of component dependency for a weapon component.
        /// This property identifies the specific component type that a given weapon component relies on
        /// to ensure proper functionality or interaction within the weapon system.
        /// </summary>
        public virtual Type ComponentDependencyType { get; protected set; }
        
        /// <summary>
        /// 获取基于当前数据配置的、可选的或有条件的组件依赖。
        /// </summary>
        /// <returns>一个包含额外依赖组件类型的列表。</returns>
        public virtual List<Type> GetConditionalDependencies()
        {
            var list=new List<Type> { ComponentDependencyType };
            return list;
        }

        public WeaponComponentData(string name = null)
        {
            name_ = string.IsNullOrWhiteSpace(name) ? GetType().Name : name;
        }

        public virtual void InitializeAttackData(int number_of_attacks)
        {
        }

        public void SetComponentName(string name = null)
        {
            name_ = string.IsNullOrWhiteSpace(name) ? GetType().Name : name;
        }

        /// <summary>
        /// 获取当前数据配置所必需的其他WeaponComponentData依赖项的类型。
        /// 这个方法是为编辑器设计的，用于自动管理数据依赖。
        /// </summary>
        /// <returns>一个包含所需依赖数据类型的 IEnumerable。</returns>
        public virtual IEnumerable<Type> GetRequiredDataDependencies()
        {
            yield break;
        }

        /// <summary>
        /// 校验此数据配置的有效性。
        /// 返回一个包含所有校验结果的列表。如果列表为null或空，则表示配置有效。
        /// </summary>
        /// <returns>一个 ValidationResult 列表</returns>
        public virtual List<ValidationResult> OnValidate()
        {
            // 默认实现，总是有效的
            return null;
        }
    }
    
    /// <summary>
    /// 适用于单次触发式攻击（如射击、单次法术）的组件数据基类。
    /// 它只包含一组数据，而不是一个列表。
    /// </summary>
    /// <typeparam name="T">具体的武器组件基础数据类型</typeparam>
    [Serializable]
    public abstract class WeaponSingleComponentData<T> : WeaponComponentData where T : WeaponComponentBaseData
    {
        [SerializeField]
        [Tooltip("此组件的基础数据")]
        protected T base_data_ = Activator.CreateInstance<T>();

        /// <summary>
        /// 获取此组件的基础数据。
        /// </summary>
        public T BaseData => base_data_;
    }

    [Serializable]
    public class WeaponComponentData<T> : WeaponComponentData where T : WeaponComponentBaseData
    {
        [SerializeField] protected List<T> base_data_=new();

        /// <summary>
        /// Represents the base data collection for weapon component data, providing access to a list of data objects relevant to weapon functionality.
        /// </summary>
        /// <typeparam name="T">The type of the base data, which must inherit from WeaponComponentBaseData.</typeparam>
        public List<T> BaseData => base_data_;

        public override void InitializeAttackData(int number_of_attacks)
        {
            base.InitializeAttackData(number_of_attacks);

            if (number_of_attacks==base_data_.Count)
            {
                return;
            }

            if (number_of_attacks<base_data_.Count)
            {
                base_data_.RemoveRange(number_of_attacks, base_data_.Count-number_of_attacks);
            }
            else
            {
                for (int i = base_data_.Count; i < number_of_attacks; i++)
                {
                    base_data_.Add(Activator.CreateInstance<T>());
                }
            }
        }
    }
}