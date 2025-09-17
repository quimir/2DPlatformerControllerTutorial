using System;
using System.Collections.Generic;
using UnityEngine;

namespace Characters.Weapons.Components.AIPriority
{
    [Serializable]
    public class AIPriorityData
    {
        [Tooltip("此武器的基础优先级")]
        public int BasePriority = 10;
        
        [Header("组合攻击加成 (决策惯性)")]
        [Tooltip("当此攻击正在进行时，为其优先级增加一个“惯性”值，使其不容易被其他同级攻击打断")]
        public int DecisionInertiaBonus = 3;
    
        [Tooltip("根据当前的连击数(CurrentAttackCounter)调整优先级。例如，连招的第二击比第一击更优先")]
        public List<int> ComboPriorityBonus; // List的索引对应CurrentAttackCounter

        [Header("环境因素加成")]
        [Tooltip("根据与目标的距离（0=最近, 1=最远）来动态调整优先级的乘数。X轴是归一化距离，Y轴是乘数。")]
        public AnimationCurve DistancePriorityCurve = AnimationCurve.Linear(0, 1, 1, 1);
    }
}
