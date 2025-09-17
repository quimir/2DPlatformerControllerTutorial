using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components;
using Characters.Weapons.Components.AIPriority;
using Characters.Weapons.Core;
using UnityEngine;

namespace Characters.Enemies
{
    public class AICharacterBrain : MonoBehaviour
    {
        [Header("决策逻辑参数")] [Tooltip("进行一次决策的间隔时间(s)")] [SerializeField]
        private float decision_interval_ = 0.2f;

        [Tooltip("成功切换攻击后，进入一个短暂的冷却，防止AI“抽搐”")] [SerializeField]
        private float switch_cool_down_ = 0.5f;

        private Transform target_;

        // 1. 【优化】使用字典进行高效、唯一的组件管理
        private readonly Dictionary<string, AIWeaponDecisionComponent> availableAttacks = new();

        // 2. 【优化】专门用于管理正在冷却中的攻击
        private readonly List<AIWeaponDecisionComponent> attacksOnCooldown = new();

        private WeaponBase current_weapon_;
        private float decision_timer_ = 0f;
        private float current_switch_cool_down_ = 0f;

        private void OnEnable()
        {
            WeaponGenerator.OnWeaponGenerated += HandleWeaponModification;
        }

        private void HandleWeaponModification(WeaponBase modifiedWeapon)
        {
            // 确保只处理属于自己子对象的武器
            if (!modifiedWeapon.transform.IsChildOf(transform)) return;

            // --- 健壮的清理逻辑 ---
            // 查找并移除所有旧的、属于该武器的组件引用
            var oldEntries = availableAttacks
                .Where(pair => pair.Value.GetComponentInParent<WeaponBase>() == modifiedWeapon).ToList();
            foreach (var entry in oldEntries) availableAttacks.Remove(entry.Key);

            // --- 重新发现并添加 ---
            var newComponent = modifiedWeapon.GetComponent<AIWeaponDecisionComponent>();
            if (newComponent != null)
                // 使用组件自身的UniqueID作为键，确保唯一性
                availableAttacks[newComponent.UniqueID] = newComponent;
        }

        public void SetTarget(Transform newTarget)
        {
            target_ = newTarget;
        }

        private void Start()
        {
            StartCoroutine(CooldownManagerCoroutine());
        }

        private void Update()
        {
            if (current_switch_cool_down_ > 0)
            {
                current_switch_cool_down_ -= Time.deltaTime;
            }

            if (!target_) return;

            decision_timer_ += Time.deltaTime;
            if (decision_timer_ >=decision_interval_)
            {
                decision_timer_ = 0f;
                EvaluateAndTransition();
            }
        }

        private IEnumerator CooldownManagerCoroutine()
        {
            while (true)
            {
                // 只在有需要冷却的攻击时才进行处理
                if (attacksOnCooldown.Count > 0)
                    for (var i = attacksOnCooldown.Count - 1; i >= 0; i--)
                    {
                        var attack = attacksOnCooldown[i];
                        attack.UpdateCooldown(Time.deltaTime);

                        if (attack.CurrentCoolDown <= 0) attacksOnCooldown.RemoveAt(i);
                    }

                yield return null; // 等待下一帧
            }
        }

        private void EvaluateAndTransition()
        {
            if (current_switch_cool_down_ > 0) return;

            var bestAttackComponent = FindBestAttack();

            // --- 状态转换逻辑 ---
            if (!current_weapon_)
            {
                // 状态：空闲 -> 攻击
                // 如果找到可用攻击，则进入该攻击状态
                if (bestAttackComponent) TransitionToState(bestAttackComponent.GetComponent<WeaponBase>());
            }
            else
            {
                // 状态：正在攻击 -> 切换攻击 或 保持
                if (bestAttackComponent && bestAttackComponent.GetComponent<WeaponBase>() != current_weapon_)
                {
                    var currentAttackComponent = current_weapon_.GetComponent<AIWeaponDecisionComponent>();
                    if (!currentAttackComponent) return; // 当前武器不可被AI控制，直接返回

                    // 计算优先级，并加入“决策惯性”
                    var currentPriority = currentAttackComponent.CalculateDynamicPriority(transform, target_);
                    currentPriority += currentAttackComponent.WeaponData.PriorityData.DecisionInertiaBonus;

                    var bestPriority = bestAttackComponent.CalculateDynamicPriority(transform, target_);

                    // 检查是否满足打断条件
                    if (bestPriority > currentPriority + currentAttackComponent.WeaponData.InterruptionThreshold)
                        // 满足条件，从当前状态转换到新状态
                        TransitionToState(bestAttackComponent.GetComponent<WeaponBase>());
                }
            }
        }

        private AIWeaponDecisionComponent FindBestAttack()
        {
            AIWeaponDecisionComponent bestModule = null;
            var highestPriority = int.MinValue;

            foreach (var module in availableAttacks.Values)
                if (module.CurrentCoolDown <= 0 && module.WeaponData.RangeData.IsTargetInRange(transform, target_))
                {
                    var currentPriority = module.CalculateDynamicPriority(transform, target_);
                    if (currentPriority > highestPriority)
                    {
                        highestPriority = currentPriority;
                        bestModule = module;
                    }
                }

            return bestModule;
        }

        // 核心的状态转换方法
        private void TransitionToState(WeaponBase newWeapon)
        {
            // 1. 如果当前有正在执行的攻击，则调用其Exit()来优雅地退出当前状态
            if (current_weapon_)
            {
                current_weapon_.OnExit.RemoveListener(OnAttackStateFinished);
                current_weapon_.Exit(); // 状态转换的关键！
            }

            // 2. 切换到新状态
            current_weapon_ = newWeapon;

            if (current_weapon_)
            {
                current_weapon_.OnExit.AddListener(OnAttackStateFinished);
                current_weapon_.Enter(); // 进入新状态
            }

            // 3. 设置切换冷却
            current_switch_cool_down_ = switch_cool_down_;
        }

        // 当一个攻击状态自然结束时（例如动画播放完毕），回到空闲状态
        private void OnAttackStateFinished()
        {
            if (!current_weapon_) return;

            var finishedAttackComponent = current_weapon_.GetComponent<AIWeaponDecisionComponent>();
            if (finishedAttackComponent)
            {
                finishedAttackComponent.StartCooldown();
                if (!attacksOnCooldown.Contains(finishedAttackComponent))
                    attacksOnCooldown.Add(finishedAttackComponent);
            }

            current_weapon_.OnExit.RemoveListener(OnAttackStateFinished);
            current_weapon_ = null; // 进入空闲状态
        }

        private void OnDisable()
        {
            WeaponGenerator.OnWeaponGenerated -= HandleWeaponModification;
        }
    }
}