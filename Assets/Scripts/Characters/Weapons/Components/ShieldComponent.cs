using System;
using System.Collections.Generic;
using System.Linq;
using Audio.Data;
using Characters.Buff.BuffData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using Characters.Weapons.Core.WeaponInterface;
using Characters.Weapons.Data.WeaponEventPipeline;
using ExTools;
using Scenes.Camera;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class ShieldComponent : WeaponComponent<ShieldComponentData>
    {
        private float current_durability_;
        private bool is_blocking_ = false;
        private float perfect_parry_timer_ = 0f;
        
        private readonly List<ulong> buff_ids_ = new();

        private IWeaponAnimator weapon_animator_;

        protected override void Start()
        {
            base.Start();
            weapon_animator_ = weapon_.SubclassAnimator;
        }

        public override void Init()
        {
            base.Init();
            current_durability_ = weapon_data_.MaxDurability;
        }

        protected override void HandleEnter()
        {
            base.HandleEnter();
            if (is_attack_cool_timer_)
            {
                return;
            }

            is_blocking_ = true;
            perfect_parry_timer_ = weapon_data_.PerfectParryWindow;
            
            character_core_.OnIncomingHit.Subscribe(HandleIncomingHit,PipelinePriority.High);
            
            var buff_handler=character_core_.GetCharacterComponent<CharacterBuffHandler>();
            if (buff_handler && weapon_data_.BlockingStateBuff!=null)
            {
                foreach (var buff in weapon_data_.BlockingStateBuff)
                {
                    if (!buff)
                    {
                        continue;
                    }
                    var buff_info = new BuffInfo(buff, character_core_, character_core_);
                    buff_ids_.Add(buff_info.InstanceId);
                    buff_handler.AddBuff(buff_info);
                }
            }
            
            weapon_animator_.PlayTriggerAnimation(weapon_data_.EnableAnimationName);
        }

        private bool HandleIncomingHit(ref HitResult hitResult)
        {
            if (character_core_.CurrentCombatState==CharacterCombatState.Dodging)
            {
                hitResult.IsDodged = true;
                hitResult.IsHit = false;
                return false;
            }
            
            Vector3 direction_to_source=(hitResult.Source.transform.position-transform.position).normalized;
            float angle=Vector3.Angle(transform.forward,direction_to_source);
            if (angle>weapon_data_.BlockAngle/2)
            {
                return true;// 不在格挡角度，继续执行管道，相当于格挡失败
            }

            bool is_perfect_parry = perfect_parry_timer_ > 0;

            hitResult.IsBlocked = true;
            hitResult.IsHit = false;
            if (is_perfect_parry)
            {
                hitResult.IsParried = true;
            }

            if (hitResult.HitInstigator && hitResult.HitInstigator.TryGetComponent<IDeflectable>(out var deflectable))
            {
                if (is_perfect_parry)
                {
                    deflectable.OnParried(character_core_.gameObject);
                }
                else
                {
                    deflectable.OnBlocked(character_core_.gameObject);
                }
            }
            
            HandleBlockSuccess(hitResult);

            return false;
        }

        private void Update()
        {
            if (perfect_parry_timer_>0)
            {
                perfect_parry_timer_ -= Time.deltaTime;
            }
        }

        private void HandleBlockSuccess(HitResult hitResult)
        {
            bool is_perfect_parry = perfect_parry_timer_ > 0;

            if (weapon_data_.FeedbackData)
            {
                if (is_perfect_parry)
                {
                    if (weapon_animator_!=null)
                    {
                        if (!string.IsNullOrEmpty(weapon_data_.PerfectBlockAnimationName))
                        {
                            weapon_animator_.PlayTriggerAnimation(weapon_data_.PerfectBlockAnimationName);
                        }
                    }
                    TriggerFeedback(weapon_data_.FeedbackData.PerfectParryAudio,
                        weapon_data_.FeedbackData.PerfectParryShake);
                }
                else
                {
                    if (weapon_animator_!=null)
                    {
                        if (!string.IsNullOrEmpty(weapon_data_.BlockAnimationName))
                        {
                            weapon_animator_.PlayTriggerAnimation(weapon_data_.BlockAnimationName);
                        }
                    }
                    TriggerFeedback(weapon_data_.FeedbackData.BlockSuccessAudio,weapon_data_.FeedbackData.BlockSuccessShake);
                }
            }

            if (!is_perfect_parry)
            {
                current_durability_ -= weapon_data_.DurabilityCostPerBlock;

                if (weapon_data_.SelfDebuffOnBlock!=null)
                {
                    if (character_core_.TryGetCharacterComponent<CharacterBuffHandler>(out var comp))
                    {
                        foreach (var buff_data in weapon_data_.SelfDebuffOnBlock)
                        {
                            comp.AddBuff(new BuffInfo(buff_data, character_core_, character_core_));
                        }
                    }
                }
            }

            if (current_durability_<=0)
            {
                weapon_.Exit();
                weapon_.ApplyExistingCooldown(weapon_data_.CooldownDuration);
                if (weapon_data_.FeedbackData)
                {
                    TriggerFeedback(weapon_data_.FeedbackData.ShieldBreakAudio,weapon_data_.FeedbackData.ShieldBreakShake);
                }

                if (weapon_animator_!=null)
                {
                    if (!string.IsNullOrEmpty(weapon_data_.BrokenAnimationName))
                    {
                        weapon_animator_.PlayTriggerAnimation(weapon_data_.BrokenAnimationName);
                    }
                }
            }
        }

        private void TriggerFeedback(AudioClipData weapon_audio, CameraShake shake)
        {
            if (weapon_audio != null && weapon_audio.clip && weapon_data_.FeedbackData.AudioEvent != null)
            {
                weapon_data_.FeedbackData.AudioEvent.OnPlayAudio.Invoke(weapon_audio,null);
            }
            if (weapon_data_.FeedbackData.cameraShakeEventSo != null)
            {
                weapon_data_.FeedbackData.cameraShakeEventSo.RaiseShakeEvent(shake);
            }
        }

        protected override void HandleExit()
        {
            base.HandleExit();
            if (!is_blocking_)
            {
                return;
            }

            is_blocking_ = false;
            perfect_parry_timer_ = 0f;

            var buff_handler = character_core_.GetCharacterComponent<CharacterBuffHandler>();
            if (buff_handler!=null&&weapon_data_.BlockingStateBuff!=null)
            {
                foreach (var buff_id in buff_ids_.ToList())
                {
                    buff_handler.RemoveBuff(buff_id);
                }
                
                buff_ids_.Clear();
            }
            
            character_core_.OnIncomingHit.Unsubscribe(HandleIncomingHit);
        }
    }
}