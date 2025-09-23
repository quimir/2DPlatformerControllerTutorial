using System;
using Characters.Core;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using UnityEngine;

namespace Characters.Weapons.Components
{
    /// <summary>
    /// An abstract base class for defining and managing the behavior of weapon components. This class acts as a
    /// foundational interface for coordinating interaction between weapons, their associated animations, and the core character systems.
    /// It provides lifecycle management and handles various states, such as attack activation.
    /// </summary>
    [RequireComponent(typeof(WeaponManager))]
    public abstract class WeaponComponent : MonoBehaviour
    {
        protected WeaponBase weapon_;

        protected AnimationEventHandler animation_event_handler_;

        protected CharacterCore character_core_;

        protected bool is_attack_active_;

        protected bool is_attack_cool_timer_;

        /// <summary>
        /// 回收事件，如果有需要回收的信息请订阅这个事件，确保当脚本凋亡的时候可以进行所有事件上的清理
        /// </summary>
        public event Action<WeaponComponent> OnDeactivated;

        protected WeaponManager weapon_manager_;

        protected virtual void Awake()
        {
            weapon_ = GetComponent<WeaponBase>();
            is_attack_active_ = false;

            weapon_manager_ = GetComponentInParent<WeaponManager>();
        }

        /// <summary>
        /// Activates the attack phase of the weapon component. This method sets up the state for initiating
        /// weapon-specific behaviors and interactions later to the attack starting phase. It can be overridden
        /// in derived classes for implementing additional functionality related to the start of the attack phase.
        /// </summary>
        protected virtual void HandleEnter()
        {
            is_attack_active_ = true;
        }

        /// <summary>
        /// Deactivates the attack phase of the weapon component. This method manages the state change for
        /// concluding weapon-related behaviors initiated during the attack phase. It can be overridden in derived
        /// classes to include additional functionality specific to the end of the attack phase.
        /// </summary>
        protected virtual void HandleExit()
        {
            is_attack_active_ = false;
        }

        /// <summary>
        /// Initializes the weapon component by performing necessary setup operations. This method prepares the component
        /// to interact with the weapon data, weapon manager, and other associated systems. It can be overridden in
        /// derived classes to extend initialization behavior with component-specific logic.
        /// </summary>
        public virtual void Init()
        {}

        protected virtual void Start()
        {
            character_core_ = weapon_.CoreGameObject.GetComponent<CharacterCore>();
            animation_event_handler_ = weapon_.AnimationEventHandler;

            if (is_attack_cool_timer_)
            {
                return;
            }
        }

        protected virtual void OnEnable()
        {
            weapon_.OnEnter.AddListener(HandleEnter);
            weapon_.OnExit.AddListener(HandleExit);
            weapon_.OnCooldownStarted.AddListener(HandleCooldownStart);
            weapon_.OnCooldownFinished.AddListener(HandleCooldownFinished);
            
            weapon_manager_?.RegisterComponent(this);
            WeaponGenerator.OnWeaponGenerated += HandleWeaponGenerated;
        }

        /// <summary>
        /// 当外部武器被更换的时候激活这个函数，这个事件会早于Start进行激活，可以在这个事件当中获取一些基本引用，以避免因为武器的更换而导致
        /// 无法重定向的行为出现
        /// </summary>
        /// <param name="obj">更换的武器抽象基类，这个抽象基类可以辅助判断是否更换的是该武器</param>
        protected virtual void HandleWeaponGenerated(WeaponBase obj)
        {
            if (obj!=weapon_)
            {
                return;
            }
        }

        protected virtual void HandleCooldownFinished()
        {
            is_attack_cool_timer_ = false;
        }

        protected virtual void HandleCooldownStart()
        {
            is_attack_cool_timer_ = true;
        }

        protected virtual void OnDisable()
        {
            weapon_.OnEnter.RemoveListener(HandleEnter);
            weapon_.OnExit.RemoveListener(HandleExit);
            weapon_.OnCooldownStarted.RemoveListener(HandleCooldownStart);
            weapon_.OnCooldownFinished.RemoveListener(HandleCooldownFinished);
            OnDeactivated?.Invoke(this);
            
            weapon_manager_?.UnregisterComponent(this);
            WeaponGenerator.OnWeaponGenerated -= HandleWeaponGenerated;
        }
    }

    /// <summary>
    /// An abstract base class responsible for defining a weapon's component behavior. This class
    /// manages the interactions between the weapon, its animation event handler, and the associated character core.
    /// </summary>
    public abstract class WeaponComponent<T> : WeaponComponent where T : WeaponComponentData
    {
        /// <summary>
        /// Represents weapon-specific component data associated with a weapon component.
        /// The weapon_data_ variable provides access to configuration or behavior data
        /// for the specific type of weapon component. It retrieves data from the weapon's
        /// associated WeaponData_SO asset, which stores serialized component data.
        /// </summary>
        protected T weapon_data_;

        public override void Init()
        {
            base.Init();
            weapon_data_=weapon_.Data.GetData<T>();
        }

        protected override void Start()
        {
            base.Start();
            Init();
        }
    }
}