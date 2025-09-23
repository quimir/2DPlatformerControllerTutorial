using Audio.Data;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;

namespace Characters.Weapons.Components
{
    public class WeaponAudio : WeaponComponent<WeaponAudioData>
    {
        private WeaponChargeComponent charge_component_;

        protected override void Start()
        {
            base.Start();
            weapon_.OnHitReceived.Subscribe(HandleAttackAudio);
        }

        private bool HandleAttackAudio(HitResult obj)
        {
            if (!obj.Payload.EnableAudio) return true;
            var play_audio = obj.Payload.damage_contexts[obj.AttackDataIndex];
            if (play_audio.HitTriggerTiming == HitTriggerTiming.kOnHit)
            {
                PlayAudio(play_audio.HitAudio);
            }
            else
            {
                if (obj.IsHit)
                {
                    AudioClipData audio_data_to_play = null;
                    if (!play_audio.CriticalHitAudio.clip)
                        audio_data_to_play = play_audio.HitAudio;
                    else
                        audio_data_to_play = obj.IsCritical
                            ? play_audio.CriticalHitAudio
                            : play_audio.HitAudio;

                    PlayAudio(audio_data_to_play);
                }

                else
                {
                    PlayAudio(obj.Payload.damage_contexts[obj.AttackDataIndex].HitInvincibleAudio);
                }
            }

            return true;
        }

        protected override void HandleWeaponGenerated(WeaponBase obj)
        {
            if (obj != weapon_) return;

            RefreshDependencies();
        }

        private void RefreshDependencies()
        {
            UnsubscribeFromEvents();

            charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            if (charge_component_)
            {
                charge_component_.OnHoldStart += HandleChargeStart;
                charge_component_.OnHoldFinish += HandleChargeFinish;
            }
        }

        // 封装播放逻辑，避免代码重复
        private void PlayAudio(AudioClipData audio_data)
        {
            if (audio_data != null && audio_data.clip)
                weapon_data_.player_audio_event_.OnPlayAudio.Invoke(audio_data, null);
        }

        private void HandleChargeFinish()
        {
            if (!weapon_data_.BaseData[weapon_.CurrentAttackCounter].EnableChargeAudio) return;
            var loop_audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeLoop;
            if (loop_audio_data != null && loop_audio_data.clip)
                weapon_data_.player_audio_event_.OnStopAudio.Invoke(weapon_data_.BaseData[weapon_.CurrentAttackCounter]
                    .ChargeAudio.OnChargeLoop.Id);

            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeFinish;
            PlayAudio(audio_data);
        }

        private void HandleChargeStart()
        {
            var config = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if (!config.EnableChargeAudio) return;
            var audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeStart;
            PlayAudio(audio_data);

            var loop_audio_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter].ChargeAudio.OnChargeLoop;
            if (loop_audio_data != null && loop_audio_data.clip) PlayAudio(loop_audio_data);
        }

        protected override void HandleEnter()
        {
            base.HandleEnter();
            var config_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if (!config_data.EnableActionAudio) return;
            var audio_data = config_data.ActionAudio;
            PlayAudio(audio_data);
        }

        protected override void HandleExit()
        {
            base.HandleExit();
            var config_data = weapon_data_.BaseData[weapon_.CurrentAttackCounter];
            if(!config_data.EnableEndAudio) return;
            var audio_data = config_data.EndAudio;
            PlayAudio(audio_data);
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            UnsubscribeFromEvents();

            weapon_.OnHitReceived.Unsubscribe(HandleAttackAudio);
        }

        private void UnsubscribeFromEvents()
        {
            if (charge_component_)
            {
                charge_component_.OnHoldStart -= HandleChargeStart;
                charge_component_.OnHoldFinish -= HandleChargeFinish;
            }
        }
    }
}