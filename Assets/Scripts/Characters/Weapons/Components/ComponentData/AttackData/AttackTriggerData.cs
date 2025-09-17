using System;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.AttackData
{
    [Serializable]
    public enum AttackRangeType
    {
        Circle,     // 圆形
        Rectangle,  // 矩形
        Raycast,    // 射线
        Cone        // 扇形
    }
    
    [Serializable]
    public class AttackRangeParams
    {
        [Header("通用参数")]
        public float maxRange = 5f;
    
        [Header("圆形/扇形参数")]
        public float radius = 2f;
        public float angle = 45f;  // 扇形角度
    
        [Header("矩形参数")]
        public Vector2 size = new Vector2(3f, 2f);
    
        [Header("射线参数")]
        public LayerMask targetLayers = -1;
    }
    
    [Serializable]
    public class AttackTriggerData : WeaponAttackBaseData
    {
        [Header("检测配置")]
        [Tooltip("攻击范围类型")]
        public AttackRangeType rangeType = AttackRangeType.Circle;
    
        [Tooltip("攻击范围参数")]
        public AttackRangeParams rangeParams;
    
        [Header("优先级配置")]
        [Tooltip("基础优先级")]
        [Range(0, 100)]
        public int basePriority = 50;
    
        [Tooltip("距离越近优先级越高的权重")]
        [Range(0, 10)]
        public float distanceWeight = 1f;
    
        [Tooltip("敌人血量越低优先级越高的权重")]
        [Range(0, 10)]
        public float healthWeight = 0.5f;
    
        [Tooltip("威胁等级权重")]
        [Range(0, 10)]
        public float threatWeight = 1.5f;
    }
}
