using System;
using UnityEngine;

namespace UI.Data
{
    public enum ButtonActionType
    {
        kNone,
        kConfirm,
        kCancel,
        kAddToInventory,
        kDiscard
    }
    
    [CreateAssetMenu(menuName = "UI/Weapon Button Config")]
    public class WeaponButtonConfig_SO : ScriptableObject
    {
        [Header("按键基础信息")] [HideInInspector] public string ButtonId = Guid.NewGuid().ToString();
        [Tooltip("备注，可以解释这个文件到底是干什么的")][TextArea(2,10)]public string ButtonDescription;
        [Tooltip("默认显示的文本，这个文本会映射到TextMeshPro当中")]public string DefaultText = "确认";
        
        [Header("输入映射")]
        public InputGlyphMap_SO GlyphMap;

        [Header("按钮行为类型")] [Tooltip("按钮会产生的行为")]public ButtonActionType ActionType;

        [Header("条件检查")] [Tooltip("是否需要选中槽位")]public bool RequiresSlotSelected = true;
        [Tooltip("无效时是否显示警告")] public bool ShowWarningOnInvalid = true;
        public string WarningMessage;
    }
}
