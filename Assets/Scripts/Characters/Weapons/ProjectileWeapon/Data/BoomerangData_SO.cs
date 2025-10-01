using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon.Data
{
    public enum BoomerangPathType
    {
        [Tooltip("直线飞出，然后朝向玩家直线返回")] Straight,
        [Tooltip("沿预设的贝塞尔曲线飞出和返回，形成优美的弧线")] BezierCurve
    }

    [CreateAssetMenu(fileName = "NewBoomerangData", menuName = "Characters/Weapon Data/Projectile/BoomerangData")]
    public class BoomerangData_SO : BaseProjectileData_SO
    {
        [Header("回旋镖核心设置")] [Tooltip("选择回旋镖的飞行轨迹类型")]
        public BoomerangPathType PathType = BoomerangPathType.Straight;

        [Tooltip("撞到该图层的物体会立即返回")] public LayerMask ReturnTriggerLayers;

        [Tooltip("回旋镖飞出后，开始返回前的最大飞行时间（秒）")] public float MaxOutwardDuration = 1.5f;

        [Tooltip("返回时的飞行速度")] public float ReturnSpeed = 20f;

        [Tooltip("返回时朝向玩家的转向速度（仅直线模式有效）")] public float TurnSharpness = 10f;

        [Tooltip("自动回收的距离阈值")] public float AutoPickupDistance = 1.0f;

        [Header("旋转设置")] [Tooltip("飞行时的基础自转角速度（度/秒）。如果为0，则不旋转。")]
        public float RotationSpeed = 720f;

        [Tooltip("是否使用速度曲线来调节旋转速度")] public bool UseRotationCurve = false;

        [Tooltip("定义旋转速度与飞行速度关系的曲线。X轴是归一化的速度(0-1)，Y轴是旋转速度的乘数(0-N)")]
        public AnimationCurve RotationSpeedCurve = AnimationCurve.Linear(0, 1, 1, 1); // 默认是一个平的曲线，即速度乘数恒为1

        [Tooltip("用于将飞行速度映射到曲线X轴(0-1)的最大速度参考值。例如设为30，则当飞行速度达到30时，曲线取X=1的值")]
        public float MaxSpeedForCurve = 30f;

        [Header("贝塞尔曲线专用设置")] [Tooltip("曲线控制点相对于起始点和终点连线中点的偏移量，决定了弧线的高度和形状")]
        public Vector2 CurveControlPointOffset = new(0, 10f);
    }
}