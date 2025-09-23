using System.Collections.Generic;
using UnityEngine;

namespace UI.Data
{
    [System.Serializable]
    public class KeyIconMapping
    {
        public string keyName; // 例如 "E", "Space", "Button South"
        public Sprite iconSprite;
    }

    [CreateAssetMenu(fileName = "NewInputIconSet", menuName = "Input/Icon Set")]
    public class InputIconSet_SO : ScriptableObject
    {
        public List<KeyIconMapping> keyIcons = new();

        // 提供一个高效的查找方法
        private Dictionary<string, Sprite> _iconDictionary;

        // 在对象启用时，将List转换为字典以便快速查找
        private void OnEnable()
        {
            _iconDictionary = new Dictionary<string, Sprite>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var item in keyIcons)
                if (!string.IsNullOrEmpty(item.keyName) && item.iconSprite != null)
                    _iconDictionary[item.keyName] = item.iconSprite;
        }

        // 公开的查找接口
        public Sprite GetIcon(string keyName)
        {
            if (_iconDictionary.TryGetValue(keyName, out var icon)) return icon;
            Debug.LogWarning($"Icon for key '{keyName}' not found in {name}.");
            return null;
        }
    }
}