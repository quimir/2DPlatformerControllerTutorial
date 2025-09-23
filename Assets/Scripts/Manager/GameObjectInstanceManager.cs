using System.Collections.Generic;
using Characters.Particle;
using ExTools;
using UnityEngine;

namespace Manager
{
    public class GameObjectInstanceManager : SingletonMonoBehaviour<GameObjectInstanceManager>
    {
        private Transform effect_container_;
        private readonly Dictionary<GameObject, Queue<GameObject>> effect_pool_ = new();

        protected override void OnAwake()
        {
            base.OnAwake();

            // 初始化特效容器，所有特效实例都将成为它的子对象
            effect_container_ = new GameObject("GameObjectInstanceManager").transform;
            // 确保容器不会在场景切换时被销毁，因为它属于这个单例的一部分
            DontDestroyOnLoad(effect_container_.gameObject);
        }

        /// <summary>
        /// Creates a GameObject instance from the specified prefab at the given position and rotation, optionally under a specified parent transform.
        /// </summary>
        /// <param name="effect_prefab">The prefab to use for creating the GameObject instance.</param>
        /// <param name="position">The position where the GameObject instance should be created.</param>
        /// <param name="rotation">The rotation to apply to the GameObject instance upon creation.</param>
        /// <param name="parent">Optional parent transform to assign to the GameObject instance. Defaults to null.</param>
        /// <returns>The created GameObject instance.</returns>
        public GameObject CreateGameObjectInstance(GameObject effect_prefab, Vector2 position, Quaternion rotation,
            Transform parent = null)
        {
            if (!effect_prefab)
            {
                Debug.LogError("SpawnEffect called with a null prefab.");
                return null;
            }

            // 查找该特效对应的对象池队列
            if (!effect_pool_.TryGetValue(effect_prefab, out var queue))
            {
                queue = new Queue<GameObject>();
                effect_pool_[effect_prefab] = queue;
            }

            GameObject effect_instance;
            if (queue.Count > 0)
            {
                // 从池中取出
                effect_instance = queue.Dequeue();
            }
            else
            {
                // 池中没有，创建一个新的
                effect_instance = Instantiate(effect_prefab);

                if (effect_instance.TryGetComponent<PooledEffect>(out var pooled_effect))
                {
                    pooled_effect.Setup(effect_prefab);
                }
                else
                {
                    pooled_effect = effect_instance.AddComponent<PooledEffect>();
                }
                // 关键：为新创建的实例添加回收组件
                pooled_effect.Setup(effect_prefab); // 告诉它自己的原始Prefab是什么
            }

            // 设置实例属性
            var trans = effect_instance.transform;
            trans.SetParent(parent ?? effect_container_); // 如果指定了父级，则用指定的，否则用默认容器
            trans.position = position;
            trans.rotation = rotation;

            effect_instance.SetActive(true);

            return effect_instance;
        }


        /// <summary>
        /// Returns a GameObject instance to the object pool associated with the specified prefab.
        /// </summary>
        /// <param name="effect_prefab">The prefab associated with the GameObject instance to return.</param>
        /// <param name="effect_instance">The GameObject instance to return to the pool.</param>
        public void ReturnGameObjectInstance(GameObject effect_prefab, GameObject effect_instance)
        {
            if (!effect_prefab || !effect_instance) return;

            if (effect_pool_.TryGetValue(effect_prefab, out var queue))
            {
                effect_instance.SetActive(false);
                effect_instance.transform.SetParent(effect_container_); // 统一放回容器管理
                queue.Enqueue(effect_instance);
            }
            else
            {
                // 理论上不应该发生，如果发生了，说明池逻辑有误，直接销毁以防万一
                Debug.LogWarning(
                    $"Trying to return an effect '{effect_instance.name}' to a non-existent pool. Destroying it instead.");
                Destroy(effect_instance);
            }
        }

        /// <summary>
        /// Prewarm the object pool for a specific prefab by instantiating a specified number of objects.
        /// </summary>
        /// <param name="prefab">The prefab to prewarm the pool for.</param>
        /// <param name="initial_size">The initial number of instances to create in the pool.</param>
        public void PrewarmPool(GameObject prefab, int initial_size)
        {
            if (prefab == null)
            {
                Debug.LogError("PrewarmPool called with a null prefab.");
                return;
            }
            
            // 查找或创建该特效对应的对象池队列
            if (!effect_pool_.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<GameObject>();
                effect_pool_[prefab] = queue;
            }

            // 如果池中对象已足够，则不执行任何操作
            if (queue.Count >= initial_size)
            {
                return;
            }

            // 创建新对象以达到期望的初始大小
            int items_to_create = initial_size - queue.Count;
            for (int i = 0; i < items_to_create; i++)
            {
                var instance = Instantiate(prefab);
                var pooled_effect = instance.AddComponent<PooledEffect>();
                pooled_effect.Setup(prefab);
                
                ReturnGameObjectInstance(prefab, instance); 
            }
        }
    }
}