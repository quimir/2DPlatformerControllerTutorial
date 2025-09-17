using System;

namespace Characters.Weapons.Components.ComponentData.EditorData.EditorAttributes
{
    /// <summary>
    /// 通过属性为组件数据指定其在编辑器中显示的图标资源路径。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class WeaponComponentIconAttribute : Attribute
    {
        public readonly string IconPath;

        public WeaponComponentIconAttribute(string iconPath)
        {
            IconPath = iconPath;
        }
    }
}