namespace Characters.Core
{
    public enum CharacterCombatState
    {
        Normal,     // 普通状态
        Dodging,    // 闪避中（通常意味着无敌）
        Invincible, // 其他原因导致的无敌
        Parrying,   // 招架/格挡中
    }
}
