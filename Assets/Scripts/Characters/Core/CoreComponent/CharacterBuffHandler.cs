using System.Collections.Generic;
using System.Linq;
using Characters.Buff.BuffData;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public class CharacterBuffHandler:CharacterComponent
    {
        /// <summary>
        /// A dictionary that maps unique buff instance identifiers to their corresponding <see cref="BuffInfo"/> objects.
        /// This is used for efficient lookup and management of active buffs on a character.
        /// Keys in this dictionary represent the unique <see cref="BuffInfo.InstanceId"/> for each buff.
        /// Values are the associated <see cref="BuffInfo"/> instances containing data about the buff's properties and state.
        /// </summary>
        private readonly Dictionary<ulong, BuffInfo> buff_maps_ = new();

        private readonly List<BuffInfo> active_buffs_ = new();

        private bool is_dirty_ = false;

        /// <summary>
        /// Adds a new buff to the character or updates the stack count and duration of an existing buff.
        /// If the buff is already present and has not reached its maximum stack, the stack count is increased.
        /// The buff's duration is updated depending on the buff's update time behavior.
        /// </summary>
        /// <param name="buff_info">The buff information, including its instance ID, data, and duration, to be added or updated.</param>
        public void AddBuff(BuffInfo buff_info)
        {
            BuffInfo find_buff_info = FindBuffFormBuffInfoID(buff_info.InstanceId);
            if (find_buff_info!=null)
            {
                if (find_buff_info.CurStack<find_buff_info.BuffData.MaxStack)
                {
                    find_buff_info.CurStack++;
                    switch (find_buff_info.BuffData.BuffUpdateTime)
                    {
                        case BuffUpdateTimeEnum.kAdd:
                            find_buff_info.DurationTimer+=find_buff_info.BuffData.Duration;
                            break;
                        case BuffUpdateTimeEnum.kReplace:
                            find_buff_info.DurationTimer=find_buff_info.BuffData.Duration;
                            break;
                    }
                    
                    find_buff_info.BuffData.OnCreate.Apply(find_buff_info);
                }
            }
            else
            {
                buff_info.DurationTimer = buff_info.BuffData.Duration;
                buff_info.BuffData.OnCreate.Apply(buff_info);
                buff_maps_.Add(buff_info.InstanceId, buff_info);
                active_buffs_.Add(buff_info);
                is_dirty_ = true;
            }
        }

        /// <summary>
        /// Removes all active buffs that match the specified buff data ID from the list of active buffs.
        /// Executes the associated removal logic for each matching buff and updates the internal state accordingly.
        /// </summary>
        /// <param name="buffDataId">The ID of the buff data to remove all associated active buffs.</param>
        public void RemoveAllBuffFormData(int buffDataId)
        {
            for (int i = active_buffs_.Count - 1; i >= 0; i--)
            {
                if (active_buffs_[i].BuffData.Id==buffDataId)
                {
                    var buff_info = active_buffs_[i];
                    buff_info.BuffData.OnRemove?.Apply(buff_info);

                    buff_maps_.Remove(buff_info.InstanceId);
                    active_buffs_.RemoveAt(i);
                    is_dirty_ = true;
                }
            }
        }

        /// <summary>
        /// Removes all active buffs that match the specified buff data name from the list of active buffs.
        /// Executes the associated removal logic for each matching buff and updates the internal state accordingly.
        /// </summary>
        /// <param name="buffDataName">The name of the buff data to remove all associated active buffs.</param>
        public void RemoveAllBuffFormBuffName(string buffDataName)
        {
            for (int i = active_buffs_.Count - 1; i >= 0; i--)
            {
                if (active_buffs_[i].BuffData.BuffName==buffDataName)
                {
                    var buff_info = active_buffs_[i];
                    buff_info.BuffData.OnRemove?.Apply(buff_info);

                    buff_maps_.Remove(buff_info.InstanceId);
                    active_buffs_.RemoveAt(i);
                    is_dirty_ = true;
                }
            }
        }

        /// <summary>
        /// Removes the specified buff from the list of active buffs based on its unique instance ID.
        /// Executes the associated removal logic and updates internal state if the buff is successfully removed.
        /// </summary>
        /// <param name="instance_id">The unique instance ID of the buff to be removed.</param>
        /// <returns>True if the buff is successfully removed; otherwise, false.</returns>
        public bool RemoveBuff(ulong instance_id)
        {
            for (int i = active_buffs_.Count - 1; i >= 0; i--)
            {
                if (active_buffs_[i].InstanceId==instance_id)
                {
                    var buff_info = active_buffs_[i];
                    buff_info.BuffData.OnRemove?.Apply(buff_info);
                    
                    buff_maps_.Remove(buff_info.InstanceId);
                    active_buffs_.RemoveAt(i);
                    is_dirty_ = true;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Removes the specified buff from the target character, updates its stack or duration based on the defined behavior,
        /// and triggers the associated removal logic if specified.
        /// </summary>
        /// <param name="buff_info">The buff information object that represents the buff to be removed, containing details
        /// such as current stack, associated removal logic, and duration.</param>
        private void RemoveBuff(BuffInfo buff_info)
        {
            switch (buff_info.BuffData.BuffRemoveStackUpdate)
            {
                case BuffRemoveStackUpdateEnum.kClear:
                    buff_info.BuffData.OnRemove?.Apply(buff_info);
                    active_buffs_.Remove(buff_info);
                    buff_maps_.Remove(buff_info.InstanceId);
                    break;
                case BuffRemoveStackUpdateEnum.kReduce:
                    buff_info.CurStack--;
                    buff_info.BuffData.OnRemove.Apply(buff_info);
                    if (buff_info.CurStack==0)
                    {
                        active_buffs_.Remove(buff_info);
                        buff_maps_.Remove(buff_info.InstanceId);
                    }
                    else
                    {
                        buff_info.DurationTimer = buff_info.BuffData.Duration;
                    }
                    break;
            }
        }

        /// <summary>
        /// Finds and returns the first active BuffInfo associated with the specified buff data ID.
        /// Searches through the internal dictionary of active buffs and matches the BuffData ID.
        /// </summary>
        /// <param name="buffDataId">The ID of the buff data to search for in the active buffs' collection.</param>
        /// <returns>The BuffInfo object corresponding to the specified buff data ID, or null if no match is found.</returns>
        private BuffInfo FindBuffFormBuffDataID(int buffDataId)
        {
            return buff_maps_.FirstOrDefault(buff_info => buff_info.Value.BuffData.Id==buffDataId).Value;
        }

        /// <summary>
        /// Finds and returns the BuffInfo object associated with the given instance ID.
        /// Searches the internal buff mapping and retrieves the corresponding BuffInfo if it exists.
        /// </summary>
        /// <param name="instance_id">The unique identifier of the buff instance to look up.</param>
        /// <returns>The BuffInfo object matching the specified instance ID, or null if no match is found.</returns>
        private BuffInfo FindBuffFormBuffInfoID(ulong instance_id)
        {
            return buff_maps_.FirstOrDefault(buff_info => buff_info.Key==instance_id).Value;
        }

        /// <summary>
        /// Finds and retrieves the first active buff that matches the specified buff data name from the list of active buffs.
        /// Searches through the collection of active buffs and returns the corresponding BuffInfo object if a matching buff is found.
        /// </summary>
        /// <param name="buffDataName">The name of the buff data to search for within the active buffs.</param>
        /// <returns>The BuffInfo object associated with the specified buff data name if found; otherwise, null.</returns>
        private BuffInfo FindBuffFormBuffDataName(string buffDataName)
        {
            return buff_maps_.FirstOrDefault(buff_info=>buff_info.Value.BuffData.BuffName==buffDataName).Value;
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            
            ProcessBuffs(Time.deltaTime);
        }

        private void SortBuffs()
        {
            active_buffs_.Sort((a,b)=>b.BuffData.Priority.CompareTo(a.BuffData.Priority) );
        }
        
        /// <summary>
        /// Checks if the character currently has an active buff with the specified tag.
        /// </summary>
        /// <param name="buff_tag">The tag to search for.</param>
        /// <returns>True if a buff with the tag is found, otherwise false.</returns>
        public bool HasBuffWithTag(string buff_tag)
        {
            foreach (var buff in active_buffs_)
            {
                if (buff.BuffData.Tags != null && buff.BuffData.Tags.Contains(buff_tag))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether a buff with the specified ID contains the provided tag.
        /// Searches for the buff using its instance ID and checks if it has the desired tag in its associated data.
        /// </summary>
        /// <param name="buff_id">The unique identifier of the buff instance to be checked.</param>
        /// <param name="buff_tag">The specific tag to look for within the buff's data.</param>
        /// <returns>True if the buff with the given ID contains the specified tag; otherwise, false.</returns>
        public bool HasBuffWithTag(ulong buff_id, string buff_tag)
        {
            var buff_info = FindBuffFormBuffInfoID(buff_id);
            if (buff_info?.BuffData.Tags != null && buff_info.BuffData.Tags.Contains(buff_tag))
            {
                return true;
            }
            return false;
        }

        private void ProcessBuffs(float delta_time)
        {
            if (is_dirty_)
            {
                SortBuffs();
                is_dirty_ = false;
            }

            for (int i = active_buffs_.Count-1; i >=0; i--)
            {
                var buff = active_buffs_[i];

                if (!buff.BuffData.IsForever)
                {
                    buff.DurationTimer -= delta_time;

                    if (buff.DurationTimer<=0)
                    {
                        // buff到期，移除
                        RemoveBuff(buff);
                        is_dirty_ = true;
                        continue;
                    }
                }
                
                // 处理Tick逻辑
                if (buff.BuffData.TickTime>0)
                {
                    buff.TickTimer -= delta_time;
                    if (buff.TickTimer<=0)
                    {
                        buff.BuffData.OnTick.Apply(buff);
                        buff.TickTimer = buff.BuffData.TickTime;
                    }
                }
            }
        }
    }
}