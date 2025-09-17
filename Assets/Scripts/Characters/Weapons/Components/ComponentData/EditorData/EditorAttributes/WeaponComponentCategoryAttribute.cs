using System;

namespace Characters.Weapons.Components.ComponentData.EditorData.EditorAttributes
{
    /// <summary>
    /// 通过属性为组件数据指定其在 "Add Component" 菜单中的分类路径。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class WeaponComponentCategoryAttribute : Attribute
    {
        public readonly string Path;

        public WeaponComponentCategoryAttribute(string path)
        {
            Path = path;
        }
    }
}