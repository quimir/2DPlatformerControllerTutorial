using System.Collections.Generic;
using System.Linq;
using Characters.Particle;
using Manager;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public class CharacterEffectHandler : CharacterComponent
    {
        private readonly Dictionary<int, GameObject> continuous_effects_map_ = new();
        
        private readonly Dictionary<int, int> buff_stack_counts_ = new();
        
        public GameObject RequestContinuousEffect(int buff_data_id, GameObject effect_prefab, Transform mount_transform)
        {
            // 1. 更新层数计数
            buff_stack_counts_.TryGetValue(buff_data_id, out int current_stack);
            buff_stack_counts_[buff_data_id] = current_stack + 1;

            // 2. 检查是否已存在该类型的特效，如果存在，则直接返回，不做任何事
            if (continuous_effects_map_.TryGetValue(buff_data_id, out var effect))
            {
                // 特效已在运行，无需创建新的。
                return effect;
            }
        
            // 3. 如果特效不存在，并且Prefab有效，则创建并注册
            if (!effect_prefab)
            {
                return null;
            }
            
            GameObject effect_instance = GameObjectInstanceManager.Instance.CreateGameObjectInstance(
                effect_prefab, 
                mount_transform.position, 
                mount_transform.rotation, 
                mount_transform
            );
            
            if (effect_instance)
            {
                continuous_effects_map_[buff_data_id] = effect_instance;
            }

            return effect_instance;
        }

        /// <summary>
        /// 减少一个Buff类型的层数，并在层数为0时移除并回收其持续性特效。
        /// </summary>
        /// <param name="buff_data_id">特效所属的 BuffBaseData.Id。</param>
        public void RemoveContinuousEffect(int buff_data_id)
        {
            if (!buff_stack_counts_.TryGetValue(buff_data_id, out int current_stack)) return;
            
            current_stack--;
            buff_stack_counts_[buff_data_id] = current_stack;

            if (current_stack <= 0)
            {
                if (continuous_effects_map_.TryGetValue(buff_data_id, out GameObject effect_instance))
                {
                    if (effect_instance && effect_instance.TryGetComponent<PooledEffect>(out var pooled_effect))
                    {
                        GameObjectInstanceManager.Instance.ReturnGameObjectInstance(pooled_effect.OriginPrefab, effect_instance);
                    }
                    continuous_effects_map_.Remove(buff_data_id);
                }
                buff_stack_counts_.Remove(buff_data_id);
            }
        }
        
        protected override void OnDisable()
        {
            base.OnDisable();

            foreach (var key in continuous_effects_map_.ToList())
            {
                RemoveContinuousEffect(key.Key);
            }
            
            continuous_effects_map_.Clear();
        }
    }
}
