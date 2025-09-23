using System;
using Audio;
using Audio.Data;
using Characters.Weapons.ProjectileWeapon;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.ComponentBaseData
{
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
        
        [Header("结束时的音效")][Tooltip("是否开始结束音效")]
        public bool EnableEndAudio = false;
        [Tooltip("结束相关音效")]
        public AudioClipData EndAudio;

        public override string Validation()
        {
            var error = base.Validation();

            if (EnableActionAudio && !ActionAudio.clip) return error + "攻击音效已开启 (EnableActionAudio)，但ActionAudio音效未配置";

            return error;
        }
    }
}