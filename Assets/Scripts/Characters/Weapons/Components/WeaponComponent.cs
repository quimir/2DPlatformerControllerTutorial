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

        protected virtual void HandleEnter()
        {
            is_attack_active_ = true;
        }

        protected virtual void HandleExit()
        {
            is_attack_active_ = false;
        }
        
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