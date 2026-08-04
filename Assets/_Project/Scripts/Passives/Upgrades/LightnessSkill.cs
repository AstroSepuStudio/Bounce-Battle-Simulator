using UnityEngine;

public class LightnessSkill : PassiveSkill, IOnHitTrigger
{
    [SerializeField] float attackSpeedPercentPerLevel = 0.05f;
    [SerializeField] int doubleHitUnlockLevel = 10;
    [SerializeField] float doubleHitChance = 0.10f;

    float appliedBonus;
    WeaponEventHub eventHub;

    protected override void OnEquip(int level)
    {
        eventHub = Context.Owner.GetComponent<WeaponEventHub>();
        eventHub?.RegisterOnHitTrigger(this);
        ApplyBonusForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        RemoveAppliedBonus();
        ApplyBonusForLevel(newLevel);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float asFrom = attackSpeedPercentPerLevel * fromLevel * 100f;
        float asTo = attackSpeedPercentPerLevel * toLevel * 100f;

        string text = $"Increases Attack Speed by {DescriptionFormat.PercentRange(asFrom, asTo)}";

        if (toLevel >= doubleHitUnlockLevel)
            text += $"\n\n<b>- Double Hit -</b>\n" +
                $"Has a {doubleHitChance * 100}% chance to deal damage a second time on-hit.";

        return text;
    }

    void ApplyBonusForLevel(int level)
    {
        CharacterStats stats = Context.Health.Stats;
        appliedBonus = attackSpeedPercentPerLevel * level;
        stats.AttackSpeed += appliedBonus;
    }

    void RemoveAppliedBonus()
    {
        Context.Health.Stats.AttackSpeed -= appliedBonus;
        appliedBonus = 0f;
    }

    public bool TryTriggerExtraHit(GameObject target, HitSourceType sourceType)
    {
        if (CurrentLevel < doubleHitUnlockLevel)
            return false;

        return Random.value < doubleHitChance;
    }

    public override void OnRemove()
    {
        if (eventHub != null)
            eventHub.UnregisterOnHitTrigger(this);
        RemoveAppliedBonus();
    }
}
