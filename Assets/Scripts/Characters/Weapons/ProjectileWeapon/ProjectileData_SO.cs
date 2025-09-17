using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    public enum FlightMode
    {
        [Tooltip("速度随时间递减")] Decelerating,
        [Tooltip("保持初始速度匀速飞行")] ConstantVelocity
    }

    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Characters/Weapon Data/ProjectileData")]
    public class ProjectileData_SO : ScriptableObject
    {
        [Header("飞行轨迹")] [Tooltip("选择飞行物的飞行模式")]
        public FlightMode Mode = FlightMode.Decelerating;

        [Tooltip("【减速模式】速度衰减率，值越大减速越快。例如：0.5代表每秒速度减半")] [Range(0f, 1f)]
        public float DecelerationRate = 0.1f;

        [Header("抛物线轨迹")] [Tooltip("是否启用抛物线轨迹")]
        public bool UseParabolicArc = false;

        [Tooltip("发射时的初始向上的速度，决定了抛物线的高度")] public float InitialUpwardVelocity = 5f;
        [Tooltip("模拟的重力大小，决定了飞行物下落的速度")] public float Gravity = 9.8f;

        [Header("生命周期")] [Tooltip("飞行物在飞行状态下的最大存活时间（秒）")]
        public float MaxLifetime = 5f;

        [Tooltip("【匀速模式】飞行物在自我销毁前的最大飞行距离")] public float MaxDistance = 100f;
        [Tooltip("插入状态下，飞行物在被自动回收前的存活时间")] public float StuckLifetime = 10f;

        [Header("穿透与粘滞")] [Tooltip("飞行物可穿透的敌人数量。0代表击中后立即销毁")]
        public int PierceCount = 0;

        [Tooltip("穿透之后的伤害衰减系数")] public float PierceDamageDecay = 0.5f;
        [Tooltip("如果勾选，飞行物将能插入到物体表面")] public bool CanStick = true;
        [Tooltip("如果勾选，飞行物可以插入到目标层表面")] public bool CanStickToTargetLayer = true;

        [Tooltip("飞行物可以插入的物理层 (例如 'Ground', 'Walls')")]
        public LayerMask StickableLayers;

        [Header("碰撞检测")] [Tooltip("飞行物可以攻击的目标图层")]
        public LayerMask DamageableLayers;
    }
}