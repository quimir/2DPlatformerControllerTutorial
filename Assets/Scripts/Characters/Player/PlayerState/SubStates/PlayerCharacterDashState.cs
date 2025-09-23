using Audio;
using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using ExTools;
using Manager;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterDashState : PlayerCharacterAbilityState
    {
        private bool can_dash_ = true;
        private bool dash_input_stop_;

        private float last_dash_time_;

        private bool is_holding_;
        private Vector2 dash_direction_;
        private Vector2 dash_direction_input_;
        private Vector2 last_AI_position_;

        private float original_time_scale_;
        private float original_linear_damping_;

        public float DashStartTime { get; private set; }

        // 新增一个状态标志，用于在 FixedUpdate 中应用速度
        private bool should_apply_velocity_;

        private readonly CharacterMovement character_movement_;

        public PlayerCharacterDashState(PlayerFiniteStateMachine.Player player,
            PlayerData_SO player_data) : base(player, player_data)
        {
            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            
            can_dash_ = false;
            player_.PlayerInputHandler.UseDashInput();

            is_holding_ = true;
            dash_direction_ = Vector2.right * character_movement_.FacingDirection;

            original_linear_damping_ = character_movement_.Rigidbody.linearDamping;
            original_time_scale_ = Time.timeScale;
            Time.timeScale = player_data_.DashHoldTimeScale;
            DashStartTime = Time.unscaledTime;

            should_apply_velocity_ = false; // 初始时不施加速率
            player_.DashDirectionIndicator.gameObject.SetActive(true);

            root_animator_.SetBool("InAir".ToAnimatorHash(), true);
        }

        protected override CharacterBaseState OnUpdate()
        {
            var base_state = base.OnUpdate();
            if (base_state != null) return base_state;

            if (is_holding_)
            {
                dash_direction_input_ = player_.PlayerInputHandler.RawDashDirectionInput;
                dash_input_stop_ = player_.PlayerInputHandler.DashInputStop;

                if (dash_direction_input_.sqrMagnitude > 0.01f)
                    dash_direction_ = SnapTo8Directions(dash_direction_input_);

                var angle = Vector2.SignedAngle(Vector2.right, dash_direction_);
                player_.DashDirectionIndicator.rotation = Quaternion.Euler(0f, 0f, angle - 45f);

                // 当冲刺触发时
                if (dash_input_stop_ || Time.unscaledTime >= DashStartTime + player_data_.DashMaxHoldTime)
                {
                    is_holding_ = false;
                    Time.timeScale = original_time_scale_; // 恢复时间
                    DashStartTime = Time.time;
                    character_movement_.CheckShouldFlip(Mathf.RoundToInt(dash_direction_.x));
                    character_movement_.Rigidbody.linearDamping = player_data_.DashDrag;

                    // 设置标志，而不是直接设置速度
                    should_apply_velocity_ = true;
                    PlaceAfterImage();
                    AudioManager.Instance.PlayAudio(player_data_.DashSound);
                }
            }
            else // 冲刺已经开始
            {
                CheckIfShouldPlaceAfterImage();

                // === 计时逻辑 (保留在 Update) ===
                if (Time.time >= DashStartTime + player_data_.DashTime)
                {
                    character_movement_.Rigidbody.linearDamping = original_linear_damping_;
                    should_apply_velocity_ = false; // 停止施加速率
                    is_ability_done_ = true;
                    last_dash_time_ = Time.time;
                }
            }

            return null;
        }

        private Vector2 SnapTo8Directions(Vector2 direction)
        {
            // 1. 计算输入方向与 Vector2.right (x轴正方向) 之间的角度
            var angle = Vector2.SignedAngle(Vector2.right, direction);

            // 2. 将角度四舍五入到最近的45度倍数
            //    (angle / 45.0f) -> 计算出有多少个45度
            //    Mathf.Round(...) -> 四舍五入到最近的整数
            //    * 45.0f -> 转换回角度
            var snapped_angle = Mathf.Round(angle / 45.0f) * 45.0f;

            // 3. 将角度转换为弧度
            var snapped_radians = snapped_angle * Mathf.Deg2Rad;

            // 4. 从弧度计算出新的方向向量
            return new Vector2(Mathf.Cos(snapped_radians), Mathf.Sin(snapped_radians));
        }

        protected override void OnUpdateAnimator()
        {
            base.OnUpdateAnimator();
            root_animator_.SetFloat("YVelocity".ToAnimatorHash(), character_movement_.Rigidbody.linearVelocity.y);
            root_animator_.SetFloat("XVelocity".ToAnimatorHash(), Mathf.Abs(character_movement_.Rigidbody.linearVelocity.x));
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            // === 物理部分 (迁移到 OnFixedUpdate) ===
            if (should_apply_velocity_) character_movement_.SetVelocity(player_data_.DashVelocity, dash_direction_);
        }

        protected override void OnExit()
        {
            base.OnExit();

            if (character_movement_.Rigidbody.linearVelocity.y > 0)
            {
                character_movement_.SetVelocityY(character_movement_.Rigidbody.linearVelocity.y *
                                                 player_data_.DashEndYMultiplier);
                ;
            }

            player_.DashDirectionIndicator.gameObject.SetActive(false);
            Time.timeScale = original_time_scale_;
            character_movement_.Rigidbody.linearDamping = original_linear_damping_;
            root_animator_.SetBool("InAir".ToAnimatorHash(), false);
        }

        private void CheckIfShouldPlaceAfterImage()
        {
            if (Vector2.Distance(player_.transform.position, last_AI_position_) >=
                player_data_.DashDistBetweenAfterImages) PlaceAfterImage();
        }

        private void PlaceAfterImage()
        {
            AfterImagePool.Instance.GetFromPool();
            last_AI_position_ = player_.transform.position;
        }

        public bool CheckIfCanDash()
        {
            return can_dash_ && Time.time >= last_dash_time_ + player_data_.DashCoolDown;
        }

        public void ResetDashCooldown()
        {
            can_dash_ = true;
        }
    }
}