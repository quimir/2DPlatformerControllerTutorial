namespace Characters.Weapons.Components.ComponentData.EditorData
{
    public enum ValidationLevel
    {
        /// <summary>
        /// 提示性信息，不影响运行但建议修改。
        /// </summary>
        Info,
        /// <summary>
        /// 警告，可能会导致非预期的行为，但不会直接崩溃。
        /// </summary>
        Warning,
        /// <summary>
        /// 严重错误，很可能导致运行时异常或功能完全失效。
        /// </summary>
        Error
    }
}