using System;
using Characters.Weapons.Core;
using Characters.Weapons.Core.WeaponInterface;
using Characters.Weapons.Data;
using ExTools;
using UnityEngine;

namespace Characters.Weapons
{
    public class PlayerWeapon : WeaponBase,IWeaponAnimator
    {
        [Header("Player Specific")]
        [Tooltip("角色身体的动画对象")] [SerializeField] private GameObject base_game_object_;
        [Tooltip("武器精灵的动画对象")] [SerializeField] private GameObject weapon_sprite_game_object_;

        private Animator base_animator_;
        private Animator weapon_animator_;
        
        public event Action<bool> OnCurrentInputChanged;
        private bool current_input_;

        public bool CurrentInput
        {
            get => current_input_;
            set
            {
                if (current_input_!=value)
                {
                    current_input_ = value;
                    OnCurrentInputChanged?.Invoke(value);
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();

            SubclassAnimator = this;

            if (!base_game_object_) base_game_object_ = transform.Find("Base").gameObject;
            if (!weapon_sprite_game_object_) weapon_sprite_game_object_ = transform.Find("WeaponSprite").gameObject;

            base_animator_ = base_game_object_.GetComponent<Animator>();
            weapon_animator_ = weapon_sprite_game_object_.GetComponent<Animator>();
        }

        public void Initialize(WeaponData_SO data)
        {
            base_animator_.runtimeAnimatorController = data.BaseAnimatorController;
            weapon_animator_.runtimeAnimatorController=data.WeaponAnimatorController;
        }

        public void EnterAttackAnimation(int attackCounter)
        {
            base_animator_.SetBool("Active".ToAnimatorHash(), true);
            base_animator_.SetInteger("Counter".ToAnimatorHash(),attackCounter);
            weapon_animator_.SetBool("Active".ToAnimatorHash(), true);
            weapon_animator_.SetInteger("Counter".ToAnimatorHash(),attackCounter);
        }

        public void ExitAttackAnimation()
        {
            base_animator_.SetBool("Active".ToAnimatorHash(), false);
            weapon_animator_.SetBool("Active".ToAnimatorHash(), false);
        }

        public void PlayBoolAnimation(string animationName, bool value)
        {
            base_animator_.SetBool(animationName.ToAnimatorHash(),value);
            weapon_animator_.SetBool(animationName.ToAnimatorHash(),value);
        }

        public void PlayIntAnimation(string animationName, int value)
        {
            base_animator_.SetInteger(animationName.ToAnimatorHash(),value);
            weapon_animator_.SetInteger(animationName.ToAnimatorHash(),value);
        }

        public void PlayFloatAnimation(string animationName, float value)
        {
            base_animator_.SetFloat(animationName.ToAnimatorHash(),value);
            weapon_animator_.SetFloat(animationName.ToAnimatorHash(),value);
        }

        public void PlayTriggerAnimation(string animationName)
        {
            base_animator_.SetTrigger(animationName.ToAnimatorHash());
            weapon_animator_.SetTrigger(animationName.ToAnimatorHash());       
        }
    }
}
