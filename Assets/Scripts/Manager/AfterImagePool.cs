using System.Collections.Generic;
using ExTools;
using UnityEngine;

namespace Manager
{
    public class AfterImagePool : SingletonMonoBehaviour<AfterImagePool>
    {
        [SerializeField]
        private GameObject after_image_prefab_;
        [SerializeField]
        private int pool_size_ = 10;
        
        private readonly Queue<GameObject> available_objects_ = new();

        private void OnEnable()
        {
            GrowPool();
        }

        private void GrowPool()
        {
            for (int i = 0; i < pool_size_; i++)
            {
                var instance_to_add = Instantiate(after_image_prefab_, transform, true);
                AddToPool(instance_to_add);
            }
        }

        public void AddToPool(GameObject instance)
        {
            instance.SetActive(false);
            available_objects_.Enqueue(instance);
        }

        public GameObject GetFromPool()
        {
            if (available_objects_.Count==0)
            {
                GrowPool();
            }
            
            var instance = available_objects_.Dequeue();
            instance.SetActive(true);
            return instance;
        }
    }
}
