using UnityEngine;

public class KineticPlatingSkill : PassiveSkill
{
    [SerializeField] float maxHpPercentPerLevel = 0.05f;
    [SerializeField] float massPercentPerLevel = 0.02f;
    [SerializeField] int superArmorUnlockLevel = 10;

    float appliedHpBonus;
    float appliedMassBonus;
    BounceBallComponent bounce;

    protected override void OnEquip(int level)
    {
        bounce = Context.Owner.GetComponent<BounceBallComponent>();
        ApplyBonusForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        RemoveAppliedBonus();
        ApplyBonusForLevel(newLevel);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float hpFrom = maxHpPercentPerLevel * fromLevel * 100f;
        float hpTo = maxHpPercentPerLevel * toLevel * 100f;
        float massFrom = massPercentPerLevel * fromLevel * 100f;
        float massTo = massPercentPerLevel * toLevel * 100f;

        string text = $"Increases HP by {DescriptionFormat.PercentRange(hpFrom, hpTo)}" +
            $"\nand Mass by {DescriptionFormat.PercentRange(massFrom, massTo)}";

        if (toLevel >= superArmorUnlockLevel)
            text += $"\n\n<b>- Super Armor -</b>\n" +
                $"Becomes immune to knock back.";

        return text;
    }

    void ApplyBonusForLevel(int level)
    {
        CharacterStats stats = Context.Health.Stats;

        float previousEffectiveMaxHP = stats.EffectiveMaxHP;
        appliedHpBonus = maxHpPercentPerLevel * level;
        stats.MaxHPMultiplier += appliedHpBonus;
        Context.Health.Heal(stats.EffectiveMaxHP - previousEffectiveMaxHP);

        appliedMassBonus = massPercentPerLevel * level;
        stats.MassMultiplier += appliedMassBonus;
        bounce.RefreshMass();

        stats.KnockbackImmune = level >= superArmorUnlockLevel;
    }

    void RemoveAppliedBonus()
    {
        CharacterStats stats = Context.Health.Stats;

        stats.MaxHPMultiplier -= appliedHpBonus;
        appliedHpBonus = 0f;

        stats.MassMultiplier -= appliedMassBonus;
        appliedMassBonus = 0f;
        bounce.RefreshMass();

        stats.KnockbackImmune = false;
    }

    public override void OnRemove()
    {
        RemoveAppliedBonus();
    }
}
