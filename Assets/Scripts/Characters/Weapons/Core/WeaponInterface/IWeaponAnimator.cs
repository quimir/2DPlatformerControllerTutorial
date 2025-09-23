using Characters.Weapons.Data;

namespace Characters.Weapons.Core.WeaponInterface
{
    /// <summary>
    /// Defines the interface for animating weapon behavior in the game.
    /// Provides methods to configure animations and interact with animator components.
    /// </summary>
    public interface IWeaponAnimator
    {
        /// <summary>
        /// 当武器数据设置时进行初始化
        /// </summary>
        void Initialize(WeaponData_SO data);
    
        /// <summary>
        /// 播放进入攻击的动画
        /// </summary>
        void EnterAttackAnimation(int attackCounter);

        /// <summary>
        /// 播放退出攻击的动画
        /// </summary>
        void ExitAttackAnimation();

        void PlayBoolAnimation(string animationName, bool value);
        
        void PlayIntAnimation(string animationName, int value);
        
        void PlayFloatAnimation(string animationName, float value);
        
        void PlayTriggerAnimation(string animationName);
    }
}
