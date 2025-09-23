using UnityEngine;

namespace Characters.Weapons.Core.WeaponInterface
{
    public interface IDeflectable
    {
        void OnBlocked(GameObject blocker);

        void OnParried(GameObject parrier);
    }
}