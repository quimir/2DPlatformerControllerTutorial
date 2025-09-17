using UnityEngine;

namespace Characters.Weapons.Data
{
    [CreateAssetMenu(fileName = "NewWeaponManagerData", menuName = "Characters/Weapon Data/WeaponManagerData", order = 0)]
    public class WeaponManagerData_SO : ScriptableObject
    {
        [SerializeField] public WeaponData_SO PrimaryWeaponData;
        [SerializeField] public WeaponData_SO SecondaryWeaponData;
    }
}
