using UnityEngine;

public enum Tier { Copper, Diamond, Cosmic }

public static class TierUtility
{
    public static Color GetTierColor(Tier tier)
    {
        return tier switch
        {
            Tier.Copper => Color.burlywood,
            Tier.Diamond => Color.lightBlue,
            Tier.Cosmic => Color.purple,
            _ => Color.white
        };
    }

    public static float GetTierWeight(Tier tier)
    {
        return tier switch
        {
            Tier.Copper => 80,
            Tier.Diamond => 19,
            Tier.Cosmic => 1,
            _ => 0
        };
    }
}
