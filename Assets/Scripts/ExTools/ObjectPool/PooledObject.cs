using UnityEngine;

namespace ExTools.ObjectPool
{
    public class PooledObject : MonoBehaviour
    {
        public GameObject OriginPrefab { get; private set; }

        public void Setup(GameObject prefab)
        {
            OriginPrefab = prefab;
        }
        
        public void ReturnToPool()
        {
            UnifiedObjectPool.Instance.Return(this.gameObject);
        }

        public void FinishAnimator()
        {
            ReturnToPool();
        }
    }
}