using System;
using System.Threading;
using UnityEngine;

namespace ExTools
{
    /// <summary>
    /// A generic singleton base class designed for MonoBehaviour types.
    /// Ensures that only one instance of the class exists and provides simple access to that instance.
    /// It will automatically initialize the instance if it has not yet been created.
    /// </summary>
    /// <typeparam name="T">The type of the derived class inheriting from this base class.</typeparam>
    public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
    {
        private static readonly Lazy<T> instance_ =
            new Lazy<T>(CreateInstance, LazyThreadSafetyMode.ExecutionAndPublication);
        
        public static T Instance=>instance_.Value;
        
        public static bool IsInitialized=instance_.IsValueCreated;

        private static T CreateInstance()
        {
            T existing_instance = FindAnyObjectByType<T>();
            if (existing_instance!=null)
            {
                return existing_instance;
            }

            GameObject singleton_object = new GameObject($"{typeof(T).Name} (Singleton)");
            T instance=singleton_object.AddComponent<T>();
            
            DontDestroyOnLoad(singleton_object);

            return instance;
        }

        private void Awake()
        {
            if (instance_.IsValueCreated && instance_.Value!=null)
            {
                Destroy(gameObject);
                return;
            }

            if (!instance_.IsValueCreated)
            {
                DontDestroyOnLoad(gameObject);
            }
            
            OnAwake();
        }

        /// <summary>
        /// A method intended to be optionally overridden by derived classes to implement custom logic
        /// during the Awake phase of the MonoBehaviour lifecycle. This method is invoked automatically
        /// by the base class after it ensures proper singleton initialization. It is safe to include
        /// any instance-specific setup here as part of object initialization.
        /// </summary>
        protected virtual void OnAwake()
        {}
    }
}
