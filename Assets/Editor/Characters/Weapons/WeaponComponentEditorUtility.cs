using System;
using System.Collections.Generic;
using System.Reflection;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Components.ComponentData.EditorData.EditorAttributes;
using ExTools;
using UnityEditor;
using UnityEngine;

namespace Editor.Characters.Weapons
{
    /// <summary>
    /// Provides utility functions to simplify weapon component management in the editor context.
    /// This class allows categorization and icon management for weapon components.
    /// </summary>
    public class WeaponComponentEditorUtility : SingletonManager<WeaponComponentEditorUtility>
    {
        private readonly Dictionary<Type, string> category_cache_ = new();
        private readonly Dictionary<Type, Texture2D> icon_cache_ = new();
        private readonly Dictionary<string, Texture2D> loaded_textures_ = new();

        /// <summary>
        /// Retrieves the category path associated with the specified type of weapon component.
        /// The category can be determined through an interface, a custom attribute, or assigned a default value if none is found.
        /// </summary>
        /// <param name="type">The type of the weapon component for which the category path is to be determined.</param>
        /// <returns>A string representing the category path associated with the specified type, or "Uncategorized" if no category is assigned.</returns>
        public string GetCategory(Type type)
        {
            if (category_cache_.TryGetValue(type, out var path)) return path;

            // 优先检查接口
            if (typeof(IWeaponComponentCategory).IsAssignableFrom(type))
                try
                {
                    // 创建临时实例来获取接口属性值
                    var instance = Activator.CreateInstance(type) as IWeaponComponentCategory;
                    path = instance?.CategoryPath;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Failed to get category from interface on {type.Name}: {e.Message}");
                    path = null;
                }

            // 如果接口未提供，则检查属性
            if (string.IsNullOrEmpty(path))
            {
                var attr = type.GetCustomAttribute<WeaponComponentCategoryAttribute>();
                path = attr?.Path;
            }

            path = string.IsNullOrEmpty(path) ? "Uncategorized" : path;
            category_cache_[type] = path;
            return path;
        }

        /// <summary>
        /// Retrieves the icon associated with the specified type.
        /// Icons can be provided via an interface or custom attribute.
        /// </summary>
        /// <param name="type">The type of the weapon component for which the icon is to be retrieved.</param>
        /// <returns>A <c>Texture2D</c> object representing the icon associated with the specified type, or <c>null</c> if no icon is found.</returns>
        public Texture2D GetIcon(Type type)
        {
            if (icon_cache_.TryGetValue(type, out var icon)) return icon;

            // 优先检查接口
            if (typeof(IWeaponComponentIcon).IsAssignableFrom(type))
                try
                {
                    var instance = Activator.CreateInstance(type) as IWeaponComponentIcon;
                    icon = instance?.Icon;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Failed to get icon from interface on {type.Name}: {e.Message}");
                    icon = null;
                }

            // 如果接口未提供，则检查属性
            if (!icon)
            {
                var attr = type.GetCustomAttribute<WeaponComponentIconAttribute>();
                if (attr != null && !string.IsNullOrEmpty(attr.IconPath)) icon = LoadTexture(attr.IconPath);
            }

            icon_cache_[type] = icon; // 即使是null也缓存，避免重复查找
            return icon;
        }

        /// <summary>
        /// Loads a texture from a specified asset path. If the texture has been previously loaded,
        /// it retrieves the cached instance; otherwise, it attempts to load the texture from the specified path.
        /// </summary>
        /// <param name="path">The asset path of the texture to be loaded.</param>
        /// <returns>A <c>Texture2D</c> object representing the loaded texture, or <c>null</c> if the texture could not be loaded.</returns>
        private Texture2D LoadTexture(string path)
        {
            if (loaded_textures_.TryGetValue(path, out var tex)) return tex;

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!texture) Debug.LogWarning($"Could not load icon at path: {path}");
            loaded_textures_[path] = texture;
            return texture;
        }
    }
}