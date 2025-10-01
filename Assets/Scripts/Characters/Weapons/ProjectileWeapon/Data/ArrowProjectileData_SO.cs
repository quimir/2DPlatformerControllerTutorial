using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon.Data
{
    public enum ArrowFlightMode
    {
        [Tooltip("速度随时间递减")]
        Decelerating,
        [Tooltip("保持初始速度匀速飞行")]
        ConstantVelocity
    }
    
    [CreateAssetMenu(fileName = "NewArrowData", menuName = "Characters/Weapon Data/Projectile/ArrowData")]
    public class ArrowProjectileData_SO : BaseProjectileData_SO
    {
        [Header("箭矢飞行轨迹")]
        [Tooltip("选择箭矢的飞行模式")]
        public ArrowFlightMode Mode = ArrowFlightMode.ConstantVelocity;

        [Tooltip("【减速模式】速度衰减率，值越大减速越快。")]
        [Range(0f, 1f)]
        public float DecelerationRate = 0.1f;

        [Header("抛物线轨迹")]
        [Tooltip("是否开启重力模拟")]public bool UseParabolicArc = false;
        [Tooltip("初始给于的速度")]public float InitialUpwardVelocity = 5f;
        [Tooltip("模拟的重力")]public float Gravity = 9.8f;

        [Header("生命周期 (箭矢专用)")]
        [Tooltip("【匀速模式】飞行物在自我销毁前的最大飞行距离")]
        public float MaxDistance = 100f;
        [Tooltip("插入状态下，飞行物在被自动回收前的存活时间")]
        public float StuckLifetime = 10f;

        [Header("粘滞逻辑")]
        [Tooltip("如果勾选，飞行物将能插入到物体表面")]
        public bool CanStick = true;
        [Tooltip("如果勾选，飞行物可以插入到目标层表面")]
        public bool CanStickToTargetLayer = true;
        [Tooltip("飞行物可以插入的物理层 (例如 'Ground', 'Walls')")]
        public LayerMask StickableLayers;
    }
}
