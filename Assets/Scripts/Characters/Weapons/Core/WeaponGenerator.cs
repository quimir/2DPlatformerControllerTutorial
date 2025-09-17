using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components;
using Characters.Weapons.Data;
using UnityEngine;

namespace Characters.Weapons.Core
{
    public class WeaponGenerator:MonoBehaviour
    {
        [SerializeField] private WeaponBase weapon_;
        [SerializeField] private WeaponData_SO data_;

        private List<WeaponComponent> component_already_on_weapon_ = new();

        private List<WeaponComponent> components_added_to_weapon_ = new();

        private List<Type> components_dependencies_ = new();

        [SerializeField] [HideInInspector] private string cache_data_guid_;

        public static event Action<WeaponBase> OnWeaponGenerated; 
        
        private bool is_initialized_;

        private void Awake()
        {
            if (!weapon_)
            {
                weapon_ = GetComponent<WeaponBase>();
            }
        }

        private void Start()
        {
            if (is_initialized_)
            {
                return;
            }
            GenerateWeapon(data_);
        }

        public void GenerateWeapon(WeaponData_SO data)
        {
            if (!data)
            {
                return;
            }
            weapon_.SetWeaponData(data);
            
            Clear();

            component_already_on_weapon_ = GetComponents<WeaponComponent>().ToList();
            
            components_dependencies_ = data.GetAllDependencies();
            
            // --- 新增逻辑：获取并添加条件依赖 ---
            foreach (var componentData in data.ComponentData)
            {
                var conditionalDependencies = componentData.GetConditionalDependencies();
                if (conditionalDependencies is { Count: > 0 })
                {
                    // 使用 AddRange 和 Distinct 来避免重复添加
                    components_dependencies_.AddRange(conditionalDependencies);
                    components_dependencies_ = components_dependencies_.Distinct().ToList();
                }
            }
            
            foreach (var dependency in components_dependencies_)
            {
                if (components_added_to_weapon_.FirstOrDefault(component=>component.GetType()==dependency))
                {
                    continue;
                }
                
                var weapon_component=component_already_on_weapon_.FirstOrDefault(component=>component.GetType()==dependency);

                if (!weapon_component)
                {
                    var component = gameObject.AddComponent(dependency);
                    weapon_component=component as WeaponComponent;
                }

                if (weapon_component)
                {
                    weapon_component.Init();
                    components_added_to_weapon_.Add(weapon_component);
                }
            }

            var components_to_remove = component_already_on_weapon_.Except(components_added_to_weapon_);
            
            foreach (var component in components_to_remove)
            {
                Destroy(component);
            }

            OnWeaponGenerated?.Invoke(weapon_);

            is_initialized_ = true;
        }

        private void Clear()
        {
            component_already_on_weapon_.Clear();
            components_added_to_weapon_.Clear();
            components_dependencies_.Clear();
        }
    }
}