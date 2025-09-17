using System;
using System.Security.Cryptography;
using System.Text;
using Characters.Buff.BuffModule;
using UnityEngine;

namespace Characters.Buff.BuffData
{
    /// <summary>
    /// Represents the base data for a buff in the system. This scriptable object contains
    /// configuration values for defining a buff's behavior, visual representation, and
    /// application logic. Buffs can be assigned to characters or systems and provide
    /// effects such as status changes, timed effects, or event-triggered logic.
    /// </summary>
    [CreateAssetMenu(fileName = "New Buff", menuName = "Characters/BuffBaseData/BuffData")]
    public class BuffBaseData : ScriptableObject
    {
        /// <summary>
        /// A unique identifier internally used for distinguishing and managing Buff instances.
        /// This identifier is automatically generated if not already set, ensuring that each
        /// Buff instance has a distinct, immutable value throughout its lifecycle.
        /// </summary>
        [SerializeField] [HideInInspector] private int id_;

        /// <summary>
        /// The unique identifier for this Buff instance.
        /// This ID is used to distinguish different Buffs and manage their interactions,
        /// including application, removal, and updates to existing Buffs.
        /// </summary>
        public int Id => id_;

        /// <summary>
        /// Represents the name of the Buff, used as a primary identifier for distinguishing between
        /// different types of Buffs. It is essential for referencing and processing Buff-related
        /// logic within the system, such as applying, removing, or updating Buffs.
        /// </summary>
        [Tooltip("Buff的名称")] public string BuffName;

        /// <summary>
        /// Provides a detailed description of the Buff. This text explains the Buff's
        /// characteristics, effects, or purpose, offering context for its usage or behavior
        /// within the game. It helps users understand what the Buff does and when it might be applied.
        /// </summary>
        [Tooltip("Buff的描述")] public string Description;

        /// <summary>
        /// Represents the visual representation of the Buff, used as its associated icon.
        /// This is typically a sprite image that provides a graphical depiction of the Buff,
        /// aiding in identification and enhancing user interface visualization.
        /// </summary>
        [Tooltip("Buff的图标")] public Sprite Icon;

        /// <summary>
        /// Represents the priority level of a Buff. Higher priority values indicate that the Buff
        /// will be triggered earlier compared to Buffs with lower priority values. This is used to
        /// determine the execution order when multiple Buffs are applied simultaneously.
        /// </summary>
        [Tooltip("优先级，优先级越大,越先触发")] public int Priority;

        /// <summary>
        /// Specifies the maximum number of times a buff can be stacked.
        /// This value determines the upper limit of layers that can be applied to a buff,
        /// ensuring at least one stack is always present.
        /// If the current stack reaches this limit, no additional stacks can be added.
        /// </summary>
        [Tooltip("允许存在的最大次数,可以理解为层数,最少叠加1层")] [Range(1, 9999999)]
        public int MaxStack=1;

        /// <summary>
        /// Represents a collection of string tags associated with the Buff. These tags can be
        /// used to categorize or identify the Buff for filtering, interaction, or processing
        /// logic within the game mechanics.
        /// </summary>
        public string[] Tags;

        /// <summary>
        /// Determines whether the buff is permanent and does not expire over time.
        /// If set to true, the buff will remain indefinitely without being affected by duration.
        /// If set to false, the buff will expire after its duration timer reaches zero.
        /// </summary>
        [Tooltip("是否永久存在")] public bool IsForever;

        /// <summary>
        /// Represents the duration of the Buff in seconds.
        /// This value determines the maximum amount of time the Buff remains active
        /// unless it is removed or expires naturally.
        /// If the Buff's IsForever property is set to true, this value will be irrelevant.
        /// </summary>
        [Tooltip("允许存在最大的时间(s)")] public float Duration;

        /// <summary>
        /// Specifies the interval, in seconds, at which the buff's tick logic is executed.
        /// A tick represents a periodic trigger where specific effects or actions associated
        /// with the buff are performed. This value determines the frequency of such periodic
        /// executions during the lifespan of the buff.
        /// </summary>
        [Tooltip("时隔多少时间执行一次(s)")] public float TickTime;

        /// <summary>
        /// Specifies how the buff's timer should be updated when the buff is reapplied.
        /// Determines whether to add additional duration (kAdd), replace the current duration (kReplace),
        /// or keep the existing duration unaffected (kKeep) upon buff reapplication.
        /// </summary>
        [Tooltip("Buff被重新应用时，Buff的计时器如何更新")] public BuffUpdateTimeEnum BuffUpdateTime;

        /// <summary>
        /// Defines the behavior for how the buff stack is updated when the buff is removed.
        /// Determines whether the buff stacks are entirely cleared or reduced one by one.
        /// </summary>
        [Tooltip("当Buff被移除时，Buff的层数如何更新")] public BuffRemoveStackUpdateEnum BuffRemoveStackUpdate;

        [Tooltip("创建的时候触发一次逻辑")] public BuffBaseModule OnCreate;
        [Tooltip("被移除的是偶触发一次逻辑")] public BuffBaseModule OnRemove;
        [Tooltip("根据TickTime的时间触发一次逻辑")] public BuffBaseModule OnTick;

        public BuffBaseModule OnHit;
        public BuffBaseModule OnBeHurt;
        public BuffBaseModule OnKill;
        public BuffBaseModule OnBeKill;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (id_ == 0)
            {
                using (var md5 = MD5.Create())
                {
                    var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()));
                    id_ = BitConverter.ToInt32(hash, 0);
                }

                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}