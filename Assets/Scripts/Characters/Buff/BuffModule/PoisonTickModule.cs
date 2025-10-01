using Audio.Data;
using Audio.ScriptableObjects;
using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Interfaces;
using Characters.Weapons.Data;
using Manager;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityTimer;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "Poison Tick Module", menuName = "Characters/BuffModules/PoisonTickModule")]
    public class PoisonTickModule : BuffBaseModule
    {
        [Header("伤害设置")] [Tooltip("每次Tick造成的基础伤害")]
        public float BaseDamage = 5f;

        [Tooltip("伤害是否可以暴击")] public bool CanCrit = false;

        [Tooltip("暴击几率")] [ShowIf("CanCrit", "true")] [Range(0, 1)]
        public float CritChance = 0.5f;

        [Tooltip("暴击倍率")] [ShowIf("CanCrit", "true")] [Range(1f, float.MaxValue - 1)]
        public float CritMultiplier = 1.2f;

        [Header("视觉特效")] [Tooltip("每次Tick时播放的粒子特效")]
        public GameObject TickParticleEffect;

        [Tooltip("特效挂载点名称")] public string MountPointName = "";

        [Header("音频设置")] [Tooltip("每次Tick时播放的音效")]
        public AudioClipData TickAudioClip;

        [Tooltip("音频事件的事件频道")] public PlayerAudioEvent_So AudioEventChannel;

        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            var target = buff_info.Target;
            if (!target) return;

            if (TickParticleEffect)
            {
                var parent_transform = target.transform;
                if (!string.IsNullOrEmpty(MountPointName) &&
                    (parent_transform = target.transform.Find(MountPointName)) is null)
                    parent_transform = target.transform;

                var gameObject = GameObjectInstanceManager.Instance.CreateGameObjectInstance(TickParticleEffect,
                    parent_transform.position, Quaternion.identity, parent_transform);

                Timer.Register(0.3f, () =>
                {
                    GameObjectInstanceManager.Instance.ReturnGameObjectInstance(TickParticleEffect, gameObject);
                });
            }

            if (TickAudioClip.clip && AudioEventChannel)
                AudioEventChannel.RaisePlayEvent(TickAudioClip, target.transform.position);

            if (target.TryGetCharacterComponent<IDamageable>(out var damageable))
            {
                var is_crit = CanCrit && Random.Range(0, 1) < CritChance;
                var damage_context = new DamageEffectContext(buff_info.Source, target, BaseDamage, CritMultiplier,
                    is_crit, EffectSourceType.kDamageOverTime);

                damageable.ProcessEffect(damage_context);
            }
        }
    }
}