using System;
using Characters.Core;
using Characters.Weapons.Core.WeaponInterface;
using Characters.Weapons.Data;
using Characters.Weapons.Data.WeaponEventPipeline;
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

        [SerializeField] private WeaponData_SO data_;
        public WeaponData_SO Data => data_;

        [SerializeField] private GameObject core_game_object_;
        public GameObject CoreGameObject => core_game_object_;

        [SerializeField] private WeaponUI_SO ui_so_data_;

        public WeaponUI_SO UIData => ui_so_data_;

        private AnimationEventHandler animation_event_handler_;

        public AnimationEventHandler AnimationEventHandler => animation_event_handler_;

        #endregion

        #region Unity事件

        public UnityEvent OnExit; // 攻击流程正确的结束为退出
        public UnityEvent OnEnter;
        public UnityEvent OnCooldownStarted;
        public UnityEvent OnCooldownFinished;
        public UnityEvent OnEnterFailed;

        #endregion

        public int CurrentAttackCounter { get; private set; }

        // 现在只表示攻击动画是否激活
        public bool IsAttackActive { get; private set; }

        /// <summary>
        /// Provides a reference to the animation handler specific to the weapon subclass.
        /// This interface-driven property allows the underlying weapon implementation to define
        /// and execute animations corresponding to its particular functionality and states,
        /// such as attack sequences, entry/exit transitions, or cooldown behaviors.
        /// </summary>
        /// <remarks>
        /// The <see cref="SubclassAnimator"/> property is an abstraction layer facilitated by
        /// the <see cref="IWeaponAnimator"/> interface. It ensures that any weapon-specific
        /// animations are encapsulated and customizable by the subclass implementation.
        /// The property is essential for managing animations tied to weapon lifecycle events
        /// like entry, exit, and cooldown sequences.
        /// </remarks>
        public IWeaponAnimator SubclassAnimator { get; protected set; }

        [SerializeField] private float attack_counter_reset_timer = 1f;
        private Timer attack_reset_timer_;

        private float weapon_cool_timer_;

        private float left_weapon_cool_timer_;

        public bool IsOnCooldown { get; private set; }

        private Timer cooldown_timer_;
        public float RemainingCooldown { get; private set; }

        /// <summary>
        /// Event pipeline that is triggered whenever a hit is received during combat interactions.
        /// This pipeline allows subscribers to handle and respond to the specific details
        /// of the hit, such as damage calculations, visual effects, audio feedback, or any
        /// custom behavior related to the hit event.
        /// </summary>
        /// <remarks>
        /// This event is used in conjunction with the <see cref="HitResult"/> structure, which provides
        /// data about the source of the hit, the target, the position of the hit, and additional
        /// contextual information.
        /// </remarks>
        public readonly EventPipeline<HitResult> OnHitReceived = new();

        /// <summary>
        /// A reference-based event pipeline that is invoked when a hit event occurs during combat interactions.
        /// This pipeline enables subscribers to modify the <see cref="HitResult"/> data by passing it as a reference,
        /// allowing for dynamic alterations to the hit event, such as modifying damage values, critical hit status,
        /// or other event-specific adjustments.
        /// </summary>
        /// <remarks>
        /// The <see cref="OnHitReceivedRef"/> pipeline provides more flexibility by allowing direct modification of the
        /// hit information through the reference of the <see cref="HitResult"/> struct. It can be used in scenarios
        /// where hits need to be processed with direct data alterations before finalization.
        /// </remarks>
        public readonly EventPipelineRef<HitResult> OnHitReceivedRef = new();
        
        protected CharacterCore character_core_;

        protected virtual void Awake()
        {
            animation_event_handler_ = GetComponentInChildren<AnimationEventHandler>();
            if (!core_game_object_) core_game_object_ = transform.root.Find("Core").gameObject;
            character_core_ = core_game_object_.GetComponent<CharacterCore>();
        }

        public virtual void SetWeaponData(WeaponData_SO data)
        {
            if (data && data_ != data)
            {
                data_ = data;
                SubclassAnimator?.Initialize(data_);
                ui_so_data_.StartWeaponChangeImage(data_.GetWeaponIcon());
            }
        }

        /// <summary>
        /// Applies a cooldown to the weapon if the specified duration is greater than zero.
        /// </summary>
        /// <param name="cooldown">The duration of the cooldown in seconds. If this value is greater than zero, the cooldown is applied to the weapon.</param>
        public void ApplyExistingCooldown(float cooldown)
        {
            if (cooldown > 0) ApplyCooldown(cooldown);
        }

        /// <summary>
        /// Resets the weapon's cooldown state, marking it as no longer on cooldown and clearing any remaining cooldown duration.
        /// Cancels any active cooldown timer and resets associated UI components if applicable.
        /// </summary>
        public void ResetCooldown()
        {
            IsOnCooldown = false;
            RemainingCooldown = 0f;

            cooldown_timer_?.Cancel();
            cooldown_timer_ = null;

            if (ui_so_data_) ui_so_data_.ResetWeaponCol();
        }

        private void Update()
        {
            // 每一帧更新冷却
            if (IsOnCooldown && RemainingCooldown > 0) RemainingCooldown -= Time.deltaTime;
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

            SubclassAnimator?.EnterAttackAnimation(CurrentAttackCounter);
            OnEnter?.Invoke();
        }

        protected virtual void OnEnable()
        {
            attack_reset_timer_ = Timer.Register(attack_counter_reset_timer, () => { CurrentAttackCounter = 0; },
                isLooped: true);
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
            if (!IsAttackActive) return;

            IsAttackActive = false;

            SubclassAnimator?.ExitAttackAnimation();
            CurrentAttackCounter = (CurrentAttackCounter + 1) % Data.NumberOfAttacks;

            attack_reset_timer_?.Resume();

            OnExit?.Invoke();

            if (weapon_cool_timer_ > 0f) ApplyCooldown(weapon_cool_timer_);
        }

        private void ApplyCooldown(float cooldown)
        {
            IsOnCooldown = true;
            RemainingCooldown = cooldown;
            OnCooldownStarted?.Invoke();
            ui_so_data_.StartWeaponCool(cooldown);

            cooldown_timer_?.Cancel();

            cooldown_timer_ = Timer.Register(cooldown, () =>
            {
                IsOnCooldown = false;
                RemainingCooldown = 0f;
                OnCooldownFinished?.Invoke();
            });
        }

        private void OnDisable()
        {
            attack_reset_timer_?.Cancel();
            animation_event_handler_.OnAnimationFinished -= Exit;
            cooldown_timer_?.Cancel();
        }

        public void SetUIShake(ShakeMode mode, float duration, float magnitude)
        {
            ui_so_data_.StartWeaponUIShaker(mode, duration, magnitude);
        }

        /// <summary>
        /// Initiates the processing of a hit result by applying the specified hit interaction logic with the associated character core.
        /// </summary>
        /// <param name="hit_result">The structure containing data about the hit, including details like the target character, position, and whether the hit is critical or successful.</param>
        public void InitiateHit(HitResult hit_result)
        {
            character_core_?.ProcessAttackInteraction(ref hit_result);
        }

        /// <summary>
        /// Finalizes the hit process for the weapon by invoking associated event pipelines.
        /// </summary>
        /// <param name="hitResult">The result of the hit, containing contextual information such as the source weapon, target, payload, and hit position.</param>
        public void FinalizeHit(HitResult hitResult)
        {
            // 优先处理会更改的值，再处理不会更改的值以保证安全
            OnHitReceivedRef?.Invoke(ref hitResult);
            OnHitReceived?.Invoke(hitResult);
        }
    }
}