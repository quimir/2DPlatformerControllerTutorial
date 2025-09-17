using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    [CreateAssetMenu(fileName = "NewAmmoType", menuName = "Characters/Weapon Data/Ammo Type")]
    public class AmmoType_SO : ScriptableObject
    {
        public string DisplayName;
        public Sprite Icon;
    }
}
