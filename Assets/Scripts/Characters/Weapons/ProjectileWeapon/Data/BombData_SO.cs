using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon.Data
{
    public enum BombTriggerType
    {
        [Tooltip("发射后经过一段延迟直接爆炸")]
        DirectDetonation,
        [Tooltip("碰到可碰撞的物体后爆炸")]
        ContactDetonation
    }
    
    public enum DirectDetonationMode
    {
        [Tooltip("发射后立刻开始计时，时间到即在空中爆炸")]
        Airburst,
        [Tooltip("只有在碰到地面/墙壁后才开始计时爆炸")]
        OnGroundContact
    }

    [CreateAssetMenu(fileName = "NewBombData", menuName = "Characters/Weapon Data/Projectile/BombData")]
    public class BombData_SO : BaseProjectileData_SO
    {
        [Header("炸弹核心设置")]
        [Tooltip("选择炸弹的触发方式")]
        public BombTriggerType TriggerType = BombTriggerType.ContactDetonation;
        
        [Tooltip("【直接爆炸模式】选择直接爆炸的子模式")]
        public DirectDetonationMode DetonationMode = DirectDetonationMode.Airburst;

        [Tooltip("【直接爆炸模式】发射后到爆炸的延迟时间（秒）")]
        public float DetonationDelay = 2.0f;

        [Tooltip("爆炸效果不会影响的物理图层（例如：NPC、触发器等）")]
        public LayerMask ExcludedLayers;
    
        [Tooltip("爆炸时使用的攻击数据在EffectPayload中的索引。0是默认值，爆炸通常用1或更高。")]
        public int ExplosionImpactIndex = 1;

        [Header("重装逻辑")]
        [Tooltip("爆炸后，武器可以再次使用前的冷却时间（秒）")]
        public float RearmTime = 3.0f;
        
        [Header("发射轨迹 (覆盖武器默认)")]
        [Tooltip("相对于角色面向的水平方向，向上抛出的角度 (0-90度)")]
        [Range(0f, 90f)]
        public float LaunchAngle = 45.0f;

        [Tooltip("抛出的初始力度/速度")]
        public float LaunchForce = 15.0f;

        [Tooltip("从武器发射点开始的初始位置偏移，(0.5, 1) 大约在角色右肩上方")]
        public Vector2 LaunchOffset = new Vector2(0.5f, 1f);

        [Tooltip("是否限制来自武器的额外速度（如蓄力加成）")] public bool LimitBonusForce = true;
        [Tooltip("允许来自武器的额外速度的最大值")] public float MaxBonusForce = 5.0f;

        [Header("动画设定")] [Tooltip("爆炸的动画名称")] public string ExplodeAnimationName="Explode";
        
        [Header("碰撞与物理")]
        [Tooltip("用于判断是否“落地”的图层，通常是地面、墙壁等")]
        public LayerMask GroundLayers;
    }
}