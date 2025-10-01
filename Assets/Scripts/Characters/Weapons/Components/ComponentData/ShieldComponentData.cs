using System;
using System.Collections.Generic;
using Characters.Buff.BuffData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Data;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class ShieldComponentData : WeaponComponentData
    {
        [Tooltip("盾牌的最大耐久度")]
        public float MaxDurability = 100f;

        [Tooltip("每次成功格挡损耗的耐久度")]
        public float DurabilityCostPerBlock = 10f;

        [Tooltip("耐久度耗尽后的冷却时间(秒)")]
        public float CooldownDuration = 5f;

        [Tooltip("允许格挡的正面角度(度)。180度表示正前方扇形区域")]
        [Range(0, 180)]
        public float BlockAngle = 90f;
        
        [Tooltip("完美格挡的时间窗口（从举盾开始计算）")] [Range(0.01f, 0.5f)]
        public float PerfectParryWindow = 0.2f;
        
        [Tooltip("是否可以持续格挡")]
        public bool CanBlockContinuously = true;
    
        [Header("数据引用")]
        [Tooltip("成功格挡时，给自己施加的DeBuff")]
        public List<BuffBaseData> SelfDebuffOnBlock;

        [Tooltip("格挡状态的Buff。举盾时会为角色添加此Buff")]
        public List<BuffBaseData> BlockingStateBuff;
        
        [Tooltip("格挡相关的视觉与音效反馈数据")]
        public BlockFeedbackData_SO FeedbackData;

        [Tooltip("当盾牌启用时触发器动画名称")] public string EnableAnimationName = "StartBlocking";
        
        [Tooltip("当盾牌破损、损坏时要触发的动画名称")]
        public string BrokenAnimationName="Broken";
        
        [Tooltip("当盾牌格挡成功时触发的动画名称")]
        public string BlockAnimationName="Block";
        
        [Tooltip("当盾牌完美格挡时触发的动画名称")]
        public string PerfectBlockAnimationName="PerfectBlock";

        public override Type ComponentDependencyType=>typeof(ShieldComponent);

        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            if (CanBlockContinuously)
            {
                yield return typeof(WeaponChargeData);
            }
        }

        public override List<ValidationResult> OnValidate()
        {
            var results = new List<ValidationResult>();
            if (BlockingStateBuff == null)
            {
                results.Add(new ValidationResult("BlockingBuff 不能为空，请分配一个Buff数据资产。"));
            }
            return results;
        }
    }
}
