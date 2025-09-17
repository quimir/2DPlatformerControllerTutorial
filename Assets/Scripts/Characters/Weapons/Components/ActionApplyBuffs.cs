using System.Collections.Generic;
using Characters.Buff.BuffData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.ComponentData;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class ActionApplyBuffs : WeaponComponent<ComponentDataApplyBuffs>
    {
        public void ApplyBuffs(CharacterCore target)
        {
            if (target == null) return;

            var buff_handle = target.GetCharacterComponent<CharacterBuffHandler>();

            if (!buff_handle) return;

            var buff_data = weapon_data_.BuffsToApply[weapon_.CurrentAttackCounter];
            var buff_info = new BuffInfo(buff_data, character_core_, target);

            buff_handle.AddBuff(buff_info);
        }

        public List<BuffBaseData> GetBuffsData()
        {
            return weapon_data_.BuffsToApply;
        }
    }
}