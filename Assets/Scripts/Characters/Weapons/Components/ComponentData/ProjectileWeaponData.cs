using System;
using System.Collections.Generic;
using Characters.Weapons.Components.ComponentData.AttackData;

namespace Characters.Weapons.Components.ComponentData
{
    public class ProjectileWeaponData:WeaponSingleComponentData<ProjectileComponentData>
    {
        public override Type ComponentDependencyType => typeof(ProjectileWeaponComponent);

        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            if (base_data_.EnableCharging)
            {
                yield return typeof(WeaponChargeData);
            }
        }
    }
}