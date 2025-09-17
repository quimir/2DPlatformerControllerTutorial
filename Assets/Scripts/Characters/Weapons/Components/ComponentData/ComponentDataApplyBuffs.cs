using System;
using System.Collections.Generic;
using Characters.Buff.BuffData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class ComponentDataApplyBuffs:WeaponComponentData
    {
        public override Type ComponentDependencyType => typeof(ActionApplyBuffs);

        [Tooltip("攻击命中时要施加的Buff列表")]
        public List<BuffBaseData> BuffsToApply;
    }
}