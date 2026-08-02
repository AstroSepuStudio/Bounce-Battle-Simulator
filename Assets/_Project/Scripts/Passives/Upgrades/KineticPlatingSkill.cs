using UnityEngine;

public class KineticPlatingSkill : PassiveSkill
{
    [SerializeField] float maxHpPercentPerLevel = 0.05f;
    float appliedBonus;

    protected override void OnEquip(int level)
    {
        ApplyBonusForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        RemoveAppliedBonus();
        ApplyBonusForLevel(newLevel);
    }

    void ApplyBonusForLevel(int level)
    {
        CharacterStats stats = Context.Health.Stats;
        appliedBonus = stats.MaxHP * maxHpPercentPerLevel * level;
        stats.MaxHP += appliedBonus;
        Context.Health.Heal(appliedBonus);
    }

    void RemoveAppliedBonus()
    {
        Context.Health.Stats.MaxHP -= appliedBonus;
        appliedBonus = 0f;
    }

    public override void OnRemove()
    {
        RemoveAppliedBonus();
    }
}
