using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;

namespace UI.Data
{
    [CreateAssetMenu(fileName = "InputGlyphMap_Confirm", menuName = "UI/Input Glyph Map")]
    public class InputGlyphMap_SO : ScriptableObject
    {
        [Tooltip("这个映射表对应的 PlayerInput Action 名称，例如 'Confirm'")]
        public string ActionName;

        [Tooltip("默认的图标集，当没有找到匹配的设备时使用 (通常是键盘)")]
        public List<AssetReferenceSprite> DefaultGlyphs;
    
        [Tooltip("所有设备的映射规则列表")]
        public List<DeviceGlyphMapping> Mappings;

        public List<AssetReferenceSprite> GetGlyphsForDevice(InputDevice device)
        {
            if (device==null)
            {
                return DefaultGlyphs;
            }

            string device_type = device.GetType().Name;

            foreach (var mapping in Mappings)
            {
                if (device_type.Contains(mapping.DeviceIdentifier))
                {
                    return mapping.Glyphs;
                }
            }

            return DefaultGlyphs;
        }
    }
}
