using UnityEngine;

public class PlateArmorSkill : PassiveSkill
{
    [SerializeField] float armorPerLevel = 10f;
    [SerializeField] int blockUnlockLevel = 10;
    [SerializeField] float blockChanceAtMax = 0.10f;

    float appliedArmor;
    float appliedBlockChance;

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

        appliedArmor = armorPerLevel * level;
        stats.Armor += appliedArmor;

        appliedBlockChance = level >= blockUnlockLevel ? blockChanceAtMax : 0f;
        stats.BlockChance += appliedBlockChance;
    }

    void RemoveAppliedBonus()
    {
        CharacterStats stats = Context.Health.Stats;

        stats.Armor -= appliedArmor;
        appliedArmor = 0f;

        stats.BlockChance -= appliedBlockChance;
        appliedBlockChance = 0f;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float armorFrom = armorPerLevel * fromLevel;
        float armorTo = armorPerLevel * toLevel;

        string text = $"Increases Armor by {DescriptionFormat.ValueRange(fromLevel <= 0 ? 0 : armorFrom, armorTo)}";

        if (toLevel >= blockUnlockLevel)
            text += $"\n\n<b>- Block -</b>\n{blockChanceAtMax * 100f:0}% chance to block an attack entirely.";

        return text;
    }

    public override void OnRemove()
    {
        RemoveAppliedBonus();
    }
}
