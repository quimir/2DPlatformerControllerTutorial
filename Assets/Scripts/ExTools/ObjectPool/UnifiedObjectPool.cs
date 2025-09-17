using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ExTools.ObjectPool
{
    public class UnifiedObjectPool : SingletonMonoBehaviour<UnifiedObjectPool>
    {
        // === 可配置参数 ===
        [Tooltip("默认的对象池最大容量，超出部分在归还时会被销毁")] [SerializeField]
        private int default_max_pool_size_ = 50;

        [Tooltip("对象在池中闲置多长时间（秒）后可以被回收")] [SerializeField]
        private float cull_delay_time_ = 60.0f;

        [Tooltip("执行回收检查的时间间隔（秒）")] [SerializeField]
        private float cull_check_interval_ = 15.0f;

        // 存储所有对象池的字典
        private readonly Dictionary<GameObject, ObjectPoolInfo> pool_dictionary_ = new();
        private Transform main_container_;

        protected override void OnAwake()
        {
            base.OnAwake();
            main_container_ = new GameObject("UnifiedObjectPoolContainer").transform;
            DontDestroyOnLoad(main_container_.gameObject);

            // 启动自动回收协程
            StartCoroutine(CullInactiveObjectsCoroutine());
        }

        /// <summary>
        /// 预热/创建一个特定Prefab的对象池
        /// </summary>
        /// <param name="prefab">预制件</param>
        /// <param name="initialSize">初始数量</param>
        public void PrewarmPool(GameObject prefab, int initialSize)
        {
            if (prefab == null) return;

            var pool = GetOrCreatePool(prefab);

            for (var i = 0; i < initialSize; i++)
            {
                var instance = CreateNewInstance(prefab, pool.Container);
                pool.ObjectQueue.Enqueue(instance);
            }
        }

        /// <summary>
        /// 从池中获取一个对象实例
        /// </summary>
        public GameObject Spawn(GameObject prefab, Vector2 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null)
            {
                Debug.LogError("Spawn called with a null prefab.");
                return null;
            }

            var pool = GetOrCreatePool(prefab);
            pool.LastUseTime = Time.time; // 更新该池的最后使用时间
            pool.ActiveCount++;

            GameObject instance;
            if (pool.ObjectQueue.Count > 0)
                instance = pool.ObjectQueue.Dequeue();
            else
                instance = CreateNewInstance(prefab, pool.Container);

            // 设置实例属性
            var trans = instance.transform;
            trans.SetParent(parent ?? main_container_);
            trans.position = position;
            trans.rotation = rotation;
            instance.SetActive(true);

            return instance;
        }

        /// <summary>
        /// 将对象实例归还到池中
        /// </summary>
        public void Return(GameObject instance)
        {
            // 从实例上获取其原始Prefab信息
            var pooled_object_component = instance.GetComponent<PooledObject>();
            if (pooled_object_component == null || pooled_object_component.OriginPrefab == null)
            {
                Debug.LogWarning(
                    $"Trying to return an object '{instance.name}' that was not created by the pool. Destroying it.");
                Destroy(instance);
                return;
            }

            var prefab = pooled_object_component.OriginPrefab;

            if (pool_dictionary_.TryGetValue(prefab, out var pool))
            {
                pool.ActiveCount--;
                // 如果池中对象数量已达上限，直接销毁而不是归还
                if (pool.ObjectQueue.Count >= default_max_pool_size_)
                {
                    Destroy(instance);
                }
                else
                {
                    instance.SetActive(false);
                    instance.transform.SetParent(pool.Container); // 放回专属容器
                    pool.ObjectQueue.Enqueue(instance);
                }
            }
            else
            {
                Debug.LogWarning(
                    $"Trying to return an object '{instance.name}' to a non-existent pool. Destroying it.");
                Destroy(instance);
            }
        }

        private ObjectPoolInfo GetOrCreatePool(GameObject prefab)
        {
            if (!pool_dictionary_.TryGetValue(prefab, out var pool))
            {
                pool = new ObjectPoolInfo(prefab, main_container_);
                pool_dictionary_[prefab] = pool;
            }

            return pool;
        }

        private GameObject CreateNewInstance(GameObject prefab, Transform container)
        {
            var instance = Instantiate(prefab, container);

            // 关键：添加一个组件来追踪它的原始Prefab
            var pooled_component = instance.AddComponent<PooledObject>();
            pooled_component.Setup(prefab);

            instance.SetActive(false); // 默认创建出来是禁用的
            return instance;
        }

        /// <summary>
        /// 定期清理闲置对象的协程
        /// </summary>
        private IEnumerator CullInactiveObjectsCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(cull_check_interval_);

                var pools_to_cull = new List<GameObject>();

                foreach (var pair in pool_dictionary_)
                {
                    var pool_info = pair.Value;
                    // 如果一个池子长时间未使用，并且里面有对象
                    if (Time.time - pool_info.LastUseTime > cull_delay_time_ && pool_info.ObjectQueue.Count > 0)
                    {
                        // 销毁池中所有对象
                        while (pool_info.ObjectQueue.Count > 0) Destroy(pool_info.ObjectQueue.Dequeue());
                        // 标记这个池子可以从字典中移除了
                        pools_to_cull.Add(pair.Key);
                    }
                }

                // 从主字典中移除已被清空的池子信息
                foreach (var prefab_key in pools_to_cull)
                    if (pool_dictionary_.TryGetValue(prefab_key, out var pool_info))
                    {
                        Destroy(pool_info.Container.gameObject); // 销毁对应的容器
                        pool_dictionary_.Remove(prefab_key);
                    }
            }
        }
    }
}