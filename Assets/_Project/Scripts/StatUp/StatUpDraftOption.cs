using UnityEngine;

public class StatUpDraftOption : IDraftOption
{
    readonly StatUpDefinition definition;
    readonly Tier tier;
    readonly CharacterStats stats;
    readonly BallHealth health;

    public StatUpDraftOption(StatUpDefinition definition, Tier tier, CharacterStats stats, BallHealth health)
    {
        this.definition = definition;
        this.tier = tier;
        this.stats = stats;
        this.health = health;
    }

    public Sprite Icon => definition.icon;
    public string DisplayName => definition.displayName;
    public string Description => definition.description;
    public Tier Tier => tier;
    public int CurrentLevel => 0;
    public int NextLevel => 0;

    public bool ConsumesRound => true;

    public void Select()
    {
        switch (definition.type)
        {
            case StatUpType.AttackDamage:
                stats.AttackDamageMultiplier += definition.percent;
                break;
            case StatUpType.AttackSpeed:
                stats.AttackSpeedMultiplier += definition.percent;
                break;
            case StatUpType.MaxHP:
                float oldEffectiveMaxHP = stats.EffectiveMaxHP;
                stats.MaxHPMultiplier += definition.percent;
                health.Heal(stats.EffectiveMaxHP - oldEffectiveMaxHP);
                break;
            case StatUpType.CruiseSpeed:
                stats.CruiseSpeedMultiplier += definition.percent;
                break;
            case StatUpType.Haste:
                stats.Haste += definition.percent;
                break;
        }
    }
}
