using System;
using System.Collections.Generic;
using Audio;
using Audio.Data;
using Characters.Core;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class WeaponAudio : WeaponComponent<WeaponAudioData>
    {
        private WeaponChargeComponent charge_component_;
        private WeaponActionHitBox hit_box_;
        private WeaponDamage damage_component_;
        
        protected override void Start()
        {
            base.Start();
            charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
            hit_box_ = weapon_manager_.GetWeaponComponent<WeaponActionHitBox>();
            damage_component_ = weapon_manager_.GetWeaponComponent<WeaponDamage>();
            
            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            if (charge_component_!=null)
            {
                charge_component_.OnHoldStart += HandleChargeStart;
                charge_component_.OnHoldFinish += HandleChargeFinish;
            }

            if (hit_box_)
            {
                hit_box_.OnDetectedCharacter += HandleHit;
            }

            if (damage_component_)
            {
                damage_component_.OnDamageDealt += HandleDamage;
                damage_component_.OnHitInvincible += HandleHitInvincible;
            }
        }

        private void HandleHitInvincible(CharacterCore obj)
        {
            if (weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitAudioTrigger!=HitAudioTrigger.kOnDamageDealt)
            {
                return;
            }
            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitInvincibleAudio;
            PlayAudio(audio_data);
        }

        private void HandleDamage(CharacterCore obj)
        {
            if (weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitAudioTrigger!=HitAudioTrigger.kOnDamageDealt)
            {
                return;
            }

            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitAudio;
            PlayAudio(audio_data);
        }

        private void HandleHit(CharacterCore obj)
        {
            if (weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitAudioTrigger != HitAudioTrigger.kOnHit)
            {
                return;
            }
            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].HitAudio;
            PlayAudio(audio_data);
        }
        
        // 封装播放逻辑，避免代码重复
        private void PlayAudio(AudioClipData audio_data)
        {
            if (audio_data != null && audio_data.clip)
            {
                weapon_data_.player_audio_event_.OnPlayAudio.Invoke(audio_data, null);
            }
        }

        private void HandleChargeFinish()
        {
            if (!weapon_data_.BaseData[weapon_.CurrentAttackCounter].EnableChargeAudio)
            {
                return;
            }
            var loop_audio_data=weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeLoop;
            if (loop_audio_data!=null &&loop_audio_data.clip)
            {
                weapon_data_.player_audio_event_.OnStopAudio.Invoke(weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeLoop.Id);
            }
            
            var audio_data=weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeFinish;
            PlayAudio(audio_data);
        }

        private void HandleChargeStart()
        {
            var config = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if (!config.EnableChargeAudio)
            {
                return;
            }
            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeStart;
            PlayAudio(audio_data);

            var loop_audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeLoop;
            if (loop_audio_data!=null && loop_audio_data.clip)
            {
                PlayAudio(loop_audio_data);
            }
        }

        protected override void HandleEnter()
        {
            base.HandleEnter();
            var config_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if (!config_data.EnableActionAudio)
            {
                return;
            }
            var audio_data = config_data.ActionAudio;
            PlayAudio(audio_data);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnsubscribeFromEvents();
        }

        private void UnsubscribeFromEvents()
        {
            if (charge_component_)
            {
                charge_component_.OnHoldStart -= HandleChargeStart;
                charge_component_.OnHoldFinish -= HandleChargeFinish;
            }

            if (hit_box_)
            {
                hit_box_.OnDetectedCharacter -= HandleHit;
            }

            if (damage_component_)
            {
                damage_component_.OnDamageDealt -= HandleDamage;
                damage_component_.OnHitInvincible -= HandleHitInvincible;
            }
        }
    }
}