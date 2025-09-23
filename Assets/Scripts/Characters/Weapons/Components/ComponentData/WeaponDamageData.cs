using System;
using System.Collections.Generic;
using Characters.Buff.EffectData;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Data;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class WeaponDamageData:WeaponComponentData
    {
        public override Type ComponentDependencyType => typeof(WeaponDamage);
    }
}