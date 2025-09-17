using ExTools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Timer = UnityTimer.Timer;

namespace Characters.Player
{
    public class PlayerController : MonoBehaviour
    {
        private Vector2 move_input_;
        private Rigidbody2D rb;
        private PlayerInput player_input;

        [FoldoutGroup("Debug选项")] public bool DebugMode;
        private bool is_facing_right = true;
        [Tooltip("面朝方向右边为1，左边为-1")] private int facing_direction_ = 1;

        [FoldoutGroup("玩家移动")] [Header("玩家移动")] [Tooltip("玩家速度")]
        public float MoveSpeed = 10f;

        [FoldoutGroup("玩家移动")] [Tooltip("空中允许的移动系数")]
        public float AirDragMultiplier = 0.8f;

        [Header("跳跃相关")] [FoldoutGroup("跳跃相关")] [Tooltip("玩家跳跃高度")]
        public float JumpForce = 16f;

        [FoldoutGroup("跳跃相关")] [Tooltip("跳跃次数")]
        public int AmountOfJumps = 1;

        [SerializeField][ReadOnly]private int amount_of_jumps_left;

        [FoldoutGroup("跳跃相关")] [Tooltip("在空中跳跃衰减系数")] [Range(0.1f, 1.0f)]
        public float VariableJumpHeightMultiplier = 0.5f;

        [FoldoutGroup("跳跃相关")] private bool can_normal_jump_;
        private bool can_wall_jump_;
        [FoldoutGroup("跳跃相关/跳跃计时器")] private float jump_timer_;

        [FoldoutGroup("跳跃相关/跳跃计时器")] [Tooltip("多少时间内算作跳跃")]
        public float JumpTimerSet = 0.15f;

        [FoldoutGroup("跳跃相关/跳跃计时器")] [Tooltip("是否可以进行起跳")]
        private bool is_attempting_to_jump_;

        [FoldoutGroup("跳跃相关/跳跃计时器")] [Tooltip("恢复移动和翻转所需时间")]
        public float TurnTimerSet = 0.1f;

        [FoldoutGroup("跳跃相关")] [Tooltip("检测是否在空中，如果在空中应用不同速度")]
        private bool check_jump_multiplier_;

        private bool can_move_ = true;
        private bool can_flip_ = true;

        #region 动画相关设置

        private Animator animator;
        private bool is_walking_ = false;

        #endregion

        [FoldoutGroup("检测地面相关")] [Header("检测地面相关")] [SerializeField] [ReadOnly]
        private bool is_ground_;

        [FoldoutGroup("检测地面相关")] [Tooltip("地面的坐标/子物体")]
        public Transform GroundCheck;

        [FoldoutGroup("检测地面相关")] [Tooltip("地面的坐标/子物体要距离地面的距离")]
        public float GroundCheckRadius;

        [FoldoutGroup("检测地面相关")] [Tooltip("地面的图层")]
        public LayerMask GroundCheckLayer;

        [FoldoutGroup("Wall Check")] [Header("检测墙壁相关")]
        private bool is_touching_wall_;

        [FoldoutGroup("Wall Check")] public Transform WallCheck;
        [FoldoutGroup("Wall Check")] public float WallCheckDistance;

        [FoldoutGroup("Wall Check/Wall Sliding")] [SerializeField] [ReadOnly]
        private bool is_wall_sliding_;

        [FoldoutGroup("Wall Check/Wall Sliding")] [Tooltip("贴着墙壁的滑翔速度")]
        public float WallSlideSpeed;

        [FoldoutGroup("Wall Jump")] public Vector2 WallHopDirection;
        [FoldoutGroup("Wall Jump")] public float WallHopForce;
        [FoldoutGroup("Wall Jump")] public Vector2 WallJumpDirection;
        [FoldoutGroup("Wall Jump")] public float WallJumpForce;

        [FoldoutGroup("爬墙相关")] public Transform LedgeCheck;

        [FoldoutGroup("爬墙相关")] [Tooltip("是否是可以翻越的障碍物")]
        private bool is_touch_ledge_;

        [Tooltip("是否可以进行翻越")] private bool can_climb_ledge_;
        [Tooltip("翻越标记为防止重复翻越")] private bool ledge_detected_;
        [Tooltip("翻越之前检查到的脚底位置")] private Vector2 ledge_pos_bot_;
        [Tooltip("翻越记录量")] private Vector2 ledge_pos_1_;
        [Tooltip("翻越记录量")] private Vector2 ledge_pos_2_;

        [FoldoutGroup("爬墙相关")] [Tooltip("翻越之前X位置偏移值")]
        public float LedgeClimbXOffset1 = 0f;

        [FoldoutGroup("爬墙相关")] [Tooltip("翻越之前Y位置偏移值")]
        public float LedgeClimbYOffset1 = 0f;

        [FoldoutGroup("爬墙相关")] [Tooltip("翻越之后的X位置偏移值")]
        public float LedgeClimbXOffset2 = 0f;

        [FoldoutGroup("爬墙相关")] [Tooltip("翻越之后的Y位置偏移值")]
        public float LedgeClimbYOffset2 = 0f;

        [Header("角色冲刺")][FoldoutGroup("角色冲刺")] [Tooltip("当前是否正在进行冲刺")]
        private bool is_dashing_;

        [FoldoutGroup("角色冲刺")] [Tooltip("冲刺持续时间")]
        public float DashTime;

        [FoldoutGroup("角色冲刺")] [Tooltip("冲刺速度")]
        public float DashSpeed;
        [FoldoutGroup("角色冲刺")][Tooltip("冲刺残影之间的距离")]
        public float DistanceBetweenShadows;
        [FoldoutGroup("角色冲刺")] [Tooltip("冲刺冷却时间")]
        public float DashCoolDown;

        [FoldoutGroup("角色冲刺")] [Tooltip("冲刺持续多长时间")]
        private float dash_timer_left_;

        [FoldoutGroup("角色冲刺")] [Tooltip("上次冲刺坐标")]
        private float last_image_x_pos_;

        [FoldoutGroup("角色冲刺")] [Tooltip("上次冲刺的时间")]
        private float last_dash_=float.MinValue;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            player_input = GetComponent<PlayerInput>();
            animator = GetComponent<Animator>();
            amount_of_jumps_left = AmountOfJumps;
            if (WallHopDirection != Vector2.zero) WallHopDirection.Normalize();

            if (WallJumpDirection != Vector2.zero) WallJumpDirection.Normalize();
        }

        private void Update()
        {
            CheckMovementDirection();
            UpdateAnimations();
            CheckIfCanJump();
            CheckIfWallSlider();
            CheckLedgeClimb();
        }

        private void CheckIfWallSlider()
        {
            is_wall_sliding_ = is_touching_wall_ && Mathf.Approximately(move_input_.x, facing_direction_) &&
                               rb.linearVelocity.y <= 0 && !can_climb_ledge_;
        }

        private void CheckIfCanJump()
        {
            if (is_ground_ && rb.linearVelocity.y <= 0.01f) amount_of_jumps_left = AmountOfJumps;

            if (is_touching_wall_) can_wall_jump_ = true;

            can_normal_jump_ = amount_of_jumps_left > 0;
        }

        public int PlayerFacingDirection()
        {
            return facing_direction_;
        }

        private void FixedUpdate()
        {
            ApplyMovement();
            CheckSurroundings();
            CheckJump();
            CheckDash();

            if (check_jump_multiplier_)
            {
                check_jump_multiplier_ = false;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * VariableJumpHeightMultiplier);
            }
        }

        private void CheckMovementDirection()
        {
            if (is_facing_right && move_input_.x < 0)
                Flip();
            else if (!is_facing_right && move_input_.x > 0) Flip();
            is_walking_ = Mathf.Abs(rb.linearVelocity.x) >= 0.01f;
        }

        private void CheckLedgeClimb()
        {
            // 当检测到边缘并且尚未进入攀爬状态时，触发攀爬
            if (ledge_detected_ && !can_climb_ledge_)
            {
                can_climb_ledge_ = true;

                if (is_facing_right)
                {
                    // 计算右侧攀爬的起始点和结束点
                    ledge_pos_1_ = new Vector2(Mathf.Floor(ledge_pos_bot_.x + WallCheckDistance) - LedgeClimbXOffset1,
                        Mathf.Floor(ledge_pos_bot_.y) + LedgeClimbYOffset1);
                    ledge_pos_2_ = new Vector2(Mathf.Floor(ledge_pos_bot_.x + WallCheckDistance) + LedgeClimbXOffset2,
                        Mathf.Floor(ledge_pos_bot_.y) + LedgeClimbYOffset2);
                }
                else
                {
                    // 计算左侧攀爬的起始点和结束点
                    ledge_pos_1_ = new Vector2(Mathf.Ceil(ledge_pos_bot_.x - WallCheckDistance) + LedgeClimbXOffset1,
                        Mathf.Floor(ledge_pos_bot_.y) + LedgeClimbYOffset1);
                    ledge_pos_2_ = new Vector2(Mathf.Ceil(ledge_pos_bot_.x - WallCheckDistance) - LedgeClimbXOffset2,
                        Mathf.Floor(ledge_pos_bot_.y) + LedgeClimbYOffset2);
                }

                // 锁定玩家控制
                can_move_ = false;
                can_flip_ = false;

                // 触发动画
                animator.SetBool("CanClimbLedge".ToAnimatorHash(), can_climb_ledge_);
            }

            if (can_climb_ledge_) transform.position = ledge_pos_1_;
        }

        public void FinishLedgeClimb()
        {
            can_climb_ledge_ = false;
            transform.position = ledge_pos_2_;
            can_move_ = true;
            can_flip_ = true;
            ledge_detected_ = false;
            animator.SetBool("CanClimbLedge".ToAnimatorHash(), can_climb_ledge_);
        }

        private void ApplyMovement()
        {
            if (!is_ground_ && !is_wall_sliding_ && move_input_.x == 0)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x * AirDragMultiplier, rb.linearVelocity.y);
            else if (can_move_) rb.linearVelocity = new Vector2(move_input_.x * MoveSpeed, rb.linearVelocity.y);


            if (is_wall_sliding_)
                if (rb.linearVelocity.y < -WallSlideSpeed)
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, -WallSlideSpeed);
        }

        private void UpdateAnimations()
        {
            animator.SetBool("IsWalking".ToAnimatorHash(), is_walking_);
            animator.SetFloat("XVelocity".ToAnimatorHash(), rb.linearVelocity.x);
            animator.SetBool("IsGround".ToAnimatorHash(), is_ground_);
            animator.SetFloat("YVelocity".ToAnimatorHash(), rb.linearVelocity.y);
            animator.SetBool("IsWallSliding".ToAnimatorHash(), is_wall_sliding_);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            move_input_ = context.ReadValue<Vector2>();

            if (is_touching_wall_)
                if (!is_ground_ && !Mathf.Approximately(move_input_.x, facing_direction_))
                {
                    can_move_ = false;
                    can_flip_ = false;

                    Timer.Register(TurnTimerSet, () =>
                    {
                        can_move_ = true;
                        can_flip_ = true;
                    });
                }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (is_ground_ || (amount_of_jumps_left > 0 && is_touching_wall_))
                {
                    NormalJump();
                }
                else
                {
                    jump_timer_ = JumpTimerSet;
                    is_attempting_to_jump_ = true;
                }
            }
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (Time.time>=(last_dash_+DashCoolDown))
            {
                AttemptToDash();
            }
        }

        private void AttemptToDash()
        {
            is_dashing_ = true;
            dash_timer_left_ = DashTime;
            last_dash_ = Time.time;

            AfterImagePool.Instance.GetFromPool();
            last_image_x_pos_ = transform.position.x;
        }

        private void CheckDash()
        {
            if (is_dashing_)
            {
                if (dash_timer_left_>0)
                {
                    can_move_ = false;
                    can_flip_ = false;
                    rb.AddForce(new Vector2(DashSpeed * facing_direction_, 0.0f), ForceMode2D.Impulse);
                    dash_timer_left_ -= Time.deltaTime;

                    if (Mathf.Abs(transform.position.x-last_image_x_pos_)>DistanceBetweenShadows)
                    {
                        AfterImagePool.Instance.GetFromPool();
                        last_image_x_pos_ = transform.position.x;
                    }
                }

                if (dash_timer_left_<=0 || is_touching_wall_)
                {
                    is_dashing_ = false;
                    can_move_ = true;
                    can_flip_ = true;
                }
            }
        }

        private void CheckJump()
        {
            if (jump_timer_ > 0)
            {
                // WallJump
                if (!is_ground_ && is_touching_wall_ && move_input_.x != 0 &&
                    !Mathf.Approximately(move_input_.x, facing_direction_)) WallJump();

                if (is_ground_) NormalJump();
            }

            if (is_attempting_to_jump_) jump_timer_ -= Time.fixedDeltaTime;
        }

        private void NormalJump()
        {
            if (can_normal_jump_)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpForce);
                amount_of_jumps_left--;
                jump_timer_ = 0;
                is_attempting_to_jump_ = false;
                check_jump_multiplier_ = true;
            }
        }

        private void WallJump()
        {
            if (can_wall_jump_)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0.0f);
                is_wall_sliding_ = false; // 离开墙体
                amount_of_jumps_left = AmountOfJumps; // 重置跳跃次数
                amount_of_jumps_left--; // 跳跃次数减少
                var force_to_add = new Vector2(WallJumpForce * WallJumpDirection.x * move_input_.x,
                    WallJumpForce * WallJumpDirection.y);
                rb.AddForce(force_to_add, ForceMode2D.Impulse);
                jump_timer_ = 0;
                is_attempting_to_jump_ = false;
                check_jump_multiplier_ = true;
                can_move_ = true;
                can_flip_ = true;
            }
        }

        private void Flip()
        {
            if (!is_wall_sliding_ && can_flip_)
            {
                facing_direction_ *= -1;
                is_facing_right = !is_facing_right;
                transform.Rotate(0.0f, 180.0f, 0.0f);
            }
        }

        private void CheckSurroundings()
        {
            is_ground_ = Physics2D.OverlapCircle(GroundCheck.position, GroundCheckRadius, GroundCheckLayer);
            is_touching_wall_ = Physics2D.Raycast(WallCheck.position, transform.right,
                WallCheckDistance, GroundCheckLayer);
            is_touch_ledge_ = Physics2D.Raycast(LedgeCheck.position, transform.right, WallCheckDistance, GroundCheckLayer);
            if (is_touching_wall_ && !is_touch_ledge_ && !ledge_detected_)
            {
                ledge_detected_ = true;
                ledge_pos_bot_ = WallCheck.position;
            }
        }

        public void DisableFlip()
        {
            can_flip_ = false;
        }
        public void EnableFlip()
        {
            can_flip_ = true;
        }

        // 兼容性更好的版本
        private void OnDrawGizmos()
        {
            if (!DebugMode) return;

            if (GroundCheck)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(GroundCheck.position, GroundCheckRadius);
            }

            if (WallCheck)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(WallCheck.position, transform.right * WallCheckDistance);
            }

            if (LedgeCheck)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(LedgeCheck.position, transform.right * WallCheckDistance);
            }

            // 新增的可视化部分
            if (Application.isPlaying && ledge_detected_)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(ledge_pos_1_, 0.1f);
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(ledge_pos_2_, 0.1f);
                Gizmos.color = Color.white;
                Gizmos.DrawLine(ledge_pos_1_, ledge_pos_2_);
            }
        }
    }
}