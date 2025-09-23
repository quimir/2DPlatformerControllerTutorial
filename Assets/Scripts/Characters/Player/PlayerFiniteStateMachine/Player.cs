using System;
using System.Collections;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerState.AlternativeStates;
using Characters.Player.PlayerState.SubStates;
using Characters.Weapons;
using Characters.Weapons.Core;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerFiniteStateMachine
{
    public class Player : MonoBehaviour
    {
        #region 状态引用

        private PlayerStateMachine StateMachine { get; set; }

        public PlayerCharacterIdleState CharacterIdleState { get; private set; }
        public PlayerCharacterMoveState CharacterMoveState { get; private set; }
        public PlayerCharacterJumpState CharacterJumpState { get; private set; }
        public PlayerCharacterLandState CharacterLandState { get; private set; }
        public PlayerCharacterAirState CharacterAirState { get; private set; }
        public PlayerCharacterWallSlideState CharacterWallSlideState { get; private set; }
        public PlayerCharacterWallClimbState CharacterWallClimbState { get; private set; }
        public PlayerCharacterWallGrabState CharacterWallGrabState { get; private set; }
        public PlayerCharacterWallJumpState CharacterWallJumpState { get; private set; }

        public PLayerLedgeClimbState LedgeClimbState { get; private set; }

        public PlayerCharacterDashState CharacterDashState { get; private set; }

        public PlayerCharacterCrouchIdleState CharacterCrouchIdleState { get; private set; }
        public PlayerCharacterCrouchMoveState CharacterCrouchMoveState { get; private set; }
        public PlayerCharacterAttackState PrimaryCharacterAttackState { get; private set; }
        public PlayerCharacterAttackState SecondaryCharacterAttackState { get; private set; }

        public PlayerCharacterFallThroughPlatformState CharacterFallThroughPlatformState { get; private set; }

        [SerializeField] private PlayerData_SO player_data_;

        private Coroutine ignore_collider_coroutine_;

        #endregion

        #region 组件引用

        public CharacterCore CharacterCore { get; private set; }
        public Animator Animator { get; private set; }
        public PlayerInputHandler PlayerInputHandler { get; private set; }
        public Rigidbody2D Rigidbody2D { get; private set; }
        public Transform DashDirectionIndicator { get; private set; }
        public BoxCollider2D MainBoxCollider { get; private set; }

        public Collider2D Collider { get; private set; }

        #endregion

        [SerializeField] [Tooltip("是否显示Gizmos")]
        private bool DebugGizmos;

        private WeaponBase primary_weapon_;
        private WeaponBase secondary_weapon_;

        [SerializeField] private GameObject PrimaryWeaponObject;
        [SerializeField] private GameObject SecondaryWeaponObject;
        [SerializeField] private GameObject DashDirectionIndicatorObject;

        private void Awake()
        {
            CharacterCore = GetComponentInChildren<CharacterCore>();
            Animator = GetComponent<Animator>();
            PlayerInputHandler = GetComponent<PlayerInputHandler>();
            Rigidbody2D = GetComponent<Rigidbody2D>();
            DashDirectionIndicator = DashDirectionIndicatorObject
                ? DashDirectionIndicatorObject.transform
                : transform.Find("DashDirectionIndicator");
            MainBoxCollider = GetComponent<BoxCollider2D>();

            primary_weapon_ = PrimaryWeaponObject
                ? PrimaryWeaponObject.GetComponent<WeaponBase>()
                : transform.Find("PrimaryWeapon").GetComponent<WeaponBase>();

            secondary_weapon_ = SecondaryWeaponObject
                ? SecondaryWeaponObject.GetComponent<WeaponBase>()
                : transform.Find("SecondaryWeapon").GetComponent<WeaponBase>();

            Collider = GetComponent<Collider2D>();
        }

        private void Start()
        {
            if (Rigidbody2D.sleepMode != RigidbodySleepMode2D.NeverSleep)
                Rigidbody2D.sleepMode = RigidbodySleepMode2D.NeverSleep;

            StateMachine = new PlayerStateMachine();
            CharacterIdleState = new PlayerCharacterIdleState(this, player_data_);
            CharacterMoveState = new PlayerCharacterMoveState(this, player_data_);
            CharacterJumpState = new PlayerCharacterJumpState(this, player_data_);
            CharacterAirState = new PlayerCharacterAirState(this, player_data_);
            CharacterLandState = new PlayerCharacterLandState(this, player_data_);
            CharacterWallSlideState = new PlayerCharacterWallSlideState(this, player_data_);
            CharacterWallClimbState = new PlayerCharacterWallClimbState(this, player_data_);
            CharacterWallGrabState = new PlayerCharacterWallGrabState(this, player_data_);
            CharacterWallJumpState = new PlayerCharacterWallJumpState(this, player_data_);
            LedgeClimbState = new PLayerLedgeClimbState(this, player_data_);
            CharacterDashState = new PlayerCharacterDashState(this, player_data_);
            CharacterCrouchIdleState = new PlayerCharacterCrouchIdleState(this, player_data_);
            CharacterCrouchMoveState = new PlayerCharacterCrouchMoveState(this, player_data_);
            PrimaryCharacterAttackState =
                new PlayerCharacterAttackState(this, player_data_, primary_weapon_, CombatInputs.kPrimary);
            SecondaryCharacterAttackState =
                new PlayerCharacterAttackState(this, player_data_, secondary_weapon_, CombatInputs.kSecondary);
            CharacterFallThroughPlatformState = new PlayerCharacterFallThroughPlatformState(this, player_data_);
            
            CharacterCore.GetCharacterComponent<CharacterHealthComponent>().OnDeath+=OnOnDeath;

            StateMachine.Initialize(CharacterIdleState);
        }

        private void OnOnDeath(EffectContext obj)
        {
            StateMachine.DisableUpdate = true;
        }

        private void Update()
        {
            StateMachine.LogicUpdate();
        }

        private void FixedUpdate()
        {
            StateMachine.PhysicsUpdate();
        }

        private void LateUpdate()
        {
            StateMachine.TransitionStateIfRequested();
        }

        public void SetColliderSizeHeight(float height)
        {
            var center = MainBoxCollider.offset;
            var work_space = new Vector2(MainBoxCollider.size.x, height);

            center.y += (height - MainBoxCollider.size.y) / 2;

            MainBoxCollider.size = work_space;
            MainBoxCollider.offset = center;
        }

        public void PassThroughPlatform()
        {
            if (ignore_collider_coroutine_ != null) StopCoroutine(ignore_collider_coroutine_);
            ignore_collider_coroutine_ = StartCoroutine(IgnorePlatformCollision());
        }

        private IEnumerator IgnorePlatformCollision()
        {
            // 1. 检测脚下的平台
            // 使用一个向下的 BoxCast 来精确找到玩家脚下的平台
            var player_collider = Collider;
            var hit = Physics2D.BoxCast(player_collider.bounds.center, player_collider.bounds.size, 0f, Vector2.down,
                0.1f, CharacterCore.GetCharacterComponent<CharacterCollisionSenses>().OneWayCheckMask);

            if (hit.collider)
            {
                // 2. 设置忽略碰撞
                Physics2D.IgnoreCollision(player_collider, hit.collider, true);

                // 3. 等待短暂时间后恢复
                yield return new WaitForSeconds(0.3f); // 给予玩家足够的时间掉下去

                Physics2D.IgnoreCollision(player_collider, hit.collider, false);
            }
        }

        private void OnDisable()
        {
            if (CharacterCore)
            {
                if (CharacterCore.TryGetCharacterComponent<CharacterHealthComponent>(out var healthComponent))
                {
                    healthComponent.OnDeath-=OnOnDeath;
                }
            }
        }

        #region Animation Trigger Functions

        private void AnimationTrigger()
        {
            StateMachine.CurrentCharacterState.OnAnimationTrigger();
        }

        private void AnimationFinishTrigger()
        {
            StateMachine.CurrentCharacterState.OnAnimationFinishTrigger();
        }

        #endregion

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Trap"))
                CharacterCore.GetCharacterComponent<CharacterHealthComponent>().ProcessEffect(
                    new DamageEffectContext(CharacterCore, CharacterCore, 1000f, 0, false, EffectSourceType.kSystem));
        }
    }
}