using Audio.Data;
using UnityEngine;

namespace ScriptableObjects.PlayerData
{
    [CreateAssetMenu(fileName = "NewPlayerData", menuName = "Characters/PlayerData/BaseData")]
    public class PlayerData_SO : ScriptableObject
    {
        [Header("Move State")] public float MovementVelocity = 10f;

        [Header("Jump State")] [Tooltip("跳跃速度")]
        public float[] JumpForces;

        public float JumpVelocity = 15f;

        [Tooltip("最大允许跳跃次数")] public int AmountOfJumps = 2;
        [Tooltip("角色跳跃时本体的音效")] public AudioClipData JumpBodySound;
        [Tooltip("角色跳跃时跳跃的音效")] public AudioClipData JumpSound;

        [Header("Wall Jump State")] public float WallJumpVelocity = 20f;
        public float WallJumpTime = 0.2f;
        public Vector2 WallJumpAngle = new(1, 2);

        [Header("In Air State")] [Tooltip("土狼时间")]
        public float CoyoteTime = 0.2f;

        [Tooltip("空中限制X轴速度防止脚滑行为出现")] public float AirControlXMultiplier = 0.8f;

        [Tooltip("空中时的重力衰减")] public float VariableJumpHeightMultiplier = 0.5f;

        [Header("Wall Slide State")] [Tooltip("挂墙下落速度")]
        public float WallSlideVelocity = 3f;
        [Tooltip("墙壁滑行音效")] public AudioClipData WallSlideSound;

        [Header("Wall Climb State")] [Tooltip("墙壁攀岩速度")]
        public float WallClimbVelocity = 3f;
        [Tooltip("角色攀岩音效")]public AudioClipData WallClimbSound;
        [Tooltip("角色翻越音效")] public AudioClipData WallLedgeClimbSound;

        [Header("Ledge Climb State")] public Vector2 StartOffset;
        public Vector2 StopOffset;

        [Header("Dash State")] public float DashCoolDown = 0.5f;
        public float DashMaxHoldTime = 1f;
        public float DashHoldTimeScale = 0.25f;
        public float DashTime = 0.2f;
        public float DashVelocity = 30f;
        public float DashDrag = 10f;
        public float DashEndYMultiplier = 0.2f;
        public float DashDistBetweenAfterImages = 0.5f;
        [Tooltip("角色冲刺音效")]public AudioClipData DashSound;

        [Header("Crouch States")] public float CrouchMovementVelocity = 5f;
        public float CrouchColliderHeight = 0.8f;
        public Vector2 CrouchColliderOffset;

        [Tooltip("玩家离开平台的恢复时间")] public float PlatformRecoveryTime = 0.3f;
    }
}