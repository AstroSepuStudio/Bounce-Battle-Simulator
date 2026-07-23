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
            Tier.Copper => 75,
            Tier.Diamond => 20,
            Tier.Cosmic => 5,
            _ => 0
        };
    }
}
