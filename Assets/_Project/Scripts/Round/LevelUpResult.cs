using UnityEngine;

public readonly struct LevelUpResult
{
    public readonly Sprite Icon;
    public readonly string Name;
    public readonly string Description;
    public readonly Tier Tier;
    public readonly int FromLevel;
    public readonly int ToLevel;

    public LevelUpResult(Sprite icon, string name, string description, Tier tier, int fromLevel, int toLevel)
    {
        Icon = icon;
        Name = name;
        Description = description;
        Tier = tier;
        FromLevel = fromLevel;
        ToLevel = toLevel;
    }
}
