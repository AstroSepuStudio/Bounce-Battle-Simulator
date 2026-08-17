using System.Collections.Generic;
using System.Linq;

public enum ModifiableStat
{
    AttackDamage,
    AttackSpeed,
    CruiseSpeed,
    KnockbackForce,
    MaxHP,
    FireResistance,
    IceResistance,
    ElectricResistance,
    WaterResistance
}

public interface IStatModifier
{
    float Total { get; }
    void SetContribution(object source, float amount);
    void ClearContribution(object source);
}

public class PercentModifierStat : IStatModifier
{
    readonly Dictionary<object, float> contributions = new();
    public float BaseMultiplier;

    public PercentModifierStat(float baseMultiplier) => BaseMultiplier = baseMultiplier;

    public float Total => BaseMultiplier * (1f + contributions.Values.Sum());

    public void SetContribution(object source, float percent)
    {
        if (percent == 0f)
            contributions.Remove(source);
        else
            contributions[source] = percent;
    }

    public void ClearContribution(object source) => contributions.Remove(source);
}

public class AdditiveModifierStat : IStatModifier
{
    readonly Dictionary<object, float> contributions = new();

    public float Total => contributions.Values.Sum();

    public void SetContribution(object source, float amount)
    {
        if (amount == 0f)
            contributions.Remove(source);
        else
            contributions[source] = amount;
    }

    public void ClearContribution(object source) => contributions.Remove(source);
}
