using System;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Characters.Weapons.Components.AIPriority
{
    [System.Serializable]
    public enum AttackShape
    {
        [Tooltip("圆形检测")]
        Circle,
        [Tooltip("长方形检测")]
        Box, // 长方形
        [Tooltip("射线检测")]
        Ray // 射线 (可以简化为Box，长度极长，宽度较小)
    }

    [Serializable]
    public class AttackRangeData
    {
        [Tooltip("此攻击的最小使用距离")][Range(1,9999999)]
        public float MinRange = 0f;

        [Tooltip("此攻击的最大使用距离，应与Collider范围匹配")][Range(1,9999999)]
        public float MaxRange = 2f;

        [Tooltip("攻击范围的形状")]
        public AttackShape Shape = AttackShape.Circle;

        // 根据选择的形状显示不同数据
        [Tooltip("当形状为Box时，定义其长宽")]
        public Vector2 BoxSize = new Vector2(2f, 1f);

        [Tooltip("当形状为Circle时，定义其半径")][Range(1,9999999f)]
        public float CircleRadius = 2f;

        public bool IsTargetInRange(Transform attacker, Transform target)
        {
            if (!target)
            {
                return false;
            }
            
            float distance=Vector2.Distance(attacker.position, target.position);

            if (distance<MinRange||distance>MaxRange)
            {
                return false;
            }
            
            // 进行更精确的形状检测
            Vector2 directionToTarget = (target.position - attacker.position).normalized;

            int target_layer = target.gameObject.layer;

            switch (Shape)
            {
                case AttackShape.Circle:
                    Collider2D hits_circle = Physics2D.OverlapCircle(attacker.position, CircleRadius, target_layer);
                    return hits_circle;
                
                case AttackShape.Box:
                    float angle = Vector2.SignedAngle(attacker.right, directionToTarget);
                    var hit_box=Physics2D.OverlapBox(attacker.position, BoxSize, angle, target_layer);
                    return hit_box;
                
                case AttackShape.Ray:
                    var hit_ray=Physics2D.Raycast(attacker.position, directionToTarget, MaxRange, target_layer);
                    return hit_ray;
                
            }

            return false;
        }
    }
}