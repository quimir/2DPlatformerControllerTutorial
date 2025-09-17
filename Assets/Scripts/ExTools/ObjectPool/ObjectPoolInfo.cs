using System.Collections.Generic;
using UnityEngine;

namespace ExTools.ObjectPool
{
    public class ObjectPoolInfo
    {
        public Queue<GameObject> ObjectQueue { get; }
        public float LastUseTime { get; set; }
        public GameObject Prefab { get; }
        public Transform Container { get; }
        
        public int ActiveCount { get; set; } // 新增：追踪池外活跃的对象数量

        public ObjectPoolInfo(GameObject prefab, Transform parentContainer)
        {
            Prefab = prefab;
            ObjectQueue = new Queue<GameObject>();
            // 创建一个专用于存放该类型对象的子容器，方便在Hierarchy中查看
            Container = new GameObject($"Pool_{prefab.name}").transform;
            Container.SetParent(parentContainer);
        }
    }
}
