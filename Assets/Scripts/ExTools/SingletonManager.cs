using System;
using System.Threading;
using UnityEditor;

namespace ExTools
{
    /// <summary>
    /// A thread-safe, generic singleton manager that ensures only a single instance
    /// of a type derived from this class exists during the application's lifecycle.
    /// Provides a base class for creating singleton instances with custom behaviors.
    /// </summary>
    /// <typeparam name="T">The type of the singleton class derived from SingletonManager.</typeparam>
    public class SingletonManager<T> where T : SingletonManager<T>
    {
        private static readonly Lazy<T> instance_ = new(CreateInstance, LazyThreadSafetyMode.ExecutionAndPublication);

        public static T Instance => instance_.Value;
        
        public static bool IsInitialized => instance_.IsValueCreated;

        public bool IsQuitting { get; private set; } = false;
        private static T CreateInstance()
        {
            T instance=Activator.CreateInstance<T>();
            (instance as SingletonManager<T>)?.OnEnable();
            return instance;
        }

        /// <summary>
        /// Called when the singleton instance is created or re-enabled. This method
        /// can be overridden in a derived class to perform initialization logic
        /// specific to the singleton type.
        /// </summary>
        protected virtual void OnEnable()
        {

        }

        /// <summary>
        /// Called when the singleton instance is being destroyed. This method
        /// can be overridden in a derived class to handle cleanup logic specific
        /// to the singleton type, such as releasing resources or unsubscribing from events.
        /// </summary>
        protected virtual void OnDestroy()
        {
            
        }

#if UNITY_EDITOR
        protected SingletonManager()
        {
            AssemblyReloadEvents.beforeAssemblyReload += OnAssemblyReload;
        }

        private void OnAssemblyReload()
        {
            if (IsQuitting)
            {
                return;
            }
            
            OnDestroy();

            if (instance_.Value is IDisposable disposable)
            {
                disposable?.Dispose();
            }

            IsQuitting = true;
        }
#endif
    }
}