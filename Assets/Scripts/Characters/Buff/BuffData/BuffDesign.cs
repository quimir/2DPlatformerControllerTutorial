using UnityEngine;

namespace Characters.Buff.BuffData
{
    /// <summary>
    /// Specifies the behavior of a buff's duration when it is reapplied to a character.
    /// Determines how the remaining duration is updated upon reapplication of the buff.
    /// </summary>
    public enum BuffUpdateTimeEnum
    {
        /// <summary>
        /// Specifies that when the buff is reapplied, the additional duration of the buff
        /// should be added to the current remaining duration. This effectively extends the
        /// buff's overall active time by the duration of the newly applied buff.
        /// </summary>
        [Tooltip("增加持续时间 - 重新应用buff时，将新持续时间加到剩余时间上")]
        kAdd,

        /// <summary>
        /// Specifies that when the buff is reapplied, the current remaining duration is replaced
        /// with the duration of the newly applied buff. This overwrites the active buff's timer
        /// entirely with the new duration value.
        /// </summary>
        [Tooltip("替换持续时间 - 重新应用buff时，用新持续时间替换剩余时间")]
        kReplace,

        /// <summary>
        /// Indicates that when the buff is reapplied, the current remaining duration of the buff
        /// remains unchanged. This ensures that the buff's timer is not affected by reapplication,
        /// preserving the original expiration time.
        /// </summary>
        [Tooltip("保持持续时间 - 重新应用buff时，保持当前剩余时间不变")]
        kKeep
    }

    /// <summary>
    /// Specifies the behavior of how a buff's stack count is updated when the buff is removed.
    /// Determines whether all stacks are cleared or the stack count is reduced upon removal of the buff.
    /// </summary>
    public enum BuffRemoveStackUpdateEnum
    {
        /// <summary>
        /// Indicates that when the buff is removed, all stacks of the buff should be cleared completely.
        /// This effectively resets the buff, removing all accumulated stacks at once.
        /// </summary>
        [Tooltip("全部清空 - 当Buff被移除的时候清空所有的层数")]
        kClear,

        /// <summary>
        /// Indicates that when the buff is removed, the stack count of the buff is reduced
        /// rather than being fully cleared. The buff remains active until its stack count
        /// reaches zero, at which point it is completely removed.
        /// </summary>
        [Tooltip("层数减少 - 当Buff被移除的时候会减少目前Buff层数")]
        kReduce
    }
}