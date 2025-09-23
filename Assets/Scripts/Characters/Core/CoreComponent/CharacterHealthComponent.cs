using System;
using System.Globalization;
using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Interfaces;
using ExTools;
using Manager;
using UnityEngine;
using UnityTimer;

namespace Characters.Core.CoreComponent
{
    [RequireComponent(typeof(CharacterStatsComponent))]
    public class CharacterHealthComponent : CharacterComponent, IDamageable
    {
        private CharacterStatsComponent _stats;
        private CharacterBuffHandler _buffHandler;

        [field: SerializeField] public float CurrentHealth { get; private set; }

        public float MaxHealth => _stats ? _stats.GetStatValue(StatType.MaxHealth) : 0;

        public event Action<EffectContext> OnTakeDamage;

        [SerializeField] private GameObject FloatPointPrefab;

        [SerializeField] private bool is_invincible_ = false;
        public bool IsInvincible => is_invincible_;

        private void Start()
        {
            _stats = character_core_.GetCharacterComponent<CharacterStatsComponent>();
            _buffHandler = character_core_.GetCharacterComponent<CharacterBuffHandler>();
            if (_stats == null) Debug.LogError("CharacterStatsComponent not found on CharacterCore!");
            // 初始化生命值
            CurrentHealth = MaxHealth;

            OnStart();
        }

        protected virtual void OnStart()
        {
        }

        public virtual void ProcessEffect(EffectContext context)
        {
            if (CurrentHealth <= 0) return;

            // 处理系统伤害
            if (context.SourceType == EffectSourceType.kSystem)
                if (context is DamageEffectContext effectContext)
                {
                    CurrentHealth -= effectContext.DamageAmount;
                    OnTakeDamage?.Invoke(context);
                    if (CurrentHealth <= 0)
                    {
                        CurrentHealth = 0;
                        OnDeath?.Invoke(context);
                        return;
                    }
                }

            if (context.SourceType!=EffectSourceType.kBypassInvincible)
            {
                // 正在进入无敌时间不处理任何伤害逻辑
                if (is_invincible_ && context.SourceType == EffectSourceType.kDirectHit)
                {
                    Debug.Log("正在进行无敌时间结算");
                    return;
                }

                // 直接伤害并且在免疫伤害列表不允许伤害
                if (_buffHandler.HasBuffWithTag("Invincible") && context.SourceType == EffectSourceType.kDirectHit)
                {
                    return;
                }
            }

            // 通过类型判断来处理不同效果
            if (context is DamageEffectContext damageContext)
            {
                // 1. 从 StatsComponent 获取防御和免伤
                var defense = _stats.GetStatValue(StatType.Defense);
                var damageReduction = _stats.GetStatValue(StatType.DamageReduction);
                var damage = damageContext.DamageAmount;

                if (damageContext.IsCrit) damage *= damageContext.CritChance;

                // 进行防御
                float damageAfterDefense;
                const float defenseThreshold = 100f; // 防御力阈值
                if (defense < defenseThreshold)
                {
                    // 数值减伤
                    damageAfterDefense = Mathf.Max(0, damage - defense);
                }
                else
                {
                    // 百分比减伤, 例如：减伤率 = 防御 / (防御 + 常数)
                    var defenseReduction = defense / (defense + 500f);
                    damageAfterDefense = damage * (1 - defenseReduction);
                }

                // 3. 应用通用免伤
                var finalDamage = damageAfterDefense * (1 - damageReduction);

                // 4. 扣血
                CurrentHealth -= finalDamage;

                var text_mesh =
                    GameObjectInstanceManager.Instance.CreateGameObjectInstance(FloatPointPrefab, transform.position, Quaternion.identity);
                var text_mesh_component = text_mesh.gameObject.transform.GetChild(0).GetComponent<TextMesh>();
                text_mesh_component.text = finalDamage.ToString(CultureInfo.InvariantCulture);

                OnTakeDamage?.Invoke(context);
                
                // 进行死亡结算机制
                if (CurrentHealth <= 0)
                {
                    CurrentHealth = 0;
                    is_invincible_ = true;
                    OnDeath?.Invoke(context);
                    return;
                }

                if (context.SourceType==EffectSourceType.kBypassInvincible)
                {
                    return;
                }

                // 无敌帧和免疫逻辑
                is_invincible_ = true;

                Timer.Register(_stats.GetStatValue(StatType.InvincibleTime), () =>
                {
                    is_invincible_ = false;
                });

                if (_stats.IsInvincible && _stats.StatsDataTemplate.BlinkBuff)
                {
                    var target_object = context.Source == character_core_ ? character_core_ : context.Target;
                    // 解除部分耦合逻辑
                    BuffBaseData buff_data = _stats.StatsDataTemplate.BlinkBuff;
                    buff_data.Duration = _stats.GetStatValue(StatType.InvincibleTime);
                    var buff_info = new BuffInfo(buff_data, character_core_, target_object);
                    _buffHandler.AddBuff(buff_info);
                }
            }
        }

        public event Action<EffectContext> OnDeath;
    }
}