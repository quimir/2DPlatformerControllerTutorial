using Characters.Weapons.Data;
using UnityEngine;
using UnityEngine.Events;

namespace UI.Data
{
    [CreateAssetMenu(fileName = "New Weapon Swap UI",menuName = "Events/Weapon Swap UI")]
    public class WeaponSwapUI_SO : ScriptableObject
    {
        public UnityEvent<WeaponData_SO, GameObject> OnOpenSwapUI;
        
        public UnityEvent OnCloseSwapUI;

        public void OpenSwapUI(WeaponData_SO weapon_data_so, GameObject weapon_pickup_object)
        {
            OnOpenSwapUI?.Invoke(weapon_data_so,weapon_pickup_object);
        }
        
        public void CloseSwapUI()
        {
            OnCloseSwapUI?.Invoke();
        }
    }
}
