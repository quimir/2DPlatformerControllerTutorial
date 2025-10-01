using Audio.Data;
using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon.Data
{
    [CreateAssetMenu(fileName = "NewAmmoType", menuName = "Characters/Weapon Data/Ammo Type")]
    public class AmmoType_SO : ScriptableObject
    {
        public string DisplayName;
        public Sprite Icon;
        
        [Tooltip("回收音效")] public AudioClipData ReloadAudio;
    }
}
