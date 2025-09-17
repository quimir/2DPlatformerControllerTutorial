using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Audio.ScriptableObjects;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Components.ComponentData.EditorData.EditorAttributes;
using ScriptableObjects;

namespace Characters.Weapons.Components.ComponentData
{
    [WeaponComponentCategory("Audio")]
    [WeaponComponentIcon("Assets/Editor/Resource/Icons/AudioIcon.png")]
    public class WeaponAudioData : WeaponComponentData<WeaponAudioBaseData>
    {
        public PlayerAudioEvent_So player_audio_event_;
        public override Type ComponentDependencyType => typeof(WeaponAudio);

        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            var list = new List<Type>();

            if (BaseData.Any(w => w.EnableChargeAudio)) list.Add(typeof(WeaponChargeData));

            if (BaseData.Any(w => w.EnableHitAudio)) list.Add(typeof(WeaponActionHitBoxData));

            return list;
        }

        public override List<ValidationResult> Validate()
        {
            var results = new List<ValidationResult>();

            if (!player_audio_event_)
                results.Add(new ValidationResult("关键值缺失: PlayerAudioEvent_So 必须被配置！", ValidationLevel.Error));

            for (var i = 0; i < BaseData.Count; i++)
            {
                var baseData = BaseData[i];
                if (baseData.EnableChargeAudio &&
                    (baseData.ChargeAudio == null || baseData.ChargeAudio.OnChargeStart == null))
                    results.Add(new ValidationResult($"[Attack {i + 1}]: 蓄力音效已开启，但 ChargeAudio 未正确配置。",
                        ValidationLevel.Warning));
                if (baseData.EnableActionAudio && (!baseData.ActionAudio.clip))
                {
                    results.Add(new ValidationResult($"[Attack {i + 1}]: 进入音效已开启，但ActionAudio未正确配置。"));
                }
            }

            return results;
        }
    }
}