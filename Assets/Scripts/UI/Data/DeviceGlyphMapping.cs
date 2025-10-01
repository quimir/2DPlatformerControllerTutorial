using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace UI.Data
{
    [Serializable]
    public class DeviceGlyphMapping
    {
        [Tooltip("描述这个映射，例如：'Xbox Controller'或'Keyboard'")]
        public string Description;
        
        [Tooltip("Input System设备类型的部分或完整名称，例如 'XInputController', 'DualShockGamepad', 'Keyboard'")]
        public string DeviceIdentifier; 

        [Tooltip("这个设备按键对应的图标列表，会按顺序生成")]
        public List<AssetReferenceSprite> Glyphs;
    }
}
