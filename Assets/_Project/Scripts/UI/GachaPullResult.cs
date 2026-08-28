public readonly struct GachaPullResult
{
    public readonly WeaponDataSO Weapon;
    public readonly Tier Tier;
    public readonly bool WasNew;
    public readonly bool LeveledUp;
    public readonly int NewLevel;
    public readonly bool ConvertedToEssence;
    public readonly int EssenceGained;
    public readonly bool WasPityGuaranteed;

    public GachaPullResult(WeaponDataSO weapon, Tier tier, bool wasNew, bool leveledUp, int newLevel,
        bool convertedToEssence, int essenceGained, bool wasPityGuaranteed)
    {
        Weapon = weapon;
        Tier = tier;
        WasNew = wasNew;
        LeveledUp = leveledUp;
        NewLevel = newLevel;
        ConvertedToEssence = convertedToEssence;
        EssenceGained = essenceGained;
        WasPityGuaranteed = wasPityGuaranteed;
    }
}
