using System;
using UnityEngine;

namespace UI.Data
{
    [CreateAssetMenu(menuName = "Events/Weapon Button Action Channel")]
    public class WeaponButtonActionChannel_SO : ScriptableObject
    {
        public event Action<ButtonActionType> OnButtonActionRequested;
    
        public void RequestAction(ButtonActionType actionType)
        {
            OnButtonActionRequested?.Invoke(actionType);
        }
    }
}
