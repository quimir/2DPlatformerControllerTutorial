using System;
using Characters.Weapons.Components.ComponentData.AttackData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class WeaponMovementData:WeaponComponentData<WeaponAttackMovement>
    {
        public override Type ComponentDependencyType => typeof(WeaponMovement);
    }
}