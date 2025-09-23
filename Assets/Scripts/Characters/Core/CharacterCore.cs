using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Core.CoreComponent;
using Characters.Weapons.Core;
using Characters.Weapons.Data.WeaponEventPipeline;
using UnityEngine;

namespace Characters.Core
{
    /// <summary>
    /// The core component of the character system. Provides a centralized location for registering and accessing
    /// character components, as well as providing a centralized location for managing the lifecycle of character
    /// components.
    /// </summary>
    /// <remarks>
    /// The character core is a singleton component that is attached to the root of the character's transform hierarchy.
    /// It provides a centralized location for registering and accessing character components, as well as providing a
    /// centralized location for managing the lifecycle of character components.
    /// </remarks>
    public class CharacterCore : MonoBehaviour
    {
        public CharacterCombatState CurrentCombatState { get; set; } = CharacterCombatState.Normal;

        #region 战斗管道

        /// <summary>
        /// Represents an event pipeline for handling incoming hit events on a character.
        /// </summary>
        /// <remarks>
        /// This event pipeline allows subscribing and unsubscribing to custom logic for processing hit interactions,
        /// which may include but is not limited to damage mitigation, status effects, or blocking behaviors.
        /// It is utilized by components such as shields or other defensive mechanisms to enforce specific rules
        /// when the character is targeted by an attack.
        /// </remarks>
        public readonly EventPipelineRef<HitResult> OnIncomingHit = new();

        #endregion
        
        private readonly Dictionary<Type, CharacterComponent> componentMap = new();

        private readonly Dictionary<Type, List<CharacterComponent>> componentLists = new();

        public GameObject RootGameObject { get; private set; }

        private void Awake()
        {
            RootGameObject = transform.root.gameObject;
        }

        /// <summary>
        /// Processes an attack interaction by invoking the target's OnIncomingHit event and finalizing the hit
        /// with the source weapon if present. Logs an error if the SourceWeapon reference is missing in the HitResult.
        /// </summary>
        /// <param name="hit_result">A reference to the HitResult object containing information about the attack.
        /// Must include a valid SourceWeapon for proper processing. The target's OnIncomingHit event will be invoked.</param>
        public void ProcessAttackInteraction(ref HitResult hit_result)
        {
            hit_result.Target?.OnIncomingHit?.Invoke(ref hit_result);

            if (hit_result.SourceWeapon)
            {
                hit_result.SourceWeapon.FinalizeHit(hit_result);
            }
            else
            {
                Debug.LogError("HitResult is missing a SourceWeapon reference!");
            }
        }

        #region 注册 / 访问 API

        /// <summary>
        /// Registers a character component with the character core. Supports both single instance
        /// components and multiple components of the same type.
        /// </summary>
        /// <param name="comp">The character component to register. Cannot be null.</param>
        public void RegisterComponent(CharacterComponent comp)
        {
            var type = comp.GetType();

            RegisterType(type, comp);

            foreach (var item in type.GetInterfaces()) RegisterType(item, comp);

            // 注册抽象基类（排除 MonoBehaviour/Component 这类系统基类）
            var base_type = type.BaseType;
            while (base_type != null && base_type != typeof(CharacterComponent) && base_type != typeof(MonoBehaviour) &&
                   base_type != typeof(Component))
            {
                if (base_type.IsAbstract) RegisterType(base_type, comp);

                base_type = base_type.BaseType;
            }
        }

        public void RegisterType(Type t, CharacterComponent comp)
        {
            componentMap[t] = comp;

            if (!componentLists.TryGetValue(t, out var list))
            {
                list = new List<CharacterComponent>();
                componentLists[t] = list;
            }

            list.Add(comp);
        }

        /// <summary>
        /// Unregisters a character component from the character core. Updates the component mappings
        /// to reflect the removal of the specified component, supporting both single instance components
        /// and multiple components of the same type.
        /// </summary>
        /// <param name="comp">The character component to unregister. Cannot be null.</param>
        public void UnregisterComponent(CharacterComponent comp)
        {
            var type = comp.GetType();

            // 处理自身、接口、基类
            UnregisterType(type, comp);

            foreach (var item in type.GetInterfaces()) UnregisterType(item, comp);

            var baseType = type.BaseType;
            while (baseType != null && baseType != typeof(CharacterComponent) && baseType != typeof(MonoBehaviour))
            {
                if (baseType.IsAbstract) UnregisterType(baseType, comp);
                baseType = baseType.BaseType;
            }
        }

        private void UnregisterType(Type t, CharacterComponent comp)
        {
            if (componentMap.TryGetValue(t, out var existing) && existing == comp)
                componentMap.Remove(t);

            if (componentLists.TryGetValue(t, out var list))
            {
                list.Remove(comp);
                if (list.Count == 0)
                    componentLists.Remove(t);
            }
        }


        /// <summary>
        /// Retrieves a specific type of character component from the character core.
        /// </summary>
        /// <typeparam name="T">The type of character component to retrieve.</typeparam>
        /// <returns>The character component of the specified type, or null if it does not exist.</returns>
        public T GetCharacterComponent<T>() where T : CharacterComponent
        {
            componentMap.TryGetValue(typeof(T), out var cmp);
            return cmp as T;
        }

        /// <summary>
        /// Attempts to retrieve a character component of the specified type from the character core.
        /// </summary>
        /// <typeparam name="T">The type of the character component to retrieve.</typeparam>
        /// <param name="comp">When this method returns, contains the character component of the specified type, if found; otherwise, the default value for the type of the parameter.</param>
        /// <returns>True if a component of the specified type is found; otherwise, false.</returns>
        public bool TryGetCharacterComponent<T>(out T comp)
        {
            if (componentMap.TryGetValue(typeof(T), out var c) && c is T t)
            {
                comp = t;
                return true;
            }

            comp = default;
            return false;
        }

        // 返回多个同类型（如果存在）
        public IReadOnlyList<T> GetAllCharacterComponents<T>() where T : CharacterComponent
        {
            if (componentLists.TryGetValue(typeof(T), out var list))
                return list.Cast<T>().ToList();
            return new List<T>();
        }

        #endregion
    }
}