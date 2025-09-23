using ExTools;
using Manager;
using UnityEngine;

namespace Characters.Particle
{
    public class PooledEffect : MonoBehaviour
    {
        private GameObject origin_prefab_;
        
        public GameObject OriginPrefab => origin_prefab_;

        public void Setup(GameObject prefab)
        {
            origin_prefab_ = prefab;
        }
        private void FinishAnimator()
        {
            GameObjectInstanceManager.Instance.ReturnGameObjectInstance(origin_prefab_,gameObject);
        }
    }
}
