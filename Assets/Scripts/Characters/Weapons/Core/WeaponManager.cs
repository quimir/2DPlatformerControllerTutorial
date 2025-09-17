using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components;
using UnityEngine;

namespace Characters.Weapons.Core
{
    public class WeaponManager : MonoBehaviour
    {
        private readonly Dictionary<Type, WeaponComponent> componentMap = new();
        private readonly Dictionary<Type, List<WeaponComponent>> componentLists = new();

        #region 注册 / 访问 API

        public void RegisterComponent(WeaponComponent comp)
        {
            var type = comp.GetType();
            RegisterType(type, comp);

            // 同样可以注册接口和抽象基类，以增加灵活性
            foreach (var interfaceType in type.GetInterfaces()) RegisterType(interfaceType, comp);

            var baseType = type.BaseType;
            while (baseType != null && baseType != typeof(WeaponComponent) && baseType != typeof(MonoBehaviour))
            {
                if (baseType.IsAbstract) RegisterType(baseType, comp);
                baseType = baseType.BaseType;
            }
        }

        private void RegisterType(Type t, WeaponComponent comp)
        {
            // 字典只存储最后一个注册的实例，用于单例获取
            componentMap[t] = comp;

            // 列表存储所有实例
            if (!componentLists.TryGetValue(t, out var list))
            {
                list = new List<WeaponComponent>();
                componentLists[t] = list;
            }

            if (!list.Contains(comp)) list.Add(comp);
        }

        public void UnregisterComponent(WeaponComponent comp)
        {
            var type = comp.GetType();
            UnregisterType(type, comp);

            foreach (var interfaceType in type.GetInterfaces()) UnregisterType(interfaceType, comp);

            var baseType = type.BaseType;
            while (baseType != null && baseType != typeof(WeaponComponent) && baseType != typeof(MonoBehaviour))
            {
                if (baseType.IsAbstract) UnregisterType(baseType, comp);
                baseType = baseType.BaseType;
            }
        }

        private void UnregisterType(Type t, WeaponComponent comp)
        {
            if (componentMap.TryGetValue(t, out var existing) && existing == comp) componentMap.Remove(t);

            if (componentLists.TryGetValue(t, out var list))
            {
                list.Remove(comp);
                if (list.Count == 0)
                    componentLists.Remove(t);
                // 如果移除后列表还有组件，需要更新单例map到列表中的某一个（例如最后一个）
                else if (componentMap.ContainsKey(t) && componentMap[t] == comp) componentMap[t] = list.Last();
            }
        }

        public T GetWeaponComponent<T>() where T : WeaponComponent
        {
            componentMap.TryGetValue(typeof(T), out var cmp);
            return cmp as T;
        }

        public bool TryGetWeaponComponent<T>(out T comp) where T : WeaponComponent
        {
            if (componentMap.TryGetValue(typeof(T), out var c) && c is T t)
            {
                comp = t;
                return true;
            }

            comp = default;
            return false;
        }

        public IReadOnlyList<T> GetAllWeaponComponents<T>() where T : WeaponComponent
        {
            if (componentLists.TryGetValue(typeof(T), out var list)) return list.Cast<T>().ToList();
            return new List<T>();
        }

        #endregion
    }
}