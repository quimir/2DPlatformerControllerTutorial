namespace Characters.Weapons.Components.ComponentData.EditorData
{
    /// <summary>
    /// 为组件数据提供文件夹分类路径的接口。
    /// </summary>
    public interface IWeaponComponentCategory
    {
        /// <summary>
        /// 定义组件在 "Add Component" 菜单中的分类路径，例如 "Combat/Melee"
        /// </summary>
        string CategoryPath { get; }
    }
}