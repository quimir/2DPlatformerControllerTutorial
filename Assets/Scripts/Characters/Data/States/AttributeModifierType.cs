namespace Characters.Data.States
{
    public enum AttributeModifierType
    {
        Flat = 100,             // 直接加算：Final = Base + Flat
        PercentAdd = 200,       // 百分比加算：Final = Base * (1 + PercentAdd)
        PercentMult = 300,      // 百分比乘算：Final = Base * (1 + PercentAdd) * (1 + PercentMult)
    }
}