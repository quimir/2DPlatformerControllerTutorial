using Audio;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerState.SupperStates;
using ScriptableObjects.PlayerData;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterJumpState : PlayerCharacterAbilityState
    {
        private int amount_of_jumps_left_; // 变量名改为 amount_of_jumps_left_ 更清晰

        public PlayerCharacterJumpState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            amount_of_jumps_left_ = player_data_.AmountOfJumps;
        }

        protected override void OnEnter()
        {
            base.OnEnter();

            player_.PlayerInputHandler.UseJumpInput();
            // 1. 计算当前是第几次跳跃
            // 总跳跃次数 - 剩余跳跃次数 = 已跳跃次数
            // 由于我们即将执行一次跳跃，所以用它作为索引
            int jumpIndex = player_data_.AmountOfJumps - amount_of_jumps_left_;

            // 安全检查，防止数组越界
            if (jumpIndex < player_data_.JumpForces.Length)
            {
                // 2. 【关键】在施加力之前，将Y轴速度清零
                // 这样可以确保每次跳跃的起始速度都是可控的，不会受到下落速度的影响
                core_.GetCharacterComponent<CharacterMovement>().SetVelocityY(0f);

                // 3. 从数组中获取对应的力并施加
                float forceToApply = player_data_.JumpForces[jumpIndex];
                core_.GetCharacterComponent<CharacterMovement>().AddForceY(forceToApply);
            }

            is_ability_done_ = true;
            amount_of_jumps_left_--;
            AudioManager.Instance.PlayAudio(player_data_.JumpBodySound);
            AudioManager.Instance.PlayAudio(player_data_.JumpSound);
            player_.CharacterAirState.StartJumping(); // 通知AirState开始处理长按跳跃逻辑
        }

        public bool CanJump()
        {
            return amount_of_jumps_left_ > 0;
        }
    
        public void ResetAmountOfJumps()
        {
            amount_of_jumps_left_ = player_data_.AmountOfJumps;
        }

        public void DecrementAmountOfJumps() => amount_of_jumps_left_--;
    }
}