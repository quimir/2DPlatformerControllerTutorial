using Characters.Core.ComponentInterface;
using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Core.CoreComponent
{
    public class CharacterCollisionSenses : CharacterComponent
    {
        [Header("Check Transforms")] [SerializeField]
        private Transform ground_check_;

        [SerializeField] private Transform wall_check_;
        [SerializeField] private Transform ledge_check_horizontal_; // 应该比 wall_check_ 位置高
        [SerializeField] private Transform celling_check_;

        [Header("Check Parameters")] [SerializeField]
        private float ground_check_radius_;

        [SerializeField] [Tooltip("当前目标与墙壁之间的检测距离")]
        private float wall_check_distance_;

        [Header("Layer Masks")] [SerializeField] [Tooltip("地面图层")]
        private LayerMask ground_check_mask_; // 应该包含 Ground 和 OneWayPlatform

        [SerializeField] [Tooltip("墙壁/墙壁滑行图层")]
        private LayerMask wall_check_mask_; // 用于墙壁滑行等，可以只包含 Ground

        [SerializeField] [Tooltip("单向墙壁图层")] private LayerMask one_way_check_mask_;
        public LayerMask OneWayCheckMask => one_way_check_mask_;

        private IFacingProvider facing_provider_;
        private int facing_direction_ = 1;

        [SerializeField] [Tooltip("翻越墙壁的值，这个值最好控制在0-1之内，因为其最主要的工作是检测下面是否还有空余空间，如果值过于大会产生检测错误")]
        private float DropdownCheckDistance = 0.2f;

        // --- 公开的检测结果属性 ---
        public bool IsGround { get; private set; }
        public bool IsCeiling { get; private set; }
        public bool IsTouchingWall { get; private set; } // 用于墙壁滑行
        public bool IsTouchingWallBack { get; private set; }
        public bool IsOneWay { get; private set; }
        public bool IsLedgeHorizontal => IsTouchingWall && !IsTouchingWallBack;

        /// <summary>
        /// Indicates whether the detected ledge is climbable by the character.
        /// </summary>
        /// <remarks>
        /// This property determines if a ledge is climbable based on collision detection logic,
        /// typically involving casting to check for an edge where the character can potentially climb.
        /// It is updated during collision sensing processes and used in states for character movement and actions.
        /// </remarks>
        public bool IsClimbableLedge { get; private set; }


        private void Start()
        {
            facing_provider_ = character_core_.GetCharacterComponent<CharacterMovement>();
            facing_direction_ = facing_provider_.FacingDirection;
            if (facing_provider_ != null) facing_provider_.OnFacingChanged += OnFacingChanged;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (facing_provider_ != null) facing_provider_.OnFacingChanged -= OnFacingChanged;
        }

        private void OnFacingChanged(int newFacing)
        {
            facing_direction_ = newFacing;
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            // 基础检测（保持不变）
            if (ground_check_)
            {
                IsGround = Physics2D.OverlapCircle(ground_check_.position, ground_check_radius_, ground_check_mask_);
                IsOneWay = Physics2D.OverlapCircle(ground_check_.position, ground_check_radius_, one_way_check_mask_);
            }

            if (celling_check_)
                IsCeiling = Physics2D.OverlapCircle(celling_check_.position, ground_check_radius_, ground_check_mask_);

            // 用于墙壁滑行的检测（使用 wall_check_mask_）
            if (wall_check_)
            {
                IsTouchingWall = Physics2D.Raycast(wall_check_.position, Vector2.right * facing_direction_,
                    wall_check_distance_, wall_check_mask_);

                IsTouchingWallBack = Physics2D.Raycast(wall_check_.position, Vector2.right * -facing_direction_,
                    wall_check_distance_, wall_check_mask_);
            }

            // --- 【核心修改】新的边缘攀爬检测逻辑 ---
            UpdateClimbableLedgeDetection();
        }

        private void UpdateClimbableLedgeDetection()
        {
            // 条件1: 身体中间的检测器必须碰到一个可攀爬的表面 (使用 ground_check_mask_ 来检测所有平台)
            bool wallDetectedAtBody = Physics2D.Raycast(wall_check_.position, Vector2.right * facing_direction_,
                wall_check_distance_, ground_check_mask_);

            // 条件2: 头部上方的检测器必须没有碰到任何东西，确保有空间爬上去
            bool wallDetectedAtHead = Physics2D.Raycast(ledge_check_horizontal_.position,
                Vector2.right * facing_direction_,
                wall_check_distance_, ground_check_mask_);

            if (wallDetectedAtBody && !wallDetectedAtHead)
            {
                // 条件3: 从墙壁前方一点的位置向下发射射线，必须没有碰到任何东西，这确认了我们处于一个“角落”
                var ledgeFrontCheckPosition = new Vector2(
                    wall_check_.position.x + DropdownCheckDistance * facing_direction_,
                    ledge_check_horizontal_.position.y);

                // 向下检测的距离可以很短，只需要确认边缘下方是空的即可
                var ledgeDropdownCheckDistance = DropdownCheckDistance * 2;

                var hit = Physics2D.Raycast(ledgeFrontCheckPosition, Vector2.down, ledgeDropdownCheckDistance,
                    ground_check_mask_);

                // 只有当向下的射线没有碰到任何东西时，才确认这是一个可攀爬的边缘
                IsClimbableLedge = !hit.collider;
            }
            else
            {
                IsClimbableLedge = false;
            }
        }

        public Vector2 DetermineCornerPosition()
        {
            var x_hit = Physics2D.Raycast(wall_check_.position,
                Vector2.right * facing_direction_,
                wall_check_distance_, ground_check_mask_);
            var x_distance = x_hit.distance;
            var work_space = new Vector2((x_distance + 0.015f) * facing_direction_, 0.0f);
            var y_hit = Physics2D.Raycast(ledge_check_horizontal_.position + (Vector3)work_space, Vector2.down,
                ledge_check_horizontal_.position.y - wall_check_.position.y + 0.015f, ground_check_mask_);
            var y_distance = y_hit.distance;

            work_space.Set(wall_check_.position.x + x_distance * facing_direction_,
                ledge_check_horizontal_.position.y - y_distance);
            return work_space;
        }

        public bool CheckForSpace(Vector2 position, float crouch_collider_height, float up_distance = 0.015f,
            float right_distance = 0.015f)
        {
            return Physics2D.Raycast(
                position + Vector2.up * up_distance +
                Vector2.right * (facing_direction_ * right_distance), Vector2.up,
                crouch_collider_height, ground_check_mask_);
        }


        protected override void DrawGizmos()
        {
            if (ground_check_)
            {
                Gizmos.color = IsGround ? Color.green : Color.yellow;
                Gizmos.DrawWireSphere(ground_check_.position, ground_check_radius_);
            }

            if (wall_check_)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(wall_check_.position,
                    Vector2.right * facing_direction_ * wall_check_distance_);
            }

            // 【推荐】为新的边缘检测添加Gizmos，方便调试
            if (ledge_check_horizontal_)
            {
                var ledgeFrontCheckPosition = new Vector2(
                    wall_check_.position.x + DropdownCheckDistance * facing_direction_,
                    ledge_check_horizontal_.position.y);
                var ledgeDropdownCheckDistance = DropdownCheckDistance * 2;

                Gizmos.color = IsClimbableLedge ? Color.green : Color.red;
                Gizmos.DrawRay(ledgeFrontCheckPosition, Vector2.down * ledgeDropdownCheckDistance);
            }
        }
    }
}