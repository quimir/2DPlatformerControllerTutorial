using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon.Data
{
    /// <summary>
    /// Represents the base class for projectile data, containing common properties used for various types of projectiles.
    /// This class serves as an abstract foundation for creating specific projectile data objects.
    /// </summary>
    public abstract class BaseProjectileData_SO : ScriptableObject
    {
        [Header("通用生命周期")]  [Tooltip("飞行物在任何状态下的最大存活时间（秒），超时将强制回收")]
        public float MaxLifetime = 10f;

        [Header("通用碰撞检测")] [Tooltip("飞行物可以攻击的目标图层")]
        public LayerMask DamageableLayers;
    }
}
