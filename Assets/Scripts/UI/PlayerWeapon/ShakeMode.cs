using UnityEngine;

namespace UI.PlayerWeapon
{
    public enum ShakeMode
    {
        [Tooltip("直接震动，产生一个强烈的震动")]kInstant,
        [Tooltip("持续震动，强度随时间而增加")]kSustained,
        [Tooltip("组合模式，先产生一个直接震动然后再进行持续震动")]kComposite
    }
}