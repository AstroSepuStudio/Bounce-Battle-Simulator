using System.Collections.Generic;
using System.Linq;

public enum ModifiableStat
{
    AttackDamage,
    AttackSpeed,
    CruiseSpeed,
    KnockbackForce,
    MaxHP
}

public class PercentModifierStat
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
