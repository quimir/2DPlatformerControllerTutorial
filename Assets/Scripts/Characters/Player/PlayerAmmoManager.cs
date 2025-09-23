using System;
using System.Collections.Generic;
using UnityEngine;

namespace Characters.Player
{
    public class PlayerAmmoManager : MonoBehaviour
    {
        // 使用字典来存储不同类型弹药的数量
        private Dictionary<ScriptableObject, int> ammoPouch = new Dictionary<ScriptableObject, int>();

        // 当任何弹药数量变化时触发此事件
        // 参数: AmmoType, CurrentAmount, MaxAmount(如果需要的话)
        public event Action<ScriptableObject, int> OnAmmoChanged;

        public void RegisterAmmo(ScriptableObject ammoType, int amount)
        {
            if (!ammoPouch.TryAdd(ammoType, amount))
            {
                return;
            }

            OnAmmoChanged?.Invoke(ammoType, ammoPouch[ammoType]);
        }

        /// <summary>
        /// 增加指定类型的弹药。
        /// </summary>
        public void AddAmmo(ScriptableObject ammoType, int amount)
        {
            if (!ammoPouch.ContainsKey(ammoType))
            {
                ammoPouch[ammoType] = 0;
            }

            if (ammoPouch[ammoType]==-1)
            {
                return;
            }
            ammoPouch[ammoType] += amount;
        
            // 触发事件，通知UI等系统更新
            OnAmmoChanged?.Invoke(ammoType, ammoPouch[ammoType]);
        }

        /// <summary>
        /// 尝试使用弹药。如果成功，返回true并扣除数量。
        /// </summary>
        public bool UseAmmo(ScriptableObject ammoType, int amount = 1)
        {
            if (HasAmmo(ammoType, amount))
            {
                ammoPouch[ammoType] -= amount;
                OnAmmoChanged?.Invoke(ammoType, ammoPouch[ammoType]);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 检查是否有足够的弹药。
        /// </summary>
        public bool HasAmmo(ScriptableObject ammoType, int amount = 1)
        {
            return ammoPouch.ContainsKey(ammoType) && ammoPouch[ammoType] >= amount;
        }
    
        /// <summary>
        /// 获取指定类型弹药的当前数量。
        /// </summary>
        public int GetCurrentAmmo(ScriptableObject ammoType)
        {
            ammoPouch.TryGetValue(ammoType, out int count);
            return count;
        }
    }
}
