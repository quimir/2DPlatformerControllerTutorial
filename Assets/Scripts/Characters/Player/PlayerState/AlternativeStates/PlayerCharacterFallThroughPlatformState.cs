using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.AlternativeStates
{
    public class PlayerCharacterFallThroughPlatformState : PlayerCharacterBaseState
    {
        // 这个延迟时间应该很短，只需要确保角色在物理上已经开始下落即可
        private float state_exit_delay_ = 0.3f; 

        public PlayerCharacterFallThroughPlatformState(PlayerFiniteStateMachine.Player player, PlayerData_SO player_data) 
            : base(player, player_data)
        {
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            start_time_ = Time.time;

            // 触发外部的协程来处理碰撞忽略的逻辑
            // 状态本身只负责延迟转换
            player_.PassThroughPlatform();

            state_exit_delay_ = player_data_.PlatformRecoveryTime;
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            // 【核心逻辑】
            // 只有当经过了指定的延迟时间后，才允许状态机转换到 AirState
            // 这给了物理引擎足够的时间让角色离开平台表面
            if (Time.time >= start_time_ + state_exit_delay_)
            {
                return player_.CharacterAirState;
            }

            // 如果在掉落的时候刚好变为了地面，那么切换为Idle模式
            if (core_.GetCharacterComponent<CharacterCollisionSenses>().IsGround)
            {
                return player_.CharacterIdleState;
            }

            // 在延迟期间，不允许切换到任何其他状态，强制角色下落
            return null; 
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            // 在下穿过程中，可能希望禁用水平移动，让下落更自然
            core_.GetCharacterComponent<CharacterMovement>().SetVelocityX(0);
        }
    }
}
