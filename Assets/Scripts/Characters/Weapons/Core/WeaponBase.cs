using Characters.Weapons.Data;
using UI.PlayerWeapon;
using UnityEngine;
using UnityEngine.Events;
using UnityTimer;

namespace Characters.Weapons.Core
{
    [RequireComponent(typeof(WeaponGenerator))]
    public abstract class WeaponBase : MonoBehaviour
    {
        #region 外部引用

        [SerializeField]private WeaponData_SO data_;
        public WeaponData_SO Data => data_;
        
        [SerializeField] private GameObject core_game_object_;
        public GameObject CoreGameObject => core_game_object_;
        
        [SerializeField] private WeaponUI_SO ui_so_data_;
        
        public WeaponUI_SO UIData => ui_so_data_;
        
        private AnimationEventHandler animation_event_handler_;
        
        public AnimationEventHandler AnimationEventHandler => animation_event_handler_;

        #endregion

        #region Unity事件

        public UnityEvent OnExit;// 攻击流程正确的结束为退出
        public UnityEvent OnEnter;
        public UnityEvent OnCooldownStarted;
        public UnityEvent OnCooldownFinished;
        public UnityEvent OnEnterFailed;

        #endregion
        
        public int CurrentAttackCounter { get; private set; }
        // 现在只表示攻击动画是否激活
        public bool IsAttackActive { get; private set; }

        protected IWeaponAnimator subclass_animator_;

        [SerializeField] private float attack_counter_reset_timer = 1f;
        private Timer attack_reset_timer_;
        
        private float weapon_cool_timer_;
        
        public bool IsOnCooldown { get; private set; }

        protected virtual void Awake()
        {
            animation_event_handler_ = GetComponentInChildren<AnimationEventHandler>();
            if (!core_game_object_)
            {
                core_game_object_=transform.root.Find("Core").gameObject;
            }
        }

        public virtual void SetWeaponData(WeaponData_SO data)
        {
            if (data && data_!=data)
            {
                data_ = data;
                subclass_animator_?.Initialize(data_);
                ui_so_data_.StartWeaponChangeImage(data_.GetWeaponIcon());
            }
        }

        public void SetWeaponCoolTime(float coolTime)
        {
            weapon_cool_timer_=coolTime;
        }

        /// <summary>
        /// Handles the activation of the weapon's attack logic.
        /// </summary>
        /// <remarks>
        /// This method is responsible for starting the attack process for the weapon. It ensures that the attack is not already active,
        /// pauses any existing attack reset timer, triggers the appropriate attack animation using the animator, and invokes the OnEnter event.
        /// </remarks>
        public virtual void Enter()
        {
            if (IsOnCooldown)
            {
                ui_so_data_.StartWeaponAttackAttemptedOnCooldown();
                OnEnterFailed?.Invoke();
                return;
            }
            
            if (IsAttackActive)
            {
                OnEnterFailed?.Invoke();
                return;
            }

            IsAttackActive = true;
            attack_reset_timer_?.Pause();
            
            subclass_animator_?.EnterAttackAnimation(CurrentAttackCounter);
            OnEnter?.Invoke();
        }

        protected virtual void OnEnable()
        {
            attack_reset_timer_=Timer.Register(attack_counter_reset_timer, () => { CurrentAttackCounter = 0;},isLooped:true);
            attack_reset_timer_.Pause();
            animation_event_handler_.OnAnimationFinished += Exit;
        }

        /// <summary>
        /// Handles the deactivation of the weapon's attack logic.
        /// </summary>
        /// <remarks>
        /// This method is responsible for concluding the attack process for the weapon. It ensures that the weapon is in an active attack state,
        /// triggers the appropriate exit attack animation using the animator, updates the attack counter, resumes the attack reset timer,
        /// and invokes the OnExit event.
        /// </remarks>
        public virtual void Exit()
        {
            if (!IsAttackActive)
            {
                return;
            }

            IsAttackActive = false;
            
            subclass_animator_?.ExitAttackAnimation();
            CurrentAttackCounter=(CurrentAttackCounter+1)%Data.NumberOfAttacks;
            
            attack_reset_timer_?.Resume();
            
            OnExit?.Invoke();

            if (weapon_cool_timer_>0f)
            {
                IsOnCooldown = true;
                OnCooldownStarted?.Invoke();
                ui_so_data_.StartWeaponCool(weapon_cool_timer_);

                Timer.Register(weapon_cool_timer_, () =>
                {
                    IsOnCooldown = false;
                    OnCooldownFinished?.Invoke();// 广播CD结束事件
                });
            }
        }

        private void OnDisable()
        {
            attack_reset_timer_?.Cancel();
            animation_event_handler_.OnAnimationFinished -= Exit;
        }

        public void SetUIShake(ShakeMode mode, float duration, float magnitude)
        {
            ui_so_data_.StartWeaponUIShaker(mode, duration, magnitude);
        }
    }
}
