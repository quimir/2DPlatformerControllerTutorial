using System;
using Audio;
using Audio.Data;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.ComponentBaseData
{
    public enum HitAudioTrigger
    {
        [Tooltip("仅在命中时触发")] kOnHit,
        [Tooltip("仅在成功造成伤害时触发")] kOnDamageDealt
    }

    [Serializable]
    public class ChargeAudioClipsData
    {
        [Tooltip("蓄力开始时的音效")] public AudioClipData OnChargeStart;
        [Tooltip("蓄力过程中的循环音效")] public AudioClipData OnChargeLoop;
        [Tooltip("蓄力结束/释放时的音效")] public AudioClipData OnChargeFinish;
    }

    [Serializable]
    public class WeaponAudioBaseData : WeaponComponentBaseData
    {
        [Header("进入时的音效")] [Tooltip("是否开启进入音效")]
        public bool EnableActionAudio = false;

        [Tooltip("直接攻击/进入状态时播放的音效")] public AudioClipData ActionAudio;

        [Header("蓄力音效")] [Tooltip("是否开启蓄力相关音效")]
        public bool EnableChargeAudio = false;

        [Tooltip("蓄力相关的音效")] public ChargeAudioClipsData ChargeAudio;

        [Header("击中敌人音效")] [Tooltip("是否开启击中敌人相关音效")]
        public bool EnableHitAudio = false;

        [Tooltip("命中音效的触发时机")] public HitAudioTrigger HitAudioTrigger = HitAudioTrigger.kOnHit;

        [Tooltip("攻击命中目标时的音效")] public AudioClipData HitAudio;

        [Tooltip("攻击造成暴击时的音效")] public AudioClipData CriticalHitAudio;

        [Tooltip("攻击命中无敌目标时的音效 (可选)")] public AudioClipData HitInvincibleAudio;

        public override string Validation()
        {
            var error = base.Validation();

            if (EnableActionAudio && !ActionAudio.clip) return error + "攻击音效已开启 (EnableActionAudio)，但ActionAudio音效未配置";

            if (EnableHitAudio && !HitAudio.clip)
            {
                return error + "击中敌人音效已开启（EnableHitAudio），但HitAudio音效未配置";
            }

            return error;
        }
    }
}