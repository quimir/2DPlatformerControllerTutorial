using System;
using System.Collections.Generic;
using System.Linq;
using UI.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace UI.PlayerWeapon
{
    public class InputGlyphController : MonoBehaviour
    {
        [Tooltip("要监听的输入映射表")] public InputGlyphMap_SO GlyphMap;
        
        [Tooltip("受此控制器影响的动态图标容器")]
        public DynamicGlyphContainer GlyphContainer;
        
        [Tooltip("勾选此项后，键盘和鼠标将被视为两种不同的输入设备，会触发UI更新。若不勾选，则它们被视为一体，相互切换不会更新UI。")]
        [SerializeField] private bool separate_keyboard_and_mouse_ = false;

        private InputDevice last_used_device_;

        private void OnEnable()
        {
            InputSystem.onEvent += OnInputEvent;
            InitializeDefaultGlyphs();
        }

        private void OnInputEvent(InputEventPtr event_ptr, InputDevice device)
        {
            if (device is not { wasUpdatedThisFrame: true } or Pen or Touchscreen)
            {
                return;
            }

            if (ShouldDeviceTriggerUpdate(device))
            {
                last_used_device_ = device;
                UpdateGlyphsForDevice(device);
            }
        }

        private void OnDisable()
        {
            InputSystem.onEvent -= OnInputEvent;
        }

        private bool ShouldDeviceTriggerUpdate(InputDevice new_device)
        {
            if (new_device==null)
            {
                return false;
            }

            if (last_used_device_==null)
            {
                return true;
            }

            if (last_used_device_==new_device)
            {
                return false;
            }

            if (!separate_keyboard_and_mouse_)
            {
                bool was_keyboard_or_mouse=last_used_device_ is Keyboard or Mouse;
                bool is_keyboard_or_mouse=new_device is Keyboard or Mouse;
                
                return !(was_keyboard_or_mouse && is_keyboard_or_mouse);
            }

            return true;
        }

        private void InitializeDefaultGlyphs()
        {
            var current_device = InputSystem.devices.FirstOrDefault(d => d.wasUpdatedThisFrame) ?? Keyboard.current;

            if (current_device == null) return;
            last_used_device_ = current_device;
            UpdateGlyphsForDevice(current_device, true);
        }

        private void UpdateGlyphsForDevice(InputDevice device, bool isInitialization = false)
        {
            if (!GlyphMap||!GlyphContainer)
            {
                return;
            }
            
            List<AssetReferenceSprite> glyphs = GlyphMap.GetGlyphsForDevice(device);
            
            _=GlyphContainer.UpdateGlyphs(glyphs);
        }
        
    }
}
