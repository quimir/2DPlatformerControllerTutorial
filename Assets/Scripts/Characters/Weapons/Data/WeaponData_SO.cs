using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components.ComponentData;
using Sirenix.Serialization;
using UnityEngine;

namespace Characters.Weapons.Data
{
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Characters/Weapon Data/Basic Weapon Data", order = 0)]
    public class WeaponData_SO : ScriptableObject
    {
        [SerializeField] [HideInInspector] private string guid_;

        public string Guid
        {
            get
            {
                if (string.IsNullOrEmpty(guid_)) guid_ = System.Guid.NewGuid().ToString();

                return guid_;
            }
        }

        [Header("武器配置相关")] [SerializeField] [Tooltip("当前武器的图标")]
        private Sprite WeaponIcon;

        public Sprite GetWeaponIcon()
        {
            return WeaponIcon;
        }

        [Header("武器展示信息")] [Tooltip("武器名称")] public string WeaponName;

        [Tooltip("武器的详细描述，可以使用关键字高亮")] [TextArea(5, 10)]
        public string Description;

        [Tooltip("需要高亮的关键字及其颜色")] public List<KeywordHighlight> Highlights;

        [Tooltip("武器的属性列表")] public List<WeaponStat> Stats;

        [Header("Animation")] [SerializeField] [Tooltip("运行时候的武器动画，可以为空")]
        private RuntimeAnimatorController weapon_animator_controller_;

        public RuntimeAnimatorController WeaponAnimatorController => weapon_animator_controller_;

        [SerializeField] [Tooltip("运行时候的角色动画，可以为空")]
        private RuntimeAnimatorController base_animator_controller_;

        public RuntimeAnimatorController BaseAnimatorController => base_animator_controller_;

        [SerializeField] [Tooltip("拥有多少次攻击，限定最少为1次")] [Range(1, 99999999)]
        private int number_of_attacks_ = 1;

        public int NumberOfAttacks => number_of_attacks_;

        [Header("武器核心配置")] [SerializeReference] [SerializeField]
        private List<WeaponComponentData> component_data_;

        public List<WeaponComponentData> ComponentData => component_data_;

        /// <summary>
        /// Retrieves the first instance of weapon component data of the specified type from the current weapon's component data list.
        /// </summary>
        /// <typeparam name="T">The type of weapon component data to retrieve, which must derive from WeaponComponentData.</typeparam>
        /// <returns>The first instance of the specified type found in the component data list. Returns null if no matching type is found.</returns>
        public T GetData<T>() where T : WeaponComponentData
        {
            return component_data_.Find(x => x is T) as T;
        }

        /// <summary>
        /// Retrieves all dependency types required by the weapon components present in the weapon's data.
        /// </summary>
        /// <returns>A list of types representing the dependencies of all weapon components in the weapon's data.</returns>
        public List<Type> GetAllDependencies()
        {
            return component_data_.Select(t => t.ComponentDependencyType).ToList();
        }

        /// <summary>
        /// Adds a new weapon component data to the current list if it is not already present, based on its type.
        /// </summary>
        /// <param name="data">The weapon component data to be added.</param>
        public void AddData(WeaponComponentData data)
        {
            if (component_data_.FirstOrDefault(t => t.GetType() == data.GetType()) != null) return;

            component_data_.Add(data);
        }

        /// <summary>
        /// Removes the specified weapon component data from the current weapon's component data list.
        /// </summary>
        /// <param name="data">The weapon component data to remove from the list.</param>
        public void RemoveData(WeaponComponentData data)
        {
            component_data_.Remove(data);
        }

        /// <summary>
        /// Retrieves the first instance of weapon component data of the specified type from the current weapon's component data list.
        /// </summary>
        /// <param name="dataType">The specific type of weapon component data to retrieve.</param>
        /// <returns>The first instance of the specified type found in the component data list. Returns null if no matching type is found.</returns>
        public WeaponComponentData GetData(Type dataType)
        {
            return component_data_.Find(x => x.GetType() == dataType);
        }
    }
}