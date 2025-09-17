using Characters.Buff.BuffData;
using UnityEngine;

namespace Characters.Data.States
{
    [CreateAssetMenu(fileName = "NewCharacterStats", menuName = "Characters/Stats Data")]
    public class CharacterStatsData : ScriptableObject
    {
        [Header("基本属性")]
        [Tooltip("基础血量")]public float BaseHealth = 100f;
        [Tooltip("基础耐力条")]public float BaseStamina = 100f;
        [Tooltip("基础防御力")]public float BaseDefense = 10f;
    
        [Header("成长与等级")]
        public int Level = 1;
        
        [Header("角色无敌帧")]
        [Tooltip("角色是否具有无敌时间")]
        public bool IsInvincible = false;

        [Tooltip("角色无敌时间，此设定会同步闪烁时间")] public float InvincibleTime = 0.2f;
        
        [Header("角色闪烁设定")]
        [Tooltip("角色是否开启闪烁")] public bool IsBlinking = false;
        [Tooltip("闪烁次数")] public int Blinks; 
        [Tooltip("角色闪烁Buff")] public BuffBaseData BlinkBuff;

        [Header("特殊属性")]
        [Tooltip("基础免伤率 (0-1)")]
        [Range(0f, 1f)]
        public float BaseDamageReduction = 0f;

        [Tooltip("基础效果免疫率 (0-1)")]
        [Range(0f, 1f)]
        public float BaseEffectImmunityRate = 0f;
    }
}