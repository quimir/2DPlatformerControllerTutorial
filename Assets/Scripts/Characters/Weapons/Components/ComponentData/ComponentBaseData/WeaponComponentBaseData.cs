using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.ComponentBaseData
{
    /// <summary>
    /// Represents a base data class for weapon components used across
    /// various weapon-related functionalities in the system.
    /// This class serves as a foundation for more specialized weapon
    /// component data types.
    /// </summary>
    public abstract class WeaponComponentBaseData
    {
        [SerializeField] [Tooltip("设置名称，其会更改默认分配的名称")]
        private string name_;

        [Tooltip("是否开启Debug模式，表达效果主要取决于每一个WeaponComponent的实现方式")]
        public bool DebugMode;
        
        [SerializeField] [Tooltip("注释")]
        private string description_;

        /// <summary>
        /// 校验此基础数据的有效性。
        /// </summary>
        /// <returns>错误信息或 null</returns>
        public virtual string Validation()
        {
            return null;
        }
    }
}