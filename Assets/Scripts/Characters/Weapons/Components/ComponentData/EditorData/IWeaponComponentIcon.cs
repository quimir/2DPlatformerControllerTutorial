using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.EditorData
{
    /// <summary>
    /// 为组件数据提供自定义图标的接口。
    /// </summary>
    public interface IWeaponComponentIcon
    {
        /// <summary>
        /// 提供在编辑器中显示的图标。
        /// </summary>
        Texture2D Icon { get; }
    }
}